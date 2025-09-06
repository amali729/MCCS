using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class ShiftPeriod
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public TimeOnly? StartHour { get; set; }

    public TimeOnly? EndHour { get; set; }

    public virtual ICollection<DoctorSchedules1> DoctorSchedules1s { get; set; } = new List<DoctorSchedules1>();
}
