using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class User
{
    public int UsersId { get; set; }

    public string Fname { get; set; } = null!;

    public string Mname { get; set; } = null!;

    public string Lname { get; set; } = null!;

    public string Sex { get; set; } = null!;

    public int Age { get; set; }

    public string? Images { get; set; }

    public DateOnly DateOfBirth { get; set; }

    public int Phone { get; set; }

    public string Email { get; set; } = null!;

    public string Street { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Country { get; set; } = null!;

    public int AdminId { get; set; }

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string State { get; set; } = null!;

    public string UserRule { get; set; } = null!;

    public DateOnly Created { get; set; }

    public virtual Admin Admin { get; set; } = null!;

    public virtual ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();

    public virtual ICollection<EmailVerification> EmailVerifications { get; set; } = new List<EmailVerification>();

    public virtual ICollection<LabSpecialist> LabSpecialists { get; set; } = new List<LabSpecialist>();

    public virtual ICollection<Message> MessageReceivers { get; set; } = new List<Message>();

    public virtual ICollection<Message> MessageSenders { get; set; } = new List<Message>();

    public virtual ICollection<Mother> Mothers { get; set; } = new List<Mother>();

    public virtual ICollection<PasswordReset> PasswordResets { get; set; } = new List<PasswordReset>();
}
