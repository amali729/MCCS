using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Intervention
{
    public int InterventionsId { get; set; }

    public string Reason { get; set; } = null!;

    public int NewbornId { get; set; }

    public int PostnatalVisitsId { get; set; }

    public int PrenatalId { get; set; }

    public virtual Newborn Newborn { get; set; } = null!;

    public virtual PostnatalVisit PostnatalVisits { get; set; } = null!;

    public virtual Prenatal Prenatal { get; set; } = null!;
}
