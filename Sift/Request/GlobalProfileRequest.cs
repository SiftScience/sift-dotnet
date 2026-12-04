using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;

namespace Sift
{
    public class GlobalProfileRequest : SiftRequest
    {
        static readonly String GlobalProfileUrl = @"https://api.sift.com/v3/accounts/{0}/global_profile/users/{1}";

        public string AccountId { get; set; }
        public string UserId { get; set; }
        public bool? GlobalOnly { get; set; }
        public bool? IncludeOwnData { get; set; }

        public override HttpRequestMessage Request
        {
            get
            {
                if (String.IsNullOrWhiteSpace(AccountId))
                {
                    throw new MissingFieldException("AccountId is required.");
                }

                if (String.IsNullOrWhiteSpace(UserId))
                {
                    throw new MissingFieldException("UserId is required and must not be blank.");
                }

                var request = new HttpRequestMessage(HttpMethod.Get, Url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.Default.GetBytes(ApiKey)));
                return request;
            }
        }

        protected override Uri Url
        {
            get
            {
                var url = new Uri(String.Format(GlobalProfileUrl,
                                                Uri.EscapeDataString(AccountId),
                                                Uri.EscapeDataString(UserId)));

                if (GlobalOnly.HasValue)
                {
                    url = url.AddQuery("global_only", GlobalOnly.Value.ToString().ToLowerInvariant());
                }

                if (IncludeOwnData.HasValue)
                {
                    url = url.AddQuery("include_own_data", IncludeOwnData.Value.ToString().ToLowerInvariant());
                }

                return url;
            }
        }
    }

    public class GlobalProfileLookupRequest : SiftRequest
    {
        static readonly String GlobalProfileLookupUrl = @"https://api.sift.com/v3/accounts/{0}/global_profile/lookup";

        const int MaxEmailLength = 320;

        // TODO(ATLAS-548): the server will start requiring country codes (E.164) for phone numbers.
        public static readonly Regex E164Pattern = new Regex(@"^\+[1-9][0-9]{7,14}$", RegexOptions.Compiled);

        static readonly Regex PhoneSeparators = new Regex(@"[\s\-.()]", RegexOptions.Compiled);

        [JsonIgnore]
        public string AccountId { get; set; }

        [JsonIgnore]
        public override string ApiKey { get; set; }

        [JsonIgnore]
        public bool? GlobalOnly { get; set; }

        [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
        public string Email { get; set; }

        [JsonProperty("phone", NullValueHandling = NullValueHandling.Ignore)]
        public string Phone { get; set; }

        [JsonIgnore]
        public override HttpRequestMessage Request
        {
            get
            {
                if (String.IsNullOrWhiteSpace(AccountId))
                {
                    throw new MissingFieldException("AccountId is required.");
                }

                var email = Email == null ? "" : Email.Trim();
                if (email.Length == 0)
                {
                    throw new MissingFieldException("Email is required and must not be blank.");
                }

                if (email.Length > MaxEmailLength)
                {
                    throw new InvalidFieldException("Email must be at most 320 characters.");
                }

                string phone = null;
                if (!String.IsNullOrWhiteSpace(Phone))
                {
                    phone = PhoneSeparators.Replace(Phone, "");
                    if (!E164Pattern.IsMatch(phone))
                    {
                        throw new InvalidFieldException("Phone must be in E.164 format, e.g. +14806918794.");
                    }
                }

                var request = new HttpRequestMessage(HttpMethod.Post, Url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.Default.GetBytes(ApiKey)));
                var body = new Dictionary<string, string> { { "email", email } };
                if (phone != null)
                {
                    body["phone"] = phone;
                }
                request.Content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
                return request;
            }
        }

        [JsonIgnore]
        protected override Uri Url
        {
            get
            {
                var url = new Uri(String.Format(GlobalProfileLookupUrl,
                                                Uri.EscapeDataString(AccountId)));

                if (GlobalOnly.HasValue)
                {
                    url = url.AddQuery("global_only", GlobalOnly.Value.ToString().ToLowerInvariant());
                }

                return url;
            }
        }
    }
}
