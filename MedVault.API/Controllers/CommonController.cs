using MedVault.API.Configurations;
using MedVault.Application.Interfaces;
using MedVault.Domain.DataModels.Response;
using MedVault.Domain.Models;
using MedVault.Shared.Constants;
using MedVault.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using static MedVault.Shared.Enums.Enum;

namespace MedVault.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommonController : ControllerBase
    {
        private readonly ICommonService _commonService;

        public CommonController(ICommonService commonService)
        {
            _commonService = commonService;
        }

        [HttpGet("doctor-specializations")]
        public async Task<ActionResult<CommonResponse<List<DoctorSpecializationResponse>>>> GetDoctorSpecializations()
        {
            try
            {
                var doctorSpecializations = await _commonService.GetDoctorSpecializations();

                if (doctorSpecializations == null || !doctorSpecializations.Any())
                {
                    return NotFound(new CommonResponse<List<DoctorSpecialization>>
                    {
                        Data = null,
                        Message = MessageConstants.NotFound,
                        StatusCode = StatusCodeConstants.NotFound,
                        Result = false
                    });
                }

                return Ok(new CommonResponse<List<DoctorSpecializationResponse>>
                {
                    Data = doctorSpecializations,
                    Message = MessageConstants.Ok,
                    StatusCode = StatusCodeConstants.Ok,
                    Result = true
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodeConstants.InternalServerError, new CommonResponse<List<DoctorSpecialization>>
                {
                    Data = null,
                    Message = ex.Message,
                    StatusCode = StatusCodeConstants.InternalServerError,
                    Result = false
                });
            }
        }
    }
}
