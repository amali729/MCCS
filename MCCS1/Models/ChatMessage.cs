using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class ChatMessage
{
    public int Id { get; set; }

    public string SenderId { get; set; } = null!;

    public string ReceiverId { get; set; } = null!;

    public int DoctorId { get; set; }

    public int MotherId { get; set; }

    public string Message { get; set; } = null!;

    public DateTime Timestamp { get; set; }

    public bool IsFromMother { get; set; }

    public virtual Doctor Doctor { get; set; } = null!;

    public virtual Mother Mother { get; set; } = null!;
}
