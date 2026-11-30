
#nullable enable

namespace Weaviate
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SearchNearVectorRequestVariant2
    {
        /// <summary>
        /// The query vector, as a non-empty array of numbers that fit a 32-bit float, e.g. `[0.12, -0.3, 0.98]`. It must have the dimensionality of the vector space it is searched against, that is of the collection's (target) vector. Exactly one of `vector` and `vectorPerTarget` must be set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("vector")]
        public object? Vector { get; set; }

        /// <summary>
        /// One query vector per target vector, keyed by target vector name, e.g. `{"title": [0.1, 0.2], "body": [0.3, 0.4, 0.5]}`. The keys must be exactly the request's target vectors. Each value has the form of `vector`. Exactly one of `vector` and `vectorPerTarget` must be set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("vectorPerTarget")]
        public object? VectorPerTarget { get; set; }

        /// <summary>
        /// Minimum normalized certainty of a match. Only for cosine-distance vector indexes. Mutually exclusive with `distance`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("certainty")]
        public double? Certainty { get; set; }

        /// <summary>
        /// Maximum vector distance of a match. Mutually exclusive with `certainty`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("distance")]
        public double? Distance { get; set; }

        /// <summary>
        /// The named vector to search (the query vector is compared against the vectors stored under this name, and must match their dimensionality). Required when the collection has more than one named vector, unless `targetVectors` is set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("targetVector")]
        public string? TargetVector { get; set; }

        /// <summary>
        /// The named vectors to search, for a multi-target search. Mutually exclusive with `targetVector`. The per-target results are merged as `targetCombination` specifies.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("targetVectors")]
        public global::System.Collections.Generic.IList<string>? TargetVectors { get; set; }

        /// <summary>
        /// How the per-target results of a multi-target vector search are combined into one ranking.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("targetCombination")]
        public global::Weaviate.SearchTargetCombination? TargetCombination { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchNearVectorRequestVariant2" /> class.
        /// </summary>
        /// <param name="vector">
        /// The query vector, as a non-empty array of numbers that fit a 32-bit float, e.g. `[0.12, -0.3, 0.98]`. It must have the dimensionality of the vector space it is searched against, that is of the collection's (target) vector. Exactly one of `vector` and `vectorPerTarget` must be set.
        /// </param>
        /// <param name="vectorPerTarget">
        /// One query vector per target vector, keyed by target vector name, e.g. `{"title": [0.1, 0.2], "body": [0.3, 0.4, 0.5]}`. The keys must be exactly the request's target vectors. Each value has the form of `vector`. Exactly one of `vector` and `vectorPerTarget` must be set.
        /// </param>
        /// <param name="certainty">
        /// Minimum normalized certainty of a match. Only for cosine-distance vector indexes. Mutually exclusive with `distance`.
        /// </param>
        /// <param name="distance">
        /// Maximum vector distance of a match. Mutually exclusive with `certainty`.
        /// </param>
        /// <param name="targetVector">
        /// The named vector to search (the query vector is compared against the vectors stored under this name, and must match their dimensionality). Required when the collection has more than one named vector, unless `targetVectors` is set.
        /// </param>
        /// <param name="targetVectors">
        /// The named vectors to search, for a multi-target search. Mutually exclusive with `targetVector`. The per-target results are merged as `targetCombination` specifies.
        /// </param>
        /// <param name="targetCombination">
        /// How the per-target results of a multi-target vector search are combined into one ranking.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SearchNearVectorRequestVariant2(
            object? vector,
            object? vectorPerTarget,
            double? certainty,
            double? distance,
            string? targetVector,
            global::System.Collections.Generic.IList<string>? targetVectors,
            global::Weaviate.SearchTargetCombination? targetCombination)
        {
            this.Vector = vector;
            this.VectorPerTarget = vectorPerTarget;
            this.Certainty = certainty;
            this.Distance = distance;
            this.TargetVector = targetVector;
            this.TargetVectors = targetVectors;
            this.TargetCombination = targetCombination;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchNearVectorRequestVariant2" /> class.
        /// </summary>
        public SearchNearVectorRequestVariant2()
        {
        }

    }
}