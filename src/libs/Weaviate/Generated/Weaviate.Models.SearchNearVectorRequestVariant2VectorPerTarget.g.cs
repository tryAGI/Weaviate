
#nullable enable

namespace Weaviate
{
    /// <summary>
    /// One query vector per target vector, keyed by target vector name, e.g. `{"title": [0.1, 0.2], "body": [0.3, 0.4, 0.5]}`. The keys must be exactly the request's target vectors. Each value has the form of `vector`. Exactly one of `vector` and `vectorPerTarget` must be set.
    /// </summary>
    public sealed partial class SearchNearVectorRequestVariant2VectorPerTarget
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}