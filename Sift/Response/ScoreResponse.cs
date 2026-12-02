using Newtonsoft.Json;
using System.Collections.Generic;

namespace Sift
{
    public class ScoreResponse : SiftResponse
    {
        [JsonProperty("user_id")]
        public string UserId { get; set; }

        [JsonProperty("scores")]
        public Dictionary<string, ScoreJson> Scores { get; set; }

        [JsonProperty("entity_type")]
        public string  EntityType { get; set; }

        [JsonProperty("entity_id")]
        public string EntityId { get; set; }

        [JsonProperty("latest_decisions")]
        public Dictionary<string, DecisionJson> LatestDecisions { get; set; }

        [JsonProperty("latest_labels")]
        public Dictionary<string, LabelJson> LatestLabels { get; set; }

        [JsonProperty("workflow_statuses")]
        public List<WorkflowStatusResponse> WorkflowStatuses { get; set; }

        /// <summary>
        /// Alias to value, present when return_signals was used. Every value is a string
        /// (even numeric features) and may be null. Keys are alias names, not property names.
        /// </summary>
        [JsonProperty("signals")]
        public Dictionary<string, string> Signals { get; set; }

        /// <summary>
        /// Alias to error string for failed aliases (e.g. INVALID_SIGNAL, NOT_SUPPORTED_FOR_PRODUCT).
        /// Kept as strings so unknown values from the server do not break parsing.
        /// </summary>
        [JsonProperty("signal_errors")]
        public Dictionary<string, string> SignalErrors { get; set; }

        public class ScoreJson
        {
            [JsonProperty("score")]
            public double Score { get; set; }

            [JsonProperty("reasons")]
            public List<ReasonJson> Reasons { get; set; }

            [JsonProperty("time")]
            public long Time { get; set; }
            
            [JsonProperty("percentiles")]
            public Dictionary<string, decimal> Percentiles { get; set; }
        }

        public class DecisionJson
        {
            [JsonProperty("id")]
            public string id { get; set; }

            [JsonProperty("type")]
            public string type { get; set; }

            [JsonProperty("source")]
            public string source { get; set; }

            [JsonProperty("time")]
            public long Time { get; set; }

            [JsonProperty("description")]
            public string description { get; set; }
        }

        public class LabelJson
        {
            [JsonProperty("is_bad")]
            public bool IsBad { get; set; }

            [JsonProperty("description")]
            public string Description { get; set; }

            [JsonProperty("time")]
            public long Time { get; set; }

            [JsonProperty("is_fraud")]
            public bool is_fraud { get; set; }
        }

        public class ReasonJson
        {
            [JsonProperty("name")]
            public string Name { get; set; }

            [JsonProperty("value")]
            public object Value { get; set; }

            [JsonProperty("details")]
            public Dictionary<string, object> Details { get; set; }
        }
    }
}
