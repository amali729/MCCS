using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Vaccine
{
    public int VaccinesId { get; set; }

    public string VaccinesName { get; set; } = null!;

    public int AgeOfCategoryId { get; set; }

    public virtual AgeOfCategory AgeOfCategory { get; set; } = null!;

    public virtual ICollection<Dose> Doses { get; set; } = new List<Dose>();

    public virtual ICollection<VaccinationCart> VaccinationCarts { get; set; } = new List<VaccinationCart>();
}
