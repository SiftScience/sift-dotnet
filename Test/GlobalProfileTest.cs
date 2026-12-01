using System.Net;
using System.Text;
using Newtonsoft.Json.Linq;
using Sift;
using Xunit;

namespace Test
{
    public class GlobalProfileTest
    {
        const string FullResponse = @"{""status"":0,""lookback_months"":12,""unknown_field"":1,
            ""profile_summary"":{""identity_found"":true,""has_links"":true,""link_count"":2,""linked_accounts_count_per_industry"":{""retail"":3}},
            ""identity_age"":{""oldest_account_age_timestamp"":1600000000,""newest_account_age_timestamp"":1700000000,""average_account_age_timestamp"":1650000000},
            ""user_decisions"":{""total"":6,""blocked"":1,""watched"":1,""accepted"":4,""manual"":2,""auto"":4,""last_type"":""BLOCK"",""last_timestamp"":1700000001},
            ""chargebacks"":{""total"":2,""fraudulent"":1,""other"":1,""last_timestamp"":1700000002,""last_fraudulent_timestamp"":1700000003},
            ""orders"":{""total"":5,""blocked"":1,""watched"":0,""accepted"":4,""last_timestamp"":1700000004,""last_blocked_timestamp"":1700000005},
            ""transactions"":{""total"":4,""failed_fraud"":1,""failed_other"":1,""successful"":2,""last_timestamp"":1700000006,""last_failed_fraud_timestamp"":1700000007},
            ""locations"":{""unique_billing_addresses"":1,""unique_shipping_addresses"":2,""distinct_countries_count"":3,""distinct_regions_count"":4,
                ""location_connected_accounts"":[{""city"":""SF"",""region"":""CA"",""country"":""US""}]}}";

