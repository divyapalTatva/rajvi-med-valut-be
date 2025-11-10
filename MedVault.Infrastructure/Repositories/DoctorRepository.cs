using MedVault.Domain.DataModels.Request;
using MedVault.Domain.Models;
using MedVault.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MedVault.Infrastructure.Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly MedVaultContext _context;

        public DoctorRepository(MedVaultContext context)
        {
            _context = context;
        }

        public async Task<bool> AddBasicInfoOfDoctor(RegisterDoctorRequest request, int id)
        {
            try
            {
                DoctorProfile doctorProfile = new DoctorProfile
                {
                    UserId = id,
                    YearsOfExperience = request.YearsOfExperience,
                    HospitalName = request.HospitalName,
                    HospitalAddress = request.HospitalAddress,
                    HospitalContactNumber = request.HospitalContactNumber,
                    Qualification = request.Qualification,
                    SpecializationId = request.SpecializationId,
                    IsActive = true
                };
                _context.Add(doctorProfile);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DoesDoctorExists(string email)
        {
            try
            {
                return await _context.Users.AnyAsync(x => x.Email.Equals(email));
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> RegisterDoctor(RegisterDoctorRequest request)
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
                    Role = Convert.ToInt32(Shared.Enums.Enum.UserRole.Doctor),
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
    }
}
