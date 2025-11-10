
using static MedVault.Shared.Enums.Enum;

namespace MedVault.Domain.Models;

public partial class User
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string ContactNumber { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int Role { get; set; }

    public bool? IsActive { get; set; }

    public string Gender { get; set; } = null!;

    public DateOnly Dob { get; set; }

    public string? City { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<DoctorProfile> DoctorProfiles { get; set; } = new List<DoctorProfile>();

    public virtual ICollection<PatientDocument> PatientDocuments { get; set; } = new List<PatientDocument>();

    public virtual ICollection<PatientHealthInfo> Patienthealthinfos { get; set; } = new List<PatientHealthInfo>();

    public virtual ICollection<PatientProfile> PatientProfiles { get; set; } = new List<PatientProfile>();

    public virtual ICollection<QrCode> Qrcodes { get; set; } = new List<QrCode>();

    public virtual ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();

}
