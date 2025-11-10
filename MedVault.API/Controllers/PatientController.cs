using MedVault.Application.Interfaces;
using MedVault.Domain.DataModels.Request;
using MedVault.Shared.Constants;
using MedVault.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace MedVault.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;
        public PatientController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpPost("add-patient")]
        public async Task<ActionResult<CommonResponse<string>>> RegisterPatient(RegisterPatientRequest registerPatientRequest)
        {
            try
            {
                int patientId = await _patientService.RegisterPatient(registerPatientRequest);
                if (patientId == -1)
                {
                    return new CommonResponse<string>()
                    {
                        Data = null,
                        Message = MessageConstants.PatientExists,
                        StatusCode = StatusCodeConstants.BadRequest,
                        Result = false
                    };
                }
                else if(patientId == 0)
                {
                    return new CommonResponse<string>()
                    {
                        Data = null,
                        Message = MessageConstants.CreationError,
                        StatusCode = StatusCodeConstants.InternalServerError,
                        Result = false
                    };
                }
                else
                {
                    return new CommonResponse<string>()
                    {
                        Data = null,
                        Message = MessageConstants.PatientAdded,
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
