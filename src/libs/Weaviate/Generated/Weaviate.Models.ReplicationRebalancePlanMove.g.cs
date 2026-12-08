
#nullable enable

namespace Weaviate
{
    /// <summary>
    /// One replica move.
    /// </summary>
    public sealed partial class ReplicationRebalancePlanMove
    {
        /// <summary>
        /// The unique identifier (ID) of the move within the plan.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// The name of the collection the shard belongs to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("collection")]
        public string? Collection { get; set; }

        /// <summary>
        /// The name of the shard whose replica moves.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("shard")]
        public string? Shard { get; set; }

        /// <summary>
        /// The name of the node the replica moves away from.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sourceNode")]
        public string? SourceNode { get; set; }

        /// <summary>
        /// The name of the node the replica moves to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("targetNode")]
        public string? TargetNode { get; set; }

        /// <summary>
        /// The estimated number of bytes the move copies.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("estimatedBytes")]
        public long? EstimatedBytes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReplicationRebalancePlanMove" /> class.
        /// </summary>
        /// <param name="id">
        /// The unique identifier (ID) of the move within the plan.
        /// </param>
        /// <param name="collection">
        /// The name of the collection the shard belongs to.
        /// </param>
        /// <param name="shard">
        /// The name of the shard whose replica moves.
        /// </param>
        /// <param name="sourceNode">
        /// The name of the node the replica moves away from.
        /// </param>
        /// <param name="targetNode">
        /// The name of the node the replica moves to.
        /// </param>
        /// <param name="estimatedBytes">
        /// The estimated number of bytes the move copies.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReplicationRebalancePlanMove(
            string? id,
            string? collection,
            string? shard,
            string? sourceNode,
            string? targetNode,
            long? estimatedBytes)
        {
            this.Id = id;
            this.Collection = collection;
            this.Shard = shard;
            this.SourceNode = sourceNode;
            this.TargetNode = targetNode;
            this.EstimatedBytes = estimatedBytes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReplicationRebalancePlanMove" /> class.
        /// </summary>
        public ReplicationRebalancePlanMove()
        {
        }

    }
}