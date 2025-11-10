
using MedVault.Domain.DataModels.Response;
using MedVault.Domain.Models;

namespace MedVault.Infrastructure.Interfaces
{
    public interface ICommonRepository
    {
        Task<List<DoctorSpecializationResponse>> GetDoctorSpecializationsAsync();
    }
}
