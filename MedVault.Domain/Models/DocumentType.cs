using System;
using System.Collections.Generic;

namespace MedVault.Domain.Models;

public class DocumentType
{
    public int Id { get; set; }

    public string DocumentName { get; set; } = null!;

    public virtual ICollection<PatientDocument> PatientDocuments { get; set; } = new List<PatientDocument>();
}
