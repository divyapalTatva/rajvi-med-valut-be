using MedVault.Application.Interfaces;
using MedVault.Domain.DataModels.Response;
using MedVault.Domain.Models;
using MedVault.Infrastructure.Interfaces;
using MedVault.Infrastructure.Repositories;

namespace MedVault.Application.Services
{
    public class CommonService : ICommonService
    {
        private readonly ICommonRepository _commonRepository;

        public CommonService(ICommonRepository commonRepository)
        {
            _commonRepository = commonRepository;
        }
        public Task<List<DoctorSpecializationResponse>> GetDoctorSpecializations()
        {
            return _commonRepository.GetDoctorSpecializationsAsync();
        }
    }
}
