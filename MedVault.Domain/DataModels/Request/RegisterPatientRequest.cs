using System.ComponentModel.DataAnnotations;
using static MedVault.Shared.Enums.Enum;

namespace MedVault.Domain.DataModels.Request
{
    public class RegisterPatientRequest
    {
        [Required]
        public string FirstName { get; set; } = null!;
        public string? MiddleName { get; set; }
        [Required]
        public string LastName { get; set; } = null!;
        [Required]
        [EmailAddress]
        public string EmailAddress { get; set;} = null!;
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
        public BloodGroup BloodGroup { get; set; }
        [Required]
        public string EmergencyContactNumber { get; set; } = null!;
        public bool HasAlcoholAddiction { get; set; } = false;
        public bool HasTobaccoAddiction { get; set; } = false;
        public bool HasOtherAddiction { get; set; } = false;
        public int HeightInCms { get; set; }
        public int WeightInKg { get; set; }


    }
}
