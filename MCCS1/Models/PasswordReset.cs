using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class PasswordReset
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Token { get; set; } = null!;

    public DateTime ExpiryTime { get; set; }

    public virtual User User { get; set; } = null!;
}
