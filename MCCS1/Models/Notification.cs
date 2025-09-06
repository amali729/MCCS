using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Notification
{
    public int NotificationsId { get; set; }

    public string Content { get; set; } = null!;

    public string Title { get; set; } = null!;

    public DateTime Date { get; set; }

    public string Type { get; set; } = null!;

    public string State { get; set; } = null!;

    public int? MotherId { get; set; }

    public int? DoctorId { get; set; }

    public virtual Doctor? Doctor { get; set; }

    public virtual Mother? Mother { get; set; }
}
