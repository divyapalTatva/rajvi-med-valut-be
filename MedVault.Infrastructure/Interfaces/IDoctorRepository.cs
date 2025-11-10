using MedVault.Domain.DataModels.Request;
using MedVault.Domain.Models;

namespace MedVault.Infrastructure.Interfaces
{
    public interface IDoctorRepository
    {
        Task<int> RegisterDoctor(RegisterDoctorRequest request);
        Task<bool> AddBasicInfoOfDoctor(RegisterDoctorRequest request, int id);
        Task<bool> DoesDoctorExists(string email);
    }
}
