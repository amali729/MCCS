using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class AppointmentBookings1
{
    public int AppointmentBookingId { get; set; }

    public int DoctorId { get; set; }

    public int? MotherId { get; set; }

    public int? ChildId { get; set; }

    public DateTime AppointmentDate { get; set; }

    public bool IsBooked { get; set; }

    public int ScheduleId { get; set; }

    public virtual Child? Child { get; set; }

    public virtual Doctor Doctor { get; set; } = null!;

    public virtual Mother? Mother { get; set; }

    public virtual DoctorSchedules1 Schedule { get; set; } = null!;
}
