using Ark.Tools.Authorization;
using Ark.Tools.Authorization.Requirement;


namespace DecentSilvia.Common.Auth
{
    public class AdminPolicy : AuthorizationPolicy
    {
        protected override void Build(AuthorizationPolicyBuilder builder)
        {
            builder.RequireUserPermission(Permissions.Admin);
        }
    }
}
