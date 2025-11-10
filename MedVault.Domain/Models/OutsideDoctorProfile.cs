using System;
using System.Collections.Generic;

namespace MedVault.Domain.Models;

public class OutsideDoctorProfile
{
    public int Id { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string HospitalName { get; set; } = null!;

    public string? ContactNumber { get; set; }

    public int SpecializationId { get; set; }

    public int? NumberOfActivePatients { get; set; }

    public virtual DoctorSpecialization Specialization { get; set; } = null!;
}
