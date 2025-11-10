using MedVault.Application.Interfaces;
using MedVault.Application.Services;
using MedVault.Domain.DataModels.Request;
using MedVault.Shared.Constants;
using MedVault.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace MedVault.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _doctorService;
        public DoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpPost("add-doctor")]
        public async Task<ActionResult<CommonResponse<string>>> RegisterPatient(RegisterDoctorRequest registerDoctorRequest)
        {
            try
            {
                int doctorId = await _doctorService.RegisterDoctor(registerDoctorRequest);
                if (doctorId == -1)
                {
                    return new CommonResponse<string>()
                    {
                        Data = null,
                        Message = MessageConstants.DoctorExists,
                        StatusCode = StatusCodeConstants.BadRequest,
                        Result = false
                    };
                }
                else if (doctorId == 0)
                {
                    return new CommonResponse<string>()
                    {
                        Data = null,
                        Message = MessageConstants.DoctorCreationError,
                        StatusCode = StatusCodeConstants.InternalServerError,
                        Result = false
                    };
                }
                else
                {
                    return new CommonResponse<string>()
                    {
                        Data = null,
                        Message = MessageConstants.DoctorAdded,
                        StatusCode = StatusCodeConstants.Ok,
                        Result = true
                    };
                }
            }
            catch
            {
                return new CommonResponse<string>()
                {
                    Data = null,
                    Message = MessageConstants.InternalServerError,
                    StatusCode = StatusCodeConstants.InternalServerError,
                    Result = false
                };
            }
        }
    }
}
