
#nullable enable

namespace Weaviate
{
    /// <summary>
    /// How the per-target results of a multi-target vector search are combined into one ranking.
    /// </summary>
    public sealed partial class SearchTargetCombination
    {
        /// <summary>
        /// The combination method: `sum`, `average` or `minimum` of the per-target distances, `manualWeights` (weighted sum of the distances) or `relativeScore` (weighted sum of the normalized distances). Omitted with several target vectors defaults to `minimum`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("method")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Weaviate.JsonConverters.SearchTargetCombinationMethodJsonConverter))]
        public global::Weaviate.SearchTargetCombinationMethod? Method { get; set; }

        /// <summary>
        /// The weight of each target vector, keyed by target vector name, e.g. `{"title": 0.7, "body": 0.3}`. Required, with one entry per target vector, for `manualWeights` and `relativeScore`; not allowed for the other methods.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("weights")]
        public global::System.Collections.Generic.Dictionary<string, double>? Weights { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchTargetCombination" /> class.
        /// </summary>
        /// <param name="method">
        /// The combination method: `sum`, `average` or `minimum` of the per-target distances, `manualWeights` (weighted sum of the distances) or `relativeScore` (weighted sum of the normalized distances). Omitted with several target vectors defaults to `minimum`.
        /// </param>
        /// <param name="weights">
        /// The weight of each target vector, keyed by target vector name, e.g. `{"title": 0.7, "body": 0.3}`. Required, with one entry per target vector, for `manualWeights` and `relativeScore`; not allowed for the other methods.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SearchTargetCombination(
            global::Weaviate.SearchTargetCombinationMethod? method,
            global::System.Collections.Generic.Dictionary<string, double>? weights)
        {
            this.Method = method;
            this.Weights = weights;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchTargetCombination" /> class.
        /// </summary>
        public SearchTargetCombination()
        {
        }

    }
}