using System;
using System.Collections.Generic;

namespace MedVault.Domain.Models;

public partial class Reminder
{
    public int Id { get; set; }

    public int Userid { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public DateTime ReminderDate { get; set; }

    public int? Recurrenceinterval { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
