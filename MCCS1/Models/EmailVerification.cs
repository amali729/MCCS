using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class EmailVerification
{
    public int EmailVerificationId { get; set; }

    public int UserId { get; set; }

    public string Token { get; set; } = null!;

    public DateTime ExpiryTime { get; set; }

    public bool IsConfirmed { get; set; }

    public virtual User User { get; set; } = null!;
}
