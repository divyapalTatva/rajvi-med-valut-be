using MedVault.Shared.Models;

namespace MedVault.Application.Interfaces
{
    public interface IAuthenticationService
    {
        public Task<TokenResponse> Login(string username, string password);
    }
}
