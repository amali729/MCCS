using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Vaccines1
{
    public int VaccinesId { get; set; }

    public string VaccinesName { get; set; } = null!;

    public virtual ICollection<Dose1> Dose1s { get; set; } = new List<Dose1>();

    public virtual ICollection<VaccinationCart1> VaccinationCart1s { get; set; } = new List<VaccinationCart1>();

    public virtual ICollection<VaccineAgeCategory> VaccineAgeCategories { get; set; } = new List<VaccineAgeCategory>();

    public virtual ICollection<AgeOfCategory> AgeOfCategories { get; set; } = new List<AgeOfCategory>();
}
