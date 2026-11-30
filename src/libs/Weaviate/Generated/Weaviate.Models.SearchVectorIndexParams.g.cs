
#nullable enable

namespace Weaviate
{
    /// <summary>
    /// Per-request tuning of the vector index search.
    /// </summary>
    public sealed partial class SearchVectorIndexParams
    {
        /// <summary>
        /// HNSW ef for this request, at least the request's limit. Omitted or 0 uses the collection's vectorIndexConfig; in a hybrid search the vector leg fetches at least QUERY_HYBRID_MAXIMUM_RESULTS candidates. Ignored by other index types. At most HNSW_MAX_SEARCH_EF.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ef")]
        public long? Ef { get; set; }

        /// <summary>
        /// HFresh searchProbe for this request, at least the request's limit. Omitted or 0 uses the collection's vectorIndexConfig; in a hybrid search the vector leg fetches at least QUERY_HYBRID_MAXIMUM_RESULTS candidates. Ignored by other index types. At most HFRESH_MAX_SEARCH_PROBE.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("searchProbe")]
        public long? SearchProbe { get; set; }

        /// <summary>
        /// HNSW filter strategy for this request: sweeping, acorn or pathseer. Omitted uses the collection's vectorIndexConfig. Only affects filtered searches.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filterStrategy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Weaviate.JsonConverters.SearchVectorIndexParamsFilterStrategyJsonConverter))]
        public global::Weaviate.SearchVectorIndexParamsFilterStrategy? FilterStrategy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchVectorIndexParams" /> class.
        /// </summary>
        /// <param name="ef">
        /// HNSW ef for this request, at least the request's limit. Omitted or 0 uses the collection's vectorIndexConfig; in a hybrid search the vector leg fetches at least QUERY_HYBRID_MAXIMUM_RESULTS candidates. Ignored by other index types. At most HNSW_MAX_SEARCH_EF.
        /// </param>
        /// <param name="searchProbe">
        /// HFresh searchProbe for this request, at least the request's limit. Omitted or 0 uses the collection's vectorIndexConfig; in a hybrid search the vector leg fetches at least QUERY_HYBRID_MAXIMUM_RESULTS candidates. Ignored by other index types. At most HFRESH_MAX_SEARCH_PROBE.
        /// </param>
        /// <param name="filterStrategy">
        /// HNSW filter strategy for this request: sweeping, acorn or pathseer. Omitted uses the collection's vectorIndexConfig. Only affects filtered searches.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SearchVectorIndexParams(
            long? ef,
            long? searchProbe,
            global::Weaviate.SearchVectorIndexParamsFilterStrategy? filterStrategy)
        {
            this.Ef = ef;
            this.SearchProbe = searchProbe;
            this.FilterStrategy = filterStrategy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchVectorIndexParams" /> class.
        /// </summary>
        public SearchVectorIndexParams()
        {
        }

    }
}