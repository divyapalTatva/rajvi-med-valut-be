using Carter;
using MedVault.Application.Interfaces;
using MedVault.Domain.DataModels.Response;
using MedVault.Domain.Models;
using MedVault.Shared.Constants;
using MedVault.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace MedVault.API.Endpoints
{
    public class CommonEndpoint : CarterModule
    {
        private readonly ICommonService _commonService;
        public CommonEndpoint(ICommonService commonService) : base("api/common")
        {
            _commonService = commonService;
            RequireAuthorization();
        }

        public override void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/", GetDoctorSpecializations);
        }

        public async Task<CommonResponse<List<DoctorSpecializationResponse>>> GetDoctorSpecializations()
        {
            try
            {
                var doctorSpecializations = await _commonService.GetDoctorSpecializations();
                if(doctorSpecializations == null)
                {
                    return new CommonResponse<List<DoctorSpecializationResponse>>
                    {
                        Data = null,
                        Message = MessageConstants.NotFound,
                        StatusCode = StatusCodeConstants.NotFound,
                        Result = false
                    };
                }
                else
                {
                    return new CommonResponse<List<DoctorSpecializationResponse>>
                    {
                        Data = doctorSpecializations,
                        Message = MessageConstants.Ok,
                        StatusCode = StatusCodeConstants.Ok,
                        Result = true
                    };
                }
            }
            catch (Exception ex)
            {
                return new CommonResponse<List<DoctorSpecializationResponse>>
                {
                    Data = null,
                    Message = ex.Message,
                    StatusCode = StatusCodeConstants.InternalServerError,
                    Result = true
                };
            }
        }
    }
}
