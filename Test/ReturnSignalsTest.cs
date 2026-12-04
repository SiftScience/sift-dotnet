using Newtonsoft.Json;
using Sift;
using Xunit;

namespace Test
{
    public class ReturnSignalsTest
    {
        static string Query(EventRequest r)
        {
            var uri = r.Request.RequestUri!;
            return Uri.UnescapeDataString(uri.Query);
        }

        static EventRequest NewRequest() => new EventRequest { Event = new CustomEvent { type = "x", user_id = "u" } };

        [Fact]
        public void AbsentWhenNotSetOrEmpty()
        {
            var r = NewRequest();
            Assert.Equal("https://api.sift.com/v205/events", r.Request.RequestUri!.ToString());
            r.ReturnSignals = new List<string> { null!, " ", "" };
            Assert.Equal("https://api.sift.com/v205/events", r.Request.RequestUri!.ToString());
            r.ReturnSignals = null!;
            Assert.Equal("https://api.sift.com/v205/events", r.Request.RequestUri!.ToString());
        }

        [Fact]
        public void SingleAndMultipleAliasesAreCommaJoinedAndEncoded()
        {
            var r = NewRequest();
            r.ReturnSignals.Add("country");
            Assert.Equal("?return_signals=country", Query(r));
            r.ReturnSignals.Add("ip_network");
            Assert.Equal("?return_signals=country,ip_network", Query(r));
            Assert.Contains("return_signals=country%2cip_network", r.Request.RequestUri!.Query, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void CleansNullBlankWhitespaceAndDuplicatesKeepingOrder()
        {
            var r = NewRequest();
            r.ReturnSignals = new List<string> { " ip_network ", null!, "", "country", "  ", "ip_network", "country", "account_age_days" };
            Assert.Equal("?return_signals=ip_network,country,account_age_days", Query(r));
        }

        [Fact]
        public void MoreThanFifteenAliasesSentUnchanged()
        {
            var aliases = Enumerable.Range(1, 16).Select(i => "a" + i).ToList();
            var r = NewRequest();
            r.ReturnSignals = aliases;
            Assert.Equal("?return_signals=" + string.Join(",", aliases), Query(r));
        }

        [Fact]
        public void ComposesWithOtherOptions()
        {
            var r = NewRequest();
            r.AbuseTypes.Add("payment_abuse");
            r.ReturnScore = true;
            r.ReturnWorkflowStatus = true;
            r.ReturnRouteInfo = true;
            r.IncludeScorePercentile = true;
            r.ReturnSignals.Add("country");
            Assert.Equal("?abuse_types=payment_abuse&return_score=true&return_workflow_status=true&return_route_info=true&return_signals=country&fields=SCORE_PERCENTILES",
                         Query(r));
        }

        [Fact]
        public void ResponseWithSignalsAndErrors()
        {
            const string json = @"{""status"":0,""score_response"":{""status"":0,
                ""signals"":{""country"":""US"",""ip_network"":null,""account_age_days"":""412.0""},
                ""signal_errors"":{""not_a_real_signal"":""INVALID_SIGNAL"",""is_browser_login"":""SOMETHING_NEW""}}}";
            var s = JsonConvert.DeserializeObject<EventResponse>(json)!.ScoreResponse;

            Assert.Equal(3, s.Signals.Count);
            Assert.Equal("US", s.Signals["country"]);
            Assert.True(s.Signals.ContainsKey("ip_network"));
            Assert.Null(s.Signals["ip_network"]);
            Assert.Equal("412.0", s.Signals["account_age_days"]);
            Assert.Equal("INVALID_SIGNAL", s.SignalErrors["not_a_real_signal"]);
            Assert.Equal("SOMETHING_NEW", s.SignalErrors["is_browser_login"]);
        }

        [Fact]
        public void ResponseWithNeitherField()
        {
            var s = JsonConvert.DeserializeObject<EventResponse>(@"{""status"":0,""score_response"":{""status"":0}}")!.ScoreResponse;
            Assert.Null(s.Signals);
            Assert.Null(s.SignalErrors);
        }

        [Fact]
        public void ResponseWithOnlySignalErrors()
        {
            var s = JsonConvert.DeserializeObject<EventResponse>(@"{""status"":0,""score_response"":{""status"":0,""signal_errors"":{""x"":""INVALID_SIGNAL""}}}")!.ScoreResponse;
            Assert.Null(s.Signals);
            Assert.Equal("INVALID_SIGNAL", s.SignalErrors["x"]);
        }
    }
}
