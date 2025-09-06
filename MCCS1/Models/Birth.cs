using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Birth
{
    public int BirthId { get; set; }

    public string TypeOfBirth { get; set; } = null!;

    public bool FolicAcid { get; set; }

    public string? Result { get; set; }

    public string PlaceOfBirth { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public int? NewbornsId { get; set; }

    public int MotherId { get; set; }

    public int HealthProfileId { get; set; }

    public int? DoctorId { get; set; }

    public virtual Doctor? Doctor { get; set; }

    public virtual HealthProfile HealthProfile { get; set; } = null!;

    public virtual Mother Mother { get; set; } = null!;

    public virtual ICollection<Newborn> Newborns { get; set; } = new List<Newborn>();

    public virtual ICollection<PostnatalVisit> PostnatalVisits { get; set; } = new List<PostnatalVisit>();
}
