
#nullable enable

namespace Weaviate
{
    /// <summary>
    /// HNSW filter strategy for this request: sweeping, acorn or pathseer. Omitted uses the collection's vectorIndexConfig. Only affects filtered searches.
    /// </summary>
    public enum SearchVectorIndexParamsFilterStrategy
    {
        /// <summary>
        /// sweeping, acorn or pathseer. Omitted uses the collection's vectorIndexConfig. Only affects filtered searches.
        /// </summary>
        Acorn,
        /// <summary>
        /// sweeping, acorn or pathseer. Omitted uses the collection's vectorIndexConfig. Only affects filtered searches.
        /// </summary>
        Pathseer,
        /// <summary>
        /// sweeping, acorn or pathseer. Omitted uses the collection's vectorIndexConfig. Only affects filtered searches.
        /// </summary>
        Sweeping,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SearchVectorIndexParamsFilterStrategyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SearchVectorIndexParamsFilterStrategy value)
        {
            return value switch
            {
                SearchVectorIndexParamsFilterStrategy.Acorn => "acorn",
                SearchVectorIndexParamsFilterStrategy.Pathseer => "pathseer",
                SearchVectorIndexParamsFilterStrategy.Sweeping => "sweeping",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SearchVectorIndexParamsFilterStrategy? ToEnum(string value)
        {
            return value switch
            {
                "acorn" => SearchVectorIndexParamsFilterStrategy.Acorn,
                "pathseer" => SearchVectorIndexParamsFilterStrategy.Pathseer,
                "sweeping" => SearchVectorIndexParamsFilterStrategy.Sweeping,
                _ => null,
            };
        }
    }
}