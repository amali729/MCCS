using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class AgeOfCategory
{
    public int AgeOfCategoryId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<VaccineAgeCategory> VaccineAgeCategories { get; set; } = new List<VaccineAgeCategory>();

    public virtual ICollection<Vaccine> VaccinesNavigation { get; set; } = new List<Vaccine>();

    public virtual ICollection<Vaccines1> Vaccines { get; set; } = new List<Vaccines1>();
}
