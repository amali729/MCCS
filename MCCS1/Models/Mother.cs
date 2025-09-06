using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class Mother
{
    public int MotherId { get; set; }

    public int NumberOfBirths { get; set; }

    public int PreviousBirths { get; set; }

    public int UsersId { get; set; }

    public string? FormerHealthFacility { get; set; }

    public int HealthProfileId { get; set; }

    public virtual ICollection<AnemiaTest> AnemiaTests { get; set; } = new List<AnemiaTest>();

    public virtual ICollection<AppointmentBooking> AppointmentBookings { get; set; } = new List<AppointmentBooking>();

    public virtual ICollection<AppointmentBookings1> AppointmentBookings1s { get; set; } = new List<AppointmentBookings1>();

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<Birth> Births { get; set; } = new List<Birth>();

    public virtual ICollection<BloodSugarTest> BloodSugarTests { get; set; } = new List<BloodSugarTest>();

    public virtual ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();

    public virtual ICollection<Child> Children { get; set; } = new List<Child>();

    public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

    public virtual ICollection<ForumLike> ForumLikes { get; set; } = new List<ForumLike>();

    public virtual ICollection<ForumPost> ForumPosts { get; set; } = new List<ForumPost>();

    public virtual ICollection<ForumReply> ForumReplies { get; set; } = new List<ForumReply>();

    public virtual HealthProfile HealthProfile { get; set; } = null!;

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<Prenatal1> Prenatal1s { get; set; } = new List<Prenatal1>();

    public virtual ICollection<Prenatal> Prenatals { get; set; } = new List<Prenatal>();

    public virtual User Users { get; set; } = null!;
}
