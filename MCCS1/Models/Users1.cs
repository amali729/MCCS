using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Users1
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

    public string Street { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Country { get; set; } = null!;

    public int? AdminId { get; set; }

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string State { get; set; } = null!;

    public string UserRule { get; set; } = null!;

    public virtual Admin? Admin { get; set; }
}
