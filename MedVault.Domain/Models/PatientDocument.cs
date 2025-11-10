using System;
using System.Collections.Generic;

namespace MedVault.Domain.Models;

public class PatientDocument
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int DocumentTypeId { get; set; }

    public string? DocumentInfo { get; set; }

    public string? DocumentName { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual DocumentType DocumentType { get; set; } = null!;

    public virtual ICollection<QrCode> QrCodes { get; set; } = new List<QrCode>();

    public virtual User User { get; set; } = null!;
}
