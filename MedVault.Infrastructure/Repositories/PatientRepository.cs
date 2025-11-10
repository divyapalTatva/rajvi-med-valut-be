using MedVault.Domain.DataModels.Request;
using MedVault.Domain.Models;
using MedVault.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MedVault.Infrastructure.Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly MedVaultContext _context;
        public PatientRepository(MedVaultContext context)
        {
            _context = context;
        }
        public async Task<bool> AddBasicInfoOfPatient(RegisterPatientRequest request, int id)
        {
            try
            {
                PatientProfile patientProfile = new PatientProfile
                {
                    UserId = id,
                    BloodGroup = request.BloodGroup.ToString(),
                    EmergencyContactNumber = request.EmergencyContactNumber,
                    HasAlcoholAddiction = request.HasAlcoholAddiction,
                    HasTobaccoAddiction = request.HasTobaccoAddiction,
                    HasOtherAddictions = request.HasOtherAddiction,
                    Height = request.HeightInCms,
                    Weight = request.WeightInKg,
                    Bmi = GetBMI(request.HeightInCms, request.WeightInKg),
                    IsActive = true
                };
                _context.Add(patientProfile);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> RegisterPatient(RegisterPatientRequest request)
        {
            try
            {
                User user = new User
                {
                    FirstName = request.FirstName,
                    MiddleName = request.MiddleName ?? null,
                    LastName = request.LastName,
                    Email = request.EmailAddress,
                    ContactNumber = request.PhoneNumber,
                    Gender = request.Gender.ToString(),
                    City = request.City,
                    Dob = request.DateOfBirth,
                    PasswordHash = request.Password,
                    Role = Convert.ToInt32(Shared.Enums.Enum.UserRole.Patient),
                    IsActive = true,
                };
                _context.Add(user);
                await _context.SaveChangesAsync();
                return user.Id;
            }
            catch
            {
                return 0;
            }
        }

        async Task<bool> IPatientRepository.DoesPatientExist(string email)
        {
            try
            {
                return await _context.Users.AnyAsync(x => x.Email.Equals(email));
            }
            catch(Exception ex)
            {
                return false;
            }
            
        }

        public decimal GetBMI(decimal height, decimal weight)
        {
            decimal heightInMetres = height / 100;
            return weight/(heightInMetres * heightInMetres );
        }

    }
}
