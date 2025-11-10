using Microsoft.AspNetCore.Identity;
using static MedVault.Shared.Enums.Enum;

namespace MedVault.Shared.Models
{
    public class TokenResponse
    {
        public string AccessToken { get; set; }
        public int Role { get; set; }
    }
}
