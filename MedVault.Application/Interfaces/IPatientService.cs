using MedVault.Domain.DataModels.Request;

namespace MedVault.Application.Interfaces
{
    public interface IPatientService
    {
        Task<int> RegisterPatient(RegisterPatientRequest request);
    }
}
