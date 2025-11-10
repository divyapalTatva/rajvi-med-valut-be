namespace MedVault.Domain.Models;

public class DoctorSpecialization
{
    public int Id { get; set; }

    public string Specialization { get; set; } = null!;

    public virtual ICollection<DoctorProfile> DoctorProfiles { get; set; } = new List<DoctorProfile>();
    public virtual ICollection<OutsideDoctorProfile> OutsideDoctorProfiles { get; set; } = new List<OutsideDoctorProfile>();
}
