
#nullable enable

namespace Weaviate
{
    /// <summary>
    /// The weight of each target vector, keyed by target vector name, e.g. `{"title": 0.7, "body": 0.3}`. Required, with one entry per target vector, for `manualWeights` and `relativeScore`; not allowed for the other methods.
    /// </summary>
    public sealed partial class SearchTargetCombinationWeights
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}