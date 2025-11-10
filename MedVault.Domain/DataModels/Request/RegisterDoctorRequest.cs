using static MedVault.Shared.Enums.Enum;
using System.ComponentModel.DataAnnotations;

namespace MedVault.Domain.DataModels.Request
{
    public class RegisterDoctorRequest
    {
        [Required]
        public string FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }
        [Required]
        public string LastName { get; set; } = null!;
        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; } = null!;
        [Required]
        public string PhoneNumber { get; set; } = null!;
        public Gender Gender { get; set; } = Gender.Male;
        [Required]
        public string City { get; set; } = null!;
        [Required]
        public DateOnly DateOfBirth { get; set; }
        [Required]
        public string Password { get; set; } = null!;
        [Required]
        public int YearsOfExperience { get; set; }
        [Required]
        public string HospitalName { get; set; } = null!;
        public string? HospitalAddress { get; set; }
        [Required]
        public string HospitalContactNumber { get; set; } = null!;
        [Required]
        public string Qualification { get; set; } = null!;
        [Required]
        public int SpecializationId { get; set; }

    }
}
