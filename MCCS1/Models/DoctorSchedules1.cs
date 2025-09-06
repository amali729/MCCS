using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class DoctorSchedules1
{
    public int ScheduleId { get; set; }

    public int DoctorId { get; set; }

    public DateTime StartTime { get; set; }

    public bool IsAvailable { get; set; }

    public int? ShiftPeriodId { get; set; }

    public virtual ICollection<AppointmentBookings1> AppointmentBookings1s { get; set; } = new List<AppointmentBookings1>();

    public virtual Doctor Doctor { get; set; } = null!;

    public virtual ShiftPeriod? ShiftPeriod { get; set; }
}
