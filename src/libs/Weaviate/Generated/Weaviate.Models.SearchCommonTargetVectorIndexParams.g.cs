
#nullable enable

namespace Weaviate
{
    /// <summary>
    /// Per-target overrides of vectorIndexParams keyed by target vector name, e.g. {"title": {"ef": 256}}. Unset fields fall back to vectorIndexParams, then to the collection config.
    /// </summary>
    public sealed partial class SearchCommonTargetVectorIndexParams
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}