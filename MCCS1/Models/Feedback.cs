using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Feedback
{
    public int FeedbackId { get; set; }

    public int MotherId { get; set; }

    public string Content { get; set; } = null!;

    public DateTime DateSent { get; set; }

    public virtual Mother Mother { get; set; } = null!;
}
