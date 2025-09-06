using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class MedicalTest
{
    public int MedicalTestId { get; set; }

    public string ExaminationType { get; set; } = null!;

    public DateTime Date { get; set; }

    public double Result { get; set; }

    public string? MeasruingUnit { get; set; }

    public int LabSpecialistId { get; set; }

    public int HealthProfileId { get; set; }

    public virtual HealthProfile HealthProfile { get; set; } = null!;

    public virtual LabSpecialist LabSpecialist { get; set; } = null!;
}
