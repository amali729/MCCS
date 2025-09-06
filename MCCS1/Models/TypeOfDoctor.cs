using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class TypeOfDoctor
{
    public int TypeOfDoctorId { get; set; }

    public string TypeOfDoctor1 { get; set; } = null!;

    public virtual ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}
