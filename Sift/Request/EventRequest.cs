using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text;

namespace Sift
{
    public class EventRequest : SiftRequest
    {
        static readonly String EventsUrl = "https://api.sift.com/v205/events";

        public SiftEvent Event { get; set; }
        public List<String> AbuseTypes { get; set; } = new List<string>();

        /// <summary>
        /// Aliases of signals to return in the response (<c>return_signals</c>). Null, blank and
        /// duplicate entries are dropped; entries are trimmed. The server accepts at most 15 aliases
        /// and rejects the whole request otherwise (not enforced client-side).
        /// Only takes effect with a synchronous option: <see cref="ReturnScore"/> or
        /// <see cref="ReturnWorkflowStatus"/>; otherwise it is silently ignored. It does NOT enable one for you.
        /// </summary>
        public List<String> ReturnSignals { get; set; } = new List<string>();
        public List<String> fields { get; set; } = new List<string>();
        public bool IncludeScorePercentile { get; set; }
        public bool ReturnScore { get; set; }
        public bool ReturnWorkflowStatus { get; set; }
        public bool ReturnRouteInfo { get; set; }
        public bool ForceWorkflowRun { get; set; }
        public bool ReturnWarnings { get; set; }

        public override HttpRequestMessage Request
        {
            get
            {
                var request = new HttpRequestMessage(HttpMethod.Post, Url);
                Event.AddApiKey(ApiKey);
                request.Content = new StringContent(Event.ToJson(), Encoding.UTF8, "application/json");
                return request;
            }
        }

        protected override Uri Url
        {
            get
            {
                var url = new Uri(EventsUrl);

                if (AbuseTypes.Count > 0)
                {
                    url = url.AddQuery("abuse_types", string.Join(",", AbuseTypes));
                }
                
                if (IncludeScorePercentile)
                {
                    fields.Add("SCORE_PERCENTILES");
                }

                if (ReturnScore)
                {
                    url = url.AddQuery("return_score", "true");
                }

                if (ReturnWorkflowStatus)
                {
                    url = url.AddQuery("return_workflow_status", "true");
                }

                if (ReturnRouteInfo)
                {
                    url = url.AddQuery("return_route_info", "true");
                }

                var signals = (ReturnSignals ?? new List<string>())
                    .Where(a => !string.IsNullOrWhiteSpace(a))
                    .Select(a => a.Trim())
                    .Distinct()
                    .ToList();
                if (signals.Count > 0)
                {
                    url = url.AddQuery("return_signals", string.Join(",", signals));
                }

                if (ForceWorkflowRun)
                {
                    url = url.AddQuery("force_workflow_run", "true");
                }
                if (ReturnWarnings)
                {
                    fields.Add("warnings");
                }
                if (fields.Any())
                {
                    url = url.AddQuery("fields", string.Join(",", fields));
                }

                return url;
            }
        }
    }
}