using Microsoft.AspNetCore.Authorization;
using static MedVault.Shared.Enums.Enum;

namespace MedVault.API.Configurations
{
    public class AuthorizeRoles : AuthorizeAttribute
    {
        public AuthorizeRoles(UserRole[] roles)
        {
            Roles = string.Join(", ", roles.Select(x => x.GetHashCode().ToString()));
        }
    }
}