        const string NotFoundResponse = @"{""status"":0,""profile_summary"":{""identity_found"":false,""has_links"":false,""link_count"":0,""linked_accounts_count_per_industry"":{}},
            ""identity_age"":null,""user_decisions"":null,""chargebacks"":null,""orders"":null,""transactions"":null,""locations"":null}";

        class StubHandler : HttpMessageHandler
        {
            readonly HttpStatusCode code;
            readonly string body;
            public HttpRequestMessage? Captured;
            public string? CapturedBody;
            public int Calls;

            public StubHandler(string body, HttpStatusCode code = HttpStatusCode.OK)
            {
                this.body = body;
                this.code = code;
            }

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
            {
                Calls++;
                Captured = request;
                CapturedBody = request.Content == null ? null : await request.Content.ReadAsStringAsync(ct);
                return new HttpResponseMessage(code) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
            }
        }

        static Client NewClient(StubHandler h) => new Client("TEST_API_KEY", new HttpClient(h));

        // ---- GET by user id ----

        [Fact]
        public async Task GetBuildsUrlWithoutQueryAndSendsAuth()
        {
            var h = new StubHandler(FullResponse);
            await NewClient(h).SendAsync(new GlobalProfileRequest { AccountId = "acct1", UserId = "gary" });
            Assert.Equal(HttpMethod.Get, h.Captured!.Method);
            Assert.Equal("https://api.sift.com/v3/accounts/acct1/global_profile/users/gary", h.Captured.RequestUri!.AbsoluteUri);
            Assert.Equal("Basic", h.Captured.Headers.Authorization!.Scheme);
            Assert.Equal(Convert.ToBase64String(Encoding.Default.GetBytes("TEST_API_KEY")), h.Captured.Headers.Authorization.Parameter);
        }

        [Fact]
        public async Task GetSendsQueryParamsOnlyWhenSet()
        {
            var h = new StubHandler(FullResponse);
            await NewClient(h).SendAsync(new GlobalProfileRequest { AccountId = "a", UserId = "u", GlobalOnly = true, IncludeOwnData = false });
            var q = h.Captured!.RequestUri!.Query;
            Assert.Contains("global_only=true", q);
            Assert.Contains("include_own_data=false", q);

            h = new StubHandler(FullResponse);
            await NewClient(h).SendAsync(new GlobalProfileRequest { AccountId = "a", UserId = "u", IncludeOwnData = true });
            Assert.Equal("?include_own_data=true", h.Captured!.RequestUri!.Query);
        }

        [Fact]
        public async Task GetPercentEncodesPathSegments()
        {
            var h = new StubHandler(FullResponse);
            await NewClient(h).SendAsync(new GlobalProfileRequest { AccountId = "a b", UserId = "x/y@z" });
            Assert.Equal("/v3/accounts/a%20b/global_profile/users/x%2Fy%40z", h.Captured!.RequestUri!.AbsolutePath);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetRejectsBlankUserIdWithoutNetworkCall(string? userId)
        {
            var h = new StubHandler(FullResponse);
            await Assert.ThrowsAsync<Sift.MissingFieldException>(
                () => NewClient(h).SendAsync(new GlobalProfileRequest { AccountId = "a", UserId = userId! }));
            Assert.Equal(0, h.Calls);
        }

        [Fact]
        public async Task GetParsesFullResponse()
        {
            var r = await NewClient(new StubHandler(FullResponse)).SendAsync(new GlobalProfileRequest { AccountId = "a", UserId = "u" });
            Assert.Equal(0, r.Status);
            Assert.Equal(12, r.LookbackMonths);
            Assert.True(r.ProfileSummary!.IdentityFound);
            Assert.Equal(2, r.ProfileSummary.LinkCount);
            Assert.Equal(3, r.ProfileSummary.LinkedAccountsCountPerIndustry["retail"]);
            Assert.Equal(1700000000L, r.IdentityAge!.NewestAccountAgeTimestamp);
            Assert.Equal("BLOCK", r.UserDecisions!.LastType);
            Assert.Equal(1700000003L, r.Chargebacks!.LastFraudulentTimestamp);
            Assert.Equal(1700000005L, r.Orders!.LastBlockedTimestamp);
            Assert.Equal(1700000007L, r.Transactions!.LastFailedFraudTimestamp);
            Assert.Equal(4, r.Locations!.DistinctRegionsCount);
            var loc = Assert.Single(r.Locations.LocationConnectedAccounts);
            Assert.Equal("SF", loc.City);
            Assert.Equal("CA", loc.Region);
            Assert.Equal("US", loc.Country);
        }

        [Fact]
        public async Task GetParsesIdentityNotFoundWithNullMetrics()
        {
            var r = await NewClient(new StubHandler(NotFoundResponse)).SendAsync(new GlobalProfileRequest { AccountId = "a", UserId = "u" });
            Assert.False(r.ProfileSummary!.IdentityFound);
            Assert.Null(r.IdentityAge);
            Assert.Null(r.UserDecisions);
            Assert.Null(r.Chargebacks);
            Assert.Null(r.Orders);
            Assert.Null(r.Transactions);
            Assert.Null(r.Locations);
        }

        [Fact]
        public async Task GetErrorBodyThrowsWithStatusVisible()
        {
            var h = new StubHandler(@"{""status"":53,""error_message"":""denied"",""error_code"":""PERMISSION_DENIED""}", HttpStatusCode.BadRequest);
            var ex = await Assert.ThrowsAsync<InvalidFieldException>(
                () => NewClient(h).SendAsync(new GlobalProfileRequest { AccountId = "a", UserId = "u" }));
            Assert.Equal(53, ex.getSiftResponse().Status);
        }

        [Fact]
        public void ErrorCodeIsParsedAsString()
        {
            var r = Newtonsoft.Json.JsonConvert.DeserializeObject<GlobalProfileResponse>(
                @"{""status"":53,""error_message"":""denied"",""error_code"":""PERMISSION_DENIED""}");
            Assert.Equal("PERMISSION_DENIED", r!.ErrorCode);
        }

        // ---- POST lookup ----

        static async Task<(StubHandler, JObject)> Lookup(GlobalProfileLookupRequest req)
        {
            var h = new StubHandler(FullResponse);
            req.AccountId ??= "acct1";
            await NewClient(h).SendAsync(req);
            return (h, JObject.Parse(h.CapturedBody!));
        }

        [Fact]
        public async Task LookupBuildsRequestAndOmitsPhoneWhenAbsent()
        {
            var (h, body) = await Lookup(new GlobalProfileLookupRequest { Email = "a@b.com" });
            Assert.Equal(HttpMethod.Post, h.Captured!.Method);
            Assert.Equal("https://api.sift.com/v3/accounts/acct1/global_profile/lookup", h.Captured.RequestUri!.AbsoluteUri);
            Assert.Equal("application/json", h.Captured.Content!.Headers.ContentType!.MediaType);
            Assert.Equal(Convert.ToBase64String(Encoding.Default.GetBytes("TEST_API_KEY")), h.Captured.Headers.Authorization!.Parameter);
            Assert.Equal("a@b.com", (string?)body["email"]);
            Assert.False(body.ContainsKey("phone"));
            Assert.Single(body);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task LookupOmitsBlankPhone(string phone)
        {
            var (_, body) = await Lookup(new GlobalProfileLookupRequest { Email = "a@b.com", Phone = phone });
            Assert.False(body.ContainsKey("phone"));
        }

        [Fact]
        public async Task LookupGlobalOnlyOnlyWhenSet()
        {
            var (h, _) = await Lookup(new GlobalProfileLookupRequest { Email = "a@b.com" });
            Assert.Equal("", h.Captured!.RequestUri!.Query);
            (h, _) = await Lookup(new GlobalProfileLookupRequest { Email = "a@b.com", GlobalOnly = true });
            Assert.Equal("?global_only=true", h.Captured!.RequestUri!.Query);
        }

        [Fact]
        public async Task LookupTrimsEmail()
        {
            var (_, body) = await Lookup(new GlobalProfileLookupRequest { Email = "  a@b.com \n" });
            Assert.Equal("a@b.com", (string?)body["email"]);
        }

        [Fact]
        public async Task LookupAcceptsEmailOfExactly320Chars()
        {
            var email = new string('a', 320);
            var (_, body) = await Lookup(new GlobalProfileLookupRequest { Email = email });
            Assert.Equal(email, (string?)body["email"]);
        }

        [Fact]
        public async Task LookupPercentEncodesAccountId()
        {
            var (h, _) = await Lookup(new GlobalProfileLookupRequest { AccountId = "a/b", Email = "a@b.com" });
            Assert.Equal("/v3/accounts/a%2Fb/global_profile/lookup", h.Captured!.RequestUri!.AbsolutePath);
        }

        [Theory]
        [InlineData(null, null)]
        [InlineData("", null)]
        [InlineData("   ", null)]
        [InlineData(null, "+14806918794")] // phone-only is invalid
        [InlineData("   ", "+14806918794")]
        public async Task LookupRequiresEmail(string? email, string? phone)
        {
            var h = new StubHandler(FullResponse);
            await Assert.ThrowsAsync<Sift.MissingFieldException>(
                () => NewClient(h).SendAsync(new GlobalProfileLookupRequest { AccountId = "a", Email = email!, Phone = phone! }));
            Assert.Equal(0, h.Calls);
        }

        [Fact]
        public async Task LookupRejectsEmailOver320Chars()
        {
            var h = new StubHandler(FullResponse);
            await Assert.ThrowsAsync<Sift.MissingFieldException>(
                () => NewClient(h).SendAsync(new GlobalProfileLookupRequest { AccountId = "a", Email = new string('a', 321) }));
            Assert.Equal(0, h.Calls);
        }

        [Theory]
        [InlineData("+14806918794", "+14806918794")]
        [InlineData("+442071838750", "+442071838750")]
        [InlineData("+61291234567", "+61291234567")]
        [InlineData("+1 (480) 691-8794", "+14806918794")]
        [InlineData("+44.20.7183.8750", "+442071838750")]
        [InlineData("+12345678", "+12345678")]            // 8 digits, minimum
        [InlineData("+123456789012345", "+123456789012345")] // 15 digits, maximum
        public async Task LookupSendsStrippedE164Phone(string input, string expected)
        {
            var (_, body) = await Lookup(new GlobalProfileLookupRequest { Email = "a@b.com", Phone = input });
            Assert.Equal(expected, (string?)body["phone"]);
        }

        [Theory]
        [InlineData("14806918794")]          // no +
        [InlineData("(480) 691-8794")]       // national format
        [InlineData("001 480 691 8794")]     // international prefix, not E.164
        [InlineData("+1234567")]             // 7 digits, too short
        [InlineData("+1234567890123456")]    // 16 digits, too long
        [InlineData("+0480691879")]          // leading +0
        [InlineData("+1480ABC8794")]         // letters
        [InlineData("+1٤٨٠٦٩١٨٧٩٤")]         // non-ASCII digits
        public async Task LookupRejectsInvalidPhoneWithoutNetworkCall(string phone)
        {
            var h = new StubHandler(FullResponse);
            var ex = await Assert.ThrowsAsync<Sift.MissingFieldException>(
                () => NewClient(h).SendAsync(new GlobalProfileLookupRequest { AccountId = "a", Email = "a@b.com", Phone = phone }));
            Assert.Contains("Phone", ex.Message);
            Assert.Contains("+14806918794", ex.Message);
            Assert.Equal(0, h.Calls);
        }

        [Theory]
        [InlineData("+14806918794", true)]
        [InlineData("+04806918794", false)]
        [InlineData("14806918794", false)]
        public void E164PatternConstant(string value, bool expected)
        {
            Assert.Equal(expected, GlobalProfileLookupRequest.E164Pattern.IsMatch(value));
        }
    }
}
