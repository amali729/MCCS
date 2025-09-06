using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Prenatal
{
    public int PrenatalId { get; set; }

    public string TypeOfPregnancy { get; set; } = null!;

    public int MotherId { get; set; }

    public int HealthProfileId { get; set; }

    public int? DoctorId { get; set; }

    public string? ExpectedDueDate { get; set; }

    public string? Nots { get; set; }

    public virtual Doctor? Doctor { get; set; }

    public virtual HealthProfile HealthProfile { get; set; } = null!;

    public virtual ICollection<Intervention> Interventions { get; set; } = new List<Intervention>();

    public virtual Mother Mother { get; set; } = null!;

    public virtual ICollection<PrenatalVisit> PrenatalVisits { get; set; } = new List<PrenatalVisit>();
}
