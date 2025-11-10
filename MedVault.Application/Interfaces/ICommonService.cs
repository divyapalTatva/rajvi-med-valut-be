using MedVault.Domain.DataModels.Response;
using MedVault.Domain.Models;

namespace MedVault.Application.Interfaces
{
    public interface ICommonService
    {
        Task<List<DoctorSpecializationResponse>> GetDoctorSpecializations();
    }
}
