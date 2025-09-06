using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class LabSpecialist
{
    public int LabSpecialistId { get; set; }

    public int UsersId { get; set; }

    public virtual ICollection<MedicalTest> MedicalTests { get; set; } = new List<MedicalTest>();

    public virtual User Users { get; set; } = null!;
}
