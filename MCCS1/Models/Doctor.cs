using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Doctor
{
    public int DoctorId { get; set; }

    public int TypeOfDoctorId { get; set; }

    public int UsersId { get; set; }

    public virtual ICollection<Advice1> Advice1s { get; set; } = new List<Advice1>();

    public virtual ICollection<Advice> Advices { get; set; } = new List<Advice>();

    public virtual ICollection<AppointmentBooking> AppointmentBookings { get; set; } = new List<AppointmentBooking>();

    public virtual ICollection<AppointmentBookings1> AppointmentBookings1s { get; set; } = new List<AppointmentBookings1>();

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<Birth> Births { get; set; } = new List<Birth>();

    public virtual ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();

    public virtual ICollection<DoctorSchedule> DoctorSchedules { get; set; } = new List<DoctorSchedule>();

    public virtual ICollection<DoctorSchedules1> DoctorSchedules1s { get; set; } = new List<DoctorSchedules1>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<Prenatal1> Prenatal1s { get; set; } = new List<Prenatal1>();

    public virtual ICollection<Prenatal> Prenatals { get; set; } = new List<Prenatal>();

    public virtual TypeOfDoctor TypeOfDoctor { get; set; } = null!;

    public virtual User Users { get; set; } = null!;

    public virtual ICollection<VaccinationCart1> VaccinationCart1s { get; set; } = new List<VaccinationCart1>();

    public virtual ICollection<VaccinationCart> VaccinationCarts { get; set; } = new List<VaccinationCart>();
}
