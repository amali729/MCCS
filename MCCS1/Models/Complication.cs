using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Complication
{
    public int ComplicationsId { get; set; }

    public string Reason { get; set; } = null!;

    public int? PostnatalVisitsId { get; set; }

    public int? PrenatalVisitsId { get; set; }

    public virtual PostnatalVisit? PostnatalVisits { get; set; }

    public virtual PrenatalVisit? PrenatalVisits { get; set; }

    public virtual ICollection<PrenatalVisit> PrenatalVisitsNavigation { get; set; } = new List<PrenatalVisit>();
}
