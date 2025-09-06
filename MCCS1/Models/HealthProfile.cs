using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class HealthProfile
{
    public int HealthProfileId { get; set; }

    public virtual ICollection<Birth> Births { get; set; } = new List<Birth>();

    public virtual ICollection<MedicalTest> MedicalTests { get; set; } = new List<MedicalTest>();

    public virtual ICollection<Mother> Mothers { get; set; } = new List<Mother>();

    public virtual ICollection<Prenatal1> Prenatal1s { get; set; } = new List<Prenatal1>();

    public virtual ICollection<Prenatal> Prenatals { get; set; } = new List<Prenatal>();

    public virtual ICollection<VaccinationCart1> VaccinationCart1s { get; set; } = new List<VaccinationCart1>();

    public virtual ICollection<VaccinationCart> VaccinationCarts { get; set; } = new List<VaccinationCart>();
}
