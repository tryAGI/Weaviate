
#nullable enable

namespace Weaviate
{
    /// <summary>
    /// Resources applicable for backup actions. At most one of `collection`, `user` and `role` may be set; with none set, the permission applies to all collections.
    /// </summary>
    public sealed partial class PermissionBackups
    {
        /// <summary>
        /// A string that specifies which collections this permission applies to. Can be an exact collection name or a regex pattern. The default value `*` applies the permission to all collections. Cannot be combined with `user` or `role`.<br/>
        /// Default Value: *
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("collection")]
        public string? Collection { get; set; }

        /// <summary>
        /// A string that specifies which dynamic users this permission allows to be backed up. Can be an exact user ID or a regex pattern; `*` applies the permission to all users. Restoring replaces the whole user store, so a restore that applies users, with its status and cancellation, requires `*`. The status, cancellation and listing of a backup require the users it names; one capturing the whole store requires `*`. Cannot be combined with `collection` or `role`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user")]
        public string? User { get; set; }

        /// <summary>
        /// A string that specifies which custom roles this permission allows to be backed up. Can be an exact role name or a regex pattern; `*` applies the permission to all roles. Restoring replaces the whole RBAC store, so a restore that applies roles, with its status and cancellation, requires `*`. The status, cancellation and listing of a backup require the roles it names; one capturing the whole RBAC state requires `*`. Cannot be combined with `collection` or `user`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        public string? Role { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PermissionBackups" /> class.
        /// </summary>
        /// <param name="collection">
        /// A string that specifies which collections this permission applies to. Can be an exact collection name or a regex pattern. The default value `*` applies the permission to all collections. Cannot be combined with `user` or `role`.<br/>
        /// Default Value: *
        /// </param>
        /// <param name="user">
        /// A string that specifies which dynamic users this permission allows to be backed up. Can be an exact user ID or a regex pattern; `*` applies the permission to all users. Restoring replaces the whole user store, so a restore that applies users, with its status and cancellation, requires `*`. The status, cancellation and listing of a backup require the users it names; one capturing the whole store requires `*`. Cannot be combined with `collection` or `role`.
        /// </param>
        /// <param name="role">
        /// A string that specifies which custom roles this permission allows to be backed up. Can be an exact role name or a regex pattern; `*` applies the permission to all roles. Restoring replaces the whole RBAC store, so a restore that applies roles, with its status and cancellation, requires `*`. The status, cancellation and listing of a backup require the roles it names; one capturing the whole RBAC state requires `*`. Cannot be combined with `collection` or `user`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PermissionBackups(
            string? collection,
            string? user,
            string? role)
        {
            this.Collection = collection;
            this.User = user;
            this.Role = role;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PermissionBackups" /> class.
        /// </summary>
        public PermissionBackups()
        {
        }

    }
}