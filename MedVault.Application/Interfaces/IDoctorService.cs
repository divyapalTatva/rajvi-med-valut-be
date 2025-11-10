using MedVault.Domain.DataModels.Request;

namespace MedVault.Application.Interfaces
{
    public interface IDoctorService
    {
        Task<int> RegisterDoctor(RegisterDoctorRequest request);
    }
}
