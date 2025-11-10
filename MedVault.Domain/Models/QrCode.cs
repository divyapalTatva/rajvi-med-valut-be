using System;
using System.Collections.Generic;

namespace MedVault.Domain.Models;

public class QrCode
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int DocumentId { get; set; }

    public string QrCodeLink { get; set; } = null!;

    public DateTime? ExpiryDate { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public virtual PatientDocument Document { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
