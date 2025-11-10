using System;
using System.Collections.Generic;

namespace MedVault.Domain.Models;

public class PatientHealthInfo
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public string? HealthCondition { get; set; }

    public int? ConditionSinceYears { get; set; }

    public bool? IsUnderMedication { get; set; }

    public int? TreatingDoctorId { get; set; }

    public bool? IsDoctorRegistered { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public virtual User Patient { get; set; } = null!;

    public virtual DoctorProfile? TreatingDoctor { get; set; }
}
