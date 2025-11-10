using MedVault.Application.Interfaces;
using MedVault.Domain.DataModels.Request;
using MedVault.Infrastructure.Interfaces;

namespace MedVault.Application.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;

        public PatientService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }
        public async Task<int> RegisterPatient(RegisterPatientRequest request)
        {
            bool patientExist = await _patientRepository.DoesPatientExist(request.EmailAddress);
            if(patientExist)
            {
                return -1;
            }
            int patientId = await _patientRepository.RegisterPatient(request);
            if(patientId == 0)
            {
                return 0;
            }
            await _patientRepository.AddBasicInfoOfPatient(request,patientId);
            return patientId;
        }
    }
}
