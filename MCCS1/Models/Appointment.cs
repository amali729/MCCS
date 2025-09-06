using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Appointment
{
    public int AppointmentId { get; set; }

    public DateTime Date { get; set; }

    public int MotherId { get; set; }

    public int DoctorId { get; set; }

    public virtual Doctor Doctor { get; set; } = null!;

    public virtual Mother Mother { get; set; } = null!;
}
