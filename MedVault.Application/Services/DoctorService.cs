using MedVault.Application.Interfaces;
using MedVault.Domain.DataModels.Request;
using MedVault.Infrastructure.Interfaces;
using MedVault.Infrastructure.Repositories;

namespace MedVault.Application.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        public DoctorService(IDoctorRepository doctorRepository)
        {   
            _doctorRepository = doctorRepository;
        }
        public async Task<int> RegisterDoctor(RegisterDoctorRequest request)
        {
            bool doctorExist = await _doctorRepository.DoesDoctorExists(request.EmailAddress);
            if (doctorExist)
            {
                return -1;
            }
            int patientId = await _doctorRepository.RegisterDoctor(request);
            if (patientId == 0)
            {
                return 0;
            }
            await _doctorRepository.AddBasicInfoOfDoctor(request, patientId);
            return patientId;
        }
    }
}
