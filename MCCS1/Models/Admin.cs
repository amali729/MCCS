using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Admin
{
    public int AdminId { get; set; }

    public virtual ICollection<ReportEntry> ReportEntries { get; set; } = new List<ReportEntry>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();

    public virtual ICollection<Users1> Users1s { get; set; } = new List<Users1>();
}
