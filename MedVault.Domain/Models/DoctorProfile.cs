using System.Collections.Generic;

namespace MedVault.Domain.Models;
public class DoctorProfile
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int YearsOfExperience { get; set; }

    public string HospitalName { get; set; } = null!;

    public string? HospitalAddress { get; set; }

    public string? HospitalContactNumber { get; set; }

    public string? Qualification { get; set; }

    public int SpecializationId { get; set; }

    public int? NumberOfActivePatients { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<PatientHealthInfo> PatientHealthInfos { get; set; } = new List<PatientHealthInfo>();

    public virtual DoctorSpecialization Specialization { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
