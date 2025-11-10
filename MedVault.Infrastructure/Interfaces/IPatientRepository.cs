using MedVault.Domain.DataModels.Request;

namespace MedVault.Infrastructure.Interfaces
{
    public interface IPatientRepository
    {
        Task<int> RegisterPatient(RegisterPatientRequest request);
        Task<bool> AddBasicInfoOfPatient(RegisterPatientRequest request, int id);
        Task<bool> DoesPatientExist(string email);
    }
}
