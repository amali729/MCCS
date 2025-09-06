using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Child
{
    public int ChildId { get; set; }

    public string Fname { get; set; } = null!;

    public string Mname { get; set; } = null!;

    public string Lname { get; set; } = null!;

    public string Sex { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public int? Age { get; set; }

    public int? MotherId { get; set; }

    public virtual ICollection<AppointmentBooking> AppointmentBookings { get; set; } = new List<AppointmentBooking>();

    public virtual ICollection<AppointmentBookings1> AppointmentBookings1s { get; set; } = new List<AppointmentBookings1>();

    public virtual Mother? Mother { get; set; }

    public virtual ICollection<VaccinationCart1> VaccinationCart1s { get; set; } = new List<VaccinationCart1>();

    public virtual ICollection<VaccinationCart> VaccinationCarts { get; set; } = new List<VaccinationCart>();
}
