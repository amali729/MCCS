using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Dose
{
    public int DoseId { get; set; }

    public DateTime DateOfBack { get; set; }

    public DateTime DateOfDose { get; set; }

    public int VaccinesId { get; set; }

    public string NameOfDose { get; set; } = null!;

    public virtual Vaccine Vaccines { get; set; } = null!;
}
