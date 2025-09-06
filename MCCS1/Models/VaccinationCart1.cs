using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class VaccinationCart1
{
    public int VaccinationCartId { get; set; }

    public string? NameOfFacility { get; set; }

    public int VaccinesId { get; set; }

    public int HealthProfileId { get; set; }

    public int ChildId { get; set; }

    public int? DoctorId { get; set; }

    public string? Notes { get; set; }

    public DateOnly? DateOfVaccination { get; set; }

    public virtual Child Child { get; set; } = null!;

    public virtual Doctor? Doctor { get; set; }

    public virtual HealthProfile HealthProfile { get; set; } = null!;

    public virtual Vaccines1 Vaccines { get; set; } = null!;
}
