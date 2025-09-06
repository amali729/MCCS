using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class VaccineAgeCategory
{
    public int VaccineAgeCategoryId { get; set; }

    public int VaccinesId { get; set; }

    public int AgeOfCategoryId { get; set; }

    public virtual AgeOfCategory AgeOfCategory { get; set; } = null!;

    public virtual Vaccines1 Vaccines { get; set; } = null!;
}
