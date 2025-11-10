using MedVault.Application.Interfaces;
using MedVault.Domain.Models;
using MedVault.Infrastructure.Interfaces;
using MedVault.Shared.Helpers;
using MedVault.Shared.Models;

namespace MedVault.Application.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _userRepository;
        private readonly AuthenticationHelper _authenticationHelper;

        public AuthenticationService(IUserRepository userRepository, AuthenticationHelper authenticationHelper)
        {
            _authenticationHelper = authenticationHelper;
            _userRepository = userRepository;
        }
        public async Task<TokenResponse> Login(string username, string password)
        {
            User user = await _userRepository.GetUserByCredentials(username,password);
            if(user == null)
            {
                return null;
            }
            var token = _authenticationHelper.GenerateAccessToken(new Authentication
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = user.Role.ToString()
            });
            TokenResponse tokenResponse = new TokenResponse
            {
                AccessToken = token,
                Role = Convert.ToInt32(user.Role)
            };
            return tokenResponse;
        }
    }
}
