
#nullable enable

namespace Weaviate
{
    /// <summary>
    /// The combination method: `sum`, `average` or `minimum` of the per-target distances, `manualWeights` (weighted sum of the distances) or `relativeScore` (weighted sum of the normalized distances). Omitted with several target vectors defaults to `minimum`.
    /// </summary>
    public enum SearchTargetCombinationMethod
    {
        /// <summary>
        /// `sum`, `average` or `minimum` of the per-target distances, `manualWeights` (weighted sum of the distances) or `relativeScore` (weighted sum of the normalized distances). Omitted with several target vectors defaults to `minimum`.
        /// </summary>
        Average,
        /// <summary>
        /// `sum`, `average` or `minimum` of the per-target distances, `manualWeights` (weighted sum of the distances) or `relativeScore` (weighted sum of the normalized distances). Omitted with several target vectors defaults to `minimum`.
        /// </summary>
        ManualWeights,
        /// <summary>
        /// `sum`, `average` or `minimum` of the per-target distances, `manualWeights` (weighted sum of the distances) or `relativeScore` (weighted sum of the normalized distances). Omitted with several target vectors defaults to `minimum`.
        /// </summary>
        Minimum,
        /// <summary>
        /// `sum`, `average` or `minimum` of the per-target distances, `manualWeights` (weighted sum of the distances) or `relativeScore` (weighted sum of the normalized distances). Omitted with several target vectors defaults to `minimum`.
        /// </summary>
        RelativeScore,
        /// <summary>
        /// `sum`, `average` or `minimum` of the per-target distances, `manualWeights` (weighted sum of the distances) or `relativeScore` (weighted sum of the normalized distances). Omitted with several target vectors defaults to `minimum`.
        /// </summary>
        Sum,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SearchTargetCombinationMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SearchTargetCombinationMethod value)
        {
            return value switch
            {
                SearchTargetCombinationMethod.Average => "average",
                SearchTargetCombinationMethod.ManualWeights => "manualWeights",
                SearchTargetCombinationMethod.Minimum => "minimum",
                SearchTargetCombinationMethod.RelativeScore => "relativeScore",
                SearchTargetCombinationMethod.Sum => "sum",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SearchTargetCombinationMethod? ToEnum(string value)
        {
            return value switch
            {
                "average" => SearchTargetCombinationMethod.Average,
                "manualWeights" => SearchTargetCombinationMethod.ManualWeights,
                "minimum" => SearchTargetCombinationMethod.Minimum,
                "relativeScore" => SearchTargetCombinationMethod.RelativeScore,
                "sum" => SearchTargetCombinationMethod.Sum,
                _ => null,
            };
        }
    }
}