using System;
using System.Collections.Generic;

namespace MedVault.Domain.Models;

public class PatientProfile
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string BloodGroup { get; set; } = null!;

    public string EmergencyContactNumber { get; set; } = null!;

    public bool? HasAlcoholAddiction { get; set; }

    public bool? HasTobaccoAddiction { get; set; }

    public bool? HasOtherAddictions { get; set; }

    public decimal? Weight { get; set; }

    public decimal? Height { get; set; }

    public decimal? Bmi { get; set; }

    public bool? IsDeleted { get; set; }

    public bool? IsActive { get; set; }

    public virtual User User { get; set; } = null!;
}
