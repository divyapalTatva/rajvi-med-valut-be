using MedVault.Application.Interfaces;
using MedVault.Domain.DataModels.Request;
using MedVault.Shared.Constants;
using MedVault.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace MedVault.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpPost("login")]
        public async Task<CommonResponse<TokenResponse>> Login([FromBody] LoginRequest request)
        {
            try
            {
                if(request.Username.IsNullOrEmpty() || request.Password.IsNullOrEmpty())
                {
                    return new CommonResponse<TokenResponse>
                    {
                        Data = null,
                        Message = MessageConstants.BadRequest,
                        Result = false,
                        StatusCode = StatusCodeConstants.BadRequest,
                    };
                }
                var tokenResponse = await _authenticationService.Login(request.Username, request.Password);
                if(tokenResponse == null)
                {
                    return new CommonResponse<TokenResponse>
                    {
                        Data = null,
                        Message = MessageConstants.UserNotFound,
                        Result = false,
                        StatusCode = StatusCodeConstants.NotFound,
                    };
                }
                else
                {
                    return new CommonResponse<TokenResponse>
                    {
                        Data = tokenResponse,
                        Message = MessageConstants.LoginSuccess,
                        Result = false,
                        StatusCode = StatusCodeConstants.Ok,
                    };
                }
            }
            catch (Exception ex)
            {
                return new CommonResponse<TokenResponse>
                {
                    Data = null,
                    Message = ex.Message,
                    Result = false,
                    StatusCode = StatusCodeConstants.InternalServerError,
                };
            }
        }
    }
}
