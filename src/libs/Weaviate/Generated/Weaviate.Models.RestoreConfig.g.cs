
#nullable enable

namespace Weaviate
{
    /// <summary>
    /// Backup custom configuration
    /// </summary>
    public sealed partial class RestoreConfig
    {
        /// <summary>
        /// name of the endpoint, e.g. s3.amazonaws.com
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("Endpoint")]
        public string? Endpoint { get; set; }

        /// <summary>
        /// Name of the bucket, container, volume, etc
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("Bucket")]
        public string? Bucket { get; set; }

        /// <summary>
        /// Path within the bucket
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("Path")]
        public string? Path { get; set; }

        /// <summary>
        /// Desired CPU core utilization ranging from 1%-80%<br/>
        /// Default Value: 50
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("CPUPercentage")]
        public int? CPUPercentage { get; set; }

        /// <summary>
        /// How roles should be restored. `all` replaces the whole RBAC store with the backup's RBAC snapshot and requires the `backups/roles/*` permission; `noRestore` leaves existing roles untouched.<br/>
        /// Default Value: noRestore
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rolesOptions")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Weaviate.JsonConverters.RestoreConfigRolesOptionsJsonConverter))]
        public global::Weaviate.RestoreConfigRolesOptions? RolesOptions { get; set; }

        /// <summary>
        /// How users should be restored. `all` replaces the whole dynamic-user store with the backup's user snapshot and requires the `backups/users/*` permission; `noRestore` leaves existing users untouched.<br/>
        /// Default Value: noRestore
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usersOptions")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Weaviate.JsonConverters.RestoreConfigUsersOptionsJsonConverter))]
        public global::Weaviate.RestoreConfigUsersOptions? UsersOptions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RestoreConfig" /> class.
        /// </summary>
        /// <param name="endpoint">
        /// name of the endpoint, e.g. s3.amazonaws.com
        /// </param>
        /// <param name="bucket">
        /// Name of the bucket, container, volume, etc
        /// </param>
        /// <param name="path">
        /// Path within the bucket
        /// </param>
        /// <param name="cPUPercentage">
        /// Desired CPU core utilization ranging from 1%-80%<br/>
        /// Default Value: 50
        /// </param>
        /// <param name="rolesOptions">
        /// How roles should be restored. `all` replaces the whole RBAC store with the backup's RBAC snapshot and requires the `backups/roles/*` permission; `noRestore` leaves existing roles untouched.<br/>
        /// Default Value: noRestore
        /// </param>
        /// <param name="usersOptions">
        /// How users should be restored. `all` replaces the whole dynamic-user store with the backup's user snapshot and requires the `backups/users/*` permission; `noRestore` leaves existing users untouched.<br/>
        /// Default Value: noRestore
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RestoreConfig(
            string? endpoint,
            string? bucket,
            string? path,
            int? cPUPercentage,
            global::Weaviate.RestoreConfigRolesOptions? rolesOptions,
            global::Weaviate.RestoreConfigUsersOptions? usersOptions)
        {
            this.Endpoint = endpoint;
            this.Bucket = bucket;
            this.Path = path;
            this.CPUPercentage = cPUPercentage;
            this.RolesOptions = rolesOptions;
            this.UsersOptions = usersOptions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RestoreConfig" /> class.
        /// </summary>
        public RestoreConfig()
        {
        }

    }
}