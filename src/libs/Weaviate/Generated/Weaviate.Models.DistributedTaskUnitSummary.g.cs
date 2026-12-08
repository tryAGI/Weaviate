
#nullable enable

namespace Weaviate
{
    /// <summary>
    /// The task's unit totals.
    /// </summary>
    public sealed partial class DistributedTaskUnitSummary
    {
        /// <summary>
        /// The number of units per unit status.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("counts")]
        public global::System.Collections.Generic.Dictionary<string, int>? Counts { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DistributedTaskUnitSummary" /> class.
        /// </summary>
        /// <param name="counts">
        /// The number of units per unit status.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DistributedTaskUnitSummary(
            global::System.Collections.Generic.Dictionary<string, int>? counts)
        {
            this.Counts = counts;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DistributedTaskUnitSummary" /> class.
        /// </summary>
        public DistributedTaskUnitSummary()
        {
        }

    }
}