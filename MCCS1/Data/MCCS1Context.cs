using System;
using System.Collections.Generic;
using MCCS1.Models;
using Microsoft.EntityFrameworkCore;




namespace MCCS1.Data;

public partial class MCCS1Context : DbContext
{
    public MCCS1Context()
    {
    }

    public MCCS1Context(DbContextOptions<MCCS1Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<Advice> Advices { get; set; }

    public virtual DbSet<Advice1> Advices1 { get; set; }

    public virtual DbSet<AgeOfCategory> AgeOfCategories { get; set; }

    public virtual DbSet<AnemiaTest> AnemiaTests { get; set; }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<AppointmentBooking> AppointmentBookings { get; set; }

    public virtual DbSet<AppointmentBookings1> AppointmentBookings1s { get; set; }

    public virtual DbSet<Birth> Births { get; set; }

    public virtual DbSet<BloodSugarTest> BloodSugarTests { get; set; }

    public virtual DbSet<ChatMessage> ChatMessages { get; set; }

    public virtual DbSet<Child> Children { get; set; }

    public virtual DbSet<Complication> Complications { get; set; }

    public virtual DbSet<Doctor> Doctors { get; set; }

    public virtual DbSet<DoctorSchedule> DoctorSchedules { get; set; }

    public virtual DbSet<DoctorSchedules1> DoctorSchedules1s { get; set; }

    public virtual DbSet<Dose> Doses { get; set; }

    public virtual DbSet<Dose1> Dose1s { get; set; }

    public virtual DbSet<EmailVerification> EmailVerifications { get; set; }

    public virtual DbSet<Feedback> Feedbacks { get; set; }

    public virtual DbSet<ForumLike> ForumLikes { get; set; }

    public virtual DbSet<ForumPost> ForumPosts { get; set; }

    public virtual DbSet<ForumReply> ForumReplies { get; set; }

    public virtual DbSet<HealthProfile> HealthProfiles { get; set; }

    public virtual DbSet<Intervention> Interventions { get; set; }

    public virtual DbSet<LabSpecialist> LabSpecialists { get; set; }

    public virtual DbSet<MedicalTest> MedicalTests { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<Mother> Mothers { get; set; }

    public virtual DbSet<Newborn> Newborns { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<PasswordReset> PasswordResets { get; set; }

    public virtual DbSet<PostnatalVisit> PostnatalVisits { get; set; }

    public virtual DbSet<Prenatal> Prenatals { get; set; }

    public virtual DbSet<Prenatal1> Prenatal1s { get; set; }

    public virtual DbSet<PrenatalVisit> PrenatalVisits { get; set; }

    public virtual DbSet<ReportEntry> ReportEntries { get; set; }

    public virtual DbSet<ShiftPeriod> ShiftPeriods { get; set; }

    public virtual DbSet<TypeOfDoctor> TypeOfDoctors { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Users1> Users1s { get; set; }

    public virtual DbSet<VaccinationCart> VaccinationCarts { get; set; }

    public virtual DbSet<VaccinationCart1> VaccinationCart1s { get; set; }

    public virtual DbSet<Vaccine> Vaccines { get; set; }

    public virtual DbSet<VaccineAgeCategory> VaccineAgeCategories { get; set; }

    public virtual DbSet<Vaccines1> Vaccines1s { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-GUBIKCM\\MSSQLSERVER1;Database=mccs1;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.AdminId).HasName("PK__Admins__4A300117BCFCF67E");

            entity.Property(e => e.AdminId).HasColumnName("Admin_ID");
        });

        modelBuilder.Entity<Advice>(entity =>
        {
            entity.HasKey(e => e.AdvicesId).HasName("PK__Advice__48F18C867D74C79F");

            entity.ToTable("Advice");

            entity.Property(e => e.DoctorId).HasColumnName("Doctor_Id");
            entity.Property(e => e.Images).HasMaxLength(255);
            entity.Property(e => e.Rating).HasDefaultValue(0);
            entity.Property(e => e.Title).HasMaxLength(100);

            entity.HasOne(d => d.Doctor).WithMany(p => p.Advices)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Advice__Doctor_I__7C1A6C5A");
        });

        modelBuilder.Entity<Advice1>(entity =>
        {
            entity.HasKey(e => e.AdvicesId).HasName("PK__Advices__FAF2E27A8E919493");

            entity.ToTable("Advices");

            entity.Property(e => e.AdvicesId).HasColumnName("Advices_id");
            entity.Property(e => e.Content).HasMaxLength(255);
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.DoctorId).HasColumnName("Doctor_Id");
            entity.Property(e => e.Images).HasMaxLength(255);
            entity.Property(e => e.Title).HasMaxLength(255);

            entity.HasOne(d => d.Doctor).WithMany(p => p.Advice1s)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Advices__Doctor___0F624AF8");
        });

        modelBuilder.Entity<AgeOfCategory>(entity =>
        {
            entity.HasKey(e => e.AgeOfCategoryId).HasName("PK__Age_of_C__29F3613E8FD0BE05");

            entity.ToTable("Age_of_Category");

            entity.Property(e => e.AgeOfCategoryId).HasColumnName("Age_of_Category_Id");
            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasMany(d => d.Vaccines).WithMany(p => p.AgeOfCategories)
                .UsingEntity<Dictionary<string, object>>(
                    "AgeOfCategoryVaccine",
                    r => r.HasOne<Vaccines1>().WithMany()
                        .HasForeignKey("VaccinesId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Age_of_Ca__Vacci__019E3B86"),
                    l => l.HasOne<AgeOfCategory>().WithMany()
                        .HasForeignKey("AgeOfCategoryId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Age_of_Ca__Age_o__00AA174D"),
                    j =>
                    {
                        j.HasKey("AgeOfCategoryId", "VaccinesId").HasName("PK__Age_of_C__E5F454690E6916C2");
                        j.ToTable("Age_of_Category_Vaccine");
                        j.IndexerProperty<int>("AgeOfCategoryId").HasColumnName("Age_of_Category_Id");
                        j.IndexerProperty<int>("VaccinesId").HasColumnName("Vaccines_Id");
                    });
        });

        modelBuilder.Entity<AnemiaTest>(entity =>
        {
            entity.HasKey(e => e.AnemiaTestId).HasName("PK__AnemiaTe__4AFD72F067B36F18");

            entity.Property(e => e.HemoglobinLevel).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.ResultStatus).HasMaxLength(50);
            entity.Property(e => e.TestDate).HasColumnType("datetime");

            entity.HasOne(d => d.Mother).WithMany(p => p.AnemiaTests)
                .HasForeignKey(d => d.MotherId)
                .HasConstraintName("FK_AnemiaTests_Mothers");
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.AppointmentId).HasName("PK__Appointm__FD01B523AFB8CB19");

            entity.ToTable("Appointment");

            entity.Property(e => e.AppointmentId).HasColumnName("Appointment_Id");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.DoctorId).HasColumnName("Doctor_Id");
            entity.Property(e => e.MotherId).HasColumnName("Mother_Id");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appointme__Docto__0B91BA14");

            entity.HasOne(d => d.Mother).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.MotherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appointme__Mothe__0C85DE4D");
        });

        modelBuilder.Entity<AppointmentBooking>(entity =>
        {
            entity.HasKey(e => e.AppointmentId).HasName("PK__Appointm__8ECDFCC2C9507385");

            entity.ToTable("AppointmentBooking");

            entity.Property(e => e.AppointmentDate).HasColumnType("datetime");

            entity.HasOne(d => d.Child).WithMany(p => p.AppointmentBookings)
                .HasForeignKey(d => d.ChildId)
                .HasConstraintName("FK__Appointme__Child__3A4CA8FD");

            entity.HasOne(d => d.Doctor).WithMany(p => p.AppointmentBookings)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appointme__Docto__3864608B");

            entity.HasOne(d => d.Mother).WithMany(p => p.AppointmentBookings)
                .HasForeignKey(d => d.MotherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appointme__Mothe__395884C4");
        });

        modelBuilder.Entity<AppointmentBookings1>(entity =>
        {
            entity.HasKey(e => e.AppointmentBookingId).HasName("PK__Appointm__0D7ED51F3C220190");

            entity.ToTable("AppointmentBookings1");

            entity.Property(e => e.AppointmentDate).HasColumnType("datetime");

            entity.HasOne(d => d.Child).WithMany(p => p.AppointmentBookings1s)
                .HasForeignKey(d => d.ChildId)
                .HasConstraintName("FK__Appointme__Child__57DD0BE4");

            entity.HasOne(d => d.Doctor).WithMany(p => p.AppointmentBookings1s)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appointme__Docto__55009F39");

            entity.HasOne(d => d.Mother).WithMany(p => p.AppointmentBookings1s)
                .HasForeignKey(d => d.MotherId)
                .HasConstraintName("FK__Appointme__Mothe__56E8E7AB");

            entity.HasOne(d => d.Schedule).WithMany(p => p.AppointmentBookings1s)
                .HasForeignKey(d => d.ScheduleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Appointme__Sched__55F4C372");
        });

        modelBuilder.Entity<Birth>(entity =>
        {
            entity.HasKey(e => e.BirthId).HasName("PK__Birth__C367615F68E6298B");

            entity.ToTable("Birth");

            entity.Property(e => e.BirthId).HasColumnName("Birth_Id");
            entity.Property(e => e.DateOfBirth).HasColumnName("Date_of_birth");
            entity.Property(e => e.DoctorId).HasColumnName("doctor_Id");
            entity.Property(e => e.FolicAcid).HasColumnName("Folic_acid");
            entity.Property(e => e.HealthProfileId).HasColumnName("HealthProfile_ID");
            entity.Property(e => e.MotherId).HasColumnName("Mother_Id");
            entity.Property(e => e.NewbornsId).HasColumnName("Newborns_Id");
            entity.Property(e => e.PlaceOfBirth)
                .HasMaxLength(255)
                .HasColumnName("Place_of_birth");
            entity.Property(e => e.Result).HasMaxLength(50);
            entity.Property(e => e.TypeOfBirth)
                .HasMaxLength(255)
                .HasColumnName("Type_of_birth");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Births)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK__Birth__doctor_Id__5AEE82B9");

            entity.HasOne(d => d.HealthProfile).WithMany(p => p.Births)
                .HasForeignKey(d => d.HealthProfileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Birth__HealthPro__59FA5E80");

            entity.HasOne(d => d.Mother).WithMany(p => p.Births)
                .HasForeignKey(d => d.MotherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Birth__Mother_Id__5BE2A6F2");
        });

        modelBuilder.Entity<BloodSugarTest>(entity =>
        {
            entity.HasKey(e => e.BloodSugarTestId).HasName("PK__BloodSug__D603420F19885258");

            entity.Property(e => e.BloodSugarLevel).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.ResultStatus).HasMaxLength(50);
            entity.Property(e => e.TestDate).HasColumnType("datetime");

            entity.HasOne(d => d.Mother).WithMany(p => p.BloodSugarTests)
                .HasForeignKey(d => d.MotherId)
                .HasConstraintName("FK_BloodSugarTests_Mothers");
        });

        modelBuilder.Entity<ChatMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChatMess__3214EC0732BDDA7A");

            entity.Property(e => e.ReceiverId).HasMaxLength(450);
            entity.Property(e => e.SenderId).HasMaxLength(450);
            entity.Property(e => e.Timestamp).HasColumnType("datetime");

            entity.HasOne(d => d.Doctor).WithMany(p => p.ChatMessages)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK_ChatMessages_DoctorId");

            entity.HasOne(d => d.Mother).WithMany(p => p.ChatMessages)
                .HasForeignKey(d => d.MotherId)
                .HasConstraintName("FK_ChatMessages_MotherId");
        });

        modelBuilder.Entity<Child>(entity =>
        {
            entity.HasKey(e => e.ChildId).HasName("PK__Child__F42971EDA37D373B");

            entity.ToTable("Child");

            entity.Property(e => e.ChildId).HasColumnName("Child_ID");
            entity.Property(e => e.Age).HasComputedColumnSql("(datediff(year,[DateOfBirth],getdate())-case when datepart(month,[DateOfBirth])>datepart(month,getdate()) OR datepart(month,[DateOfBirth])=datepart(month,getdate()) AND datepart(day,[DateOfBirth])>datepart(day,getdate()) then (1) else (0) end)", false);
            entity.Property(e => e.Fname)
                .HasMaxLength(25)
                .HasColumnName("FName");
            entity.Property(e => e.Lname)
                .HasMaxLength(25)
                .HasColumnName("LName");
            entity.Property(e => e.Mname)
                .HasMaxLength(25)
                .HasColumnName("MName");
            entity.Property(e => e.MotherId).HasColumnName("Mother_Id");
            entity.Property(e => e.Sex).HasMaxLength(25);

            entity.HasOne(d => d.Mother).WithMany(p => p.Children)
                .HasForeignKey(d => d.MotherId)
                .HasConstraintName("FK__Child__Mother_Id__4CA06362");
        });

        modelBuilder.Entity<Complication>(entity =>
        {
            entity.HasKey(e => e.ComplicationsId).HasName("PK__Complica__8125280235D7EFD9");

            entity.Property(e => e.ComplicationsId).HasColumnName("Complications_Id");
            entity.Property(e => e.PostnatalVisitsId).HasColumnName("PostnatalVisits_Id");
            entity.Property(e => e.PrenatalVisitsId).HasColumnName("PrenatalVisits_Id");
            entity.Property(e => e.Reason).HasMaxLength(50);

            entity.HasOne(d => d.PostnatalVisits).WithMany(p => p.Complications)
                .HasForeignKey(d => d.PostnatalVisitsId)
                .HasConstraintName("FK__Complicat__Postn__70DDC3D8");

            entity.HasOne(d => d.PrenatalVisits).WithMany(p => p.Complications)
                .HasForeignKey(d => d.PrenatalVisitsId)
                .HasConstraintName("FK__Complicat__Prena__71D1E811");
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(e => e.DoctorId).HasName("PK__Doctor__F39A311CE635A869");

            entity.ToTable("Doctor");

            entity.Property(e => e.DoctorId).HasColumnName("doctor_Id");
            entity.Property(e => e.TypeOfDoctorId).HasColumnName("TypeOfDoctor_ID");
            entity.Property(e => e.UsersId).HasColumnName("Users_ID");

            entity.HasOne(d => d.TypeOfDoctor).WithMany(p => p.Doctors)
                .HasForeignKey(d => d.TypeOfDoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Doctor__TypeOfDo__403A8C7D");

            entity.HasOne(d => d.Users).WithMany(p => p.Doctors)
                .HasForeignKey(d => d.UsersId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Doctor__Users_ID__412EB0B6");
        });

        modelBuilder.Entity<DoctorSchedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PK__DoctorSc__8C4D3C5B82985C08");

            entity.ToTable("DoctorSchedule");

            entity.Property(e => e.ScheduleId).HasColumnName("Schedule_Id");
            entity.Property(e => e.DayOfWeek).HasMaxLength(10);
            entity.Property(e => e.DoctorId).HasColumnName("Doctor_Id");
            entity.Property(e => e.EndTime).HasColumnType("datetime");
            entity.Property(e => e.IsAvailable).HasDefaultValue(true);
            entity.Property(e => e.StartTime).HasColumnType("datetime");

            entity.HasOne(d => d.Doctor).WithMany(p => p.DoctorSchedules)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DoctorSch__Docto__3493CFA7");
        });

        modelBuilder.Entity<DoctorSchedules1>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PK__DoctorSc__9C8A5B4946AABBA2");

            entity.ToTable("DoctorSchedules1");

            entity.Property(e => e.StartTime).HasColumnType("datetime");

            entity.HasOne(d => d.Doctor).WithMany(p => p.DoctorSchedules1s)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DoctorSch__Docto__5224328E");

            entity.HasOne(d => d.ShiftPeriod).WithMany(p => p.DoctorSchedules1s)
                .HasForeignKey(d => d.ShiftPeriodId)
                .HasConstraintName("FK_DoctorSchedules1_ShiftPeriods");
        });

        modelBuilder.Entity<Dose>(entity =>
        {
            entity.HasKey(e => e.DoseId).HasName("PK__Dose__D82AFF41DDA5D76B");

            entity.ToTable("Dose");

            entity.Property(e => e.DoseId).HasColumnName("Dose_Id");
            entity.Property(e => e.DateOfBack)
                .HasColumnType("datetime")
                .HasColumnName("Date_of_back");
            entity.Property(e => e.DateOfDose)
                .HasColumnType("datetime")
                .HasColumnName("Date_of_dose");
            entity.Property(e => e.NameOfDose)
                .HasMaxLength(50)
                .HasColumnName("Name_of_Dose");
            entity.Property(e => e.VaccinesId).HasColumnName("Vaccines_Id");

            entity.HasOne(d => d.Vaccines).WithMany(p => p.Doses)
                .HasForeignKey(d => d.VaccinesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Dose__Vaccines_I__02FC7413");
        });

        modelBuilder.Entity<Dose1>(entity =>
        {
            entity.HasKey(e => e.DoseId).HasName("PK__Dose1__D82AFF41F5AE56EF");

            entity.ToTable("Dose1");

            entity.Property(e => e.DoseId).HasColumnName("Dose_Id");
            entity.Property(e => e.DateOfBack)
                .HasColumnType("datetime")
                .HasColumnName("Date_of_back");
            entity.Property(e => e.DateOfDose)
                .HasColumnType("datetime")
                .HasColumnName("Date_of_dose");
            entity.Property(e => e.NameOfDose)
                .HasMaxLength(255)
                .HasDefaultValue("");
            entity.Property(e => e.VaccinesId).HasColumnName("Vaccines_Id");

            entity.HasOne(d => d.Vaccines).WithMany(p => p.Dose1s)
                .HasForeignKey(d => d.VaccinesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Dose1__Vaccines___70A8B9AE");
        });

        modelBuilder.Entity<EmailVerification>(entity =>
        {
            entity.HasKey(e => e.EmailVerificationId).HasName("PK__EmailVer__C899D253AEB11E75");

            entity.ToTable("EmailVerification");

            entity.Property(e => e.ExpiryTime).HasColumnType("datetime");
            entity.Property(e => e.Token).HasMaxLength(255);

            entity.HasOne(d => d.User).WithMany(p => p.EmailVerifications)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_EmailVerification_User");
        });

        modelBuilder.Entity<Feedback>(entity =>
        {
            entity.HasKey(e => e.FeedbackId).HasName("PK__Feedback__6A4BEDD67505076A");

            entity.ToTable("Feedback");

            entity.Property(e => e.DateSent)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Mother).WithMany(p => p.Feedbacks)
                .HasForeignKey(d => d.MotherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Feedback_Mother");
        });

        modelBuilder.Entity<ForumLike>(entity =>
        {
            entity.HasKey(e => e.ForumLikeId).HasName("PK__ForumLik__0625C6B65C0434F1");

            entity.HasIndex(e => new { e.ForumPostId, e.MotherId }, "UQ_ForumLikes_Unique").IsUnique();

            entity.Property(e => e.MotherId).HasColumnName("Mother_Id");

            entity.HasOne(d => d.ForumPost).WithMany(p => p.ForumLikes)
                .HasForeignKey(d => d.ForumPostId)
                .HasConstraintName("FK_ForumLikes_ForumPosts");

            entity.HasOne(d => d.Mother).WithMany(p => p.ForumLikes)
                .HasForeignKey(d => d.MotherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ForumLikes_Mother");
        });

        modelBuilder.Entity<ForumPost>(entity =>
        {
            entity.HasKey(e => e.ForumPostId).HasName("PK__ForumPos__415AEB6C2357985C");

            entity.Property(e => e.AttachmentPath).HasMaxLength(500);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MotherId).HasColumnName("Mother_Id");

            entity.HasOne(d => d.Mother).WithMany(p => p.ForumPosts)
                .HasForeignKey(d => d.MotherId)
                .HasConstraintName("FK_ForumPosts_Mother");
        });

        modelBuilder.Entity<ForumReply>(entity =>
        {
            entity.HasKey(e => e.ForumReplyId).HasName("PK__ForumRep__7CCFE6B1B4FAEC8C");

            entity.Property(e => e.MotherId).HasColumnName("Mother_Id");
            entity.Property(e => e.RepliedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.ForumPost).WithMany(p => p.ForumReplies)
                .HasForeignKey(d => d.ForumPostId)
                .HasConstraintName("FK_ForumReplies_ForumPosts");

            entity.HasOne(d => d.Mother).WithMany(p => p.ForumReplies)
                .HasForeignKey(d => d.MotherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ForumReplies_Mother");
        });

        modelBuilder.Entity<HealthProfile>(entity =>
        {
            entity.HasKey(e => e.HealthProfileId).HasName("PK__HealthPr__B2E0E430431DE2A8");

            entity.ToTable("HealthProfile");

            entity.Property(e => e.HealthProfileId).HasColumnName("HealthProfile_ID");
        });

        modelBuilder.Entity<Intervention>(entity =>
        {
            entity.HasKey(e => e.InterventionsId).HasName("PK__Interven__DDA7DE318C2B5BCF");

            entity.Property(e => e.InterventionsId).HasColumnName("Interventions_Id");
            entity.Property(e => e.NewbornId).HasColumnName("Newborn_Id");
            entity.Property(e => e.PostnatalVisitsId).HasColumnName("PostnatalVisits_Id");
            entity.Property(e => e.PrenatalId).HasColumnName("Prenatal_Id");
            entity.Property(e => e.Reason).HasMaxLength(50);

            entity.HasOne(d => d.Newborn).WithMany(p => p.Interventions)
                .HasForeignKey(d => d.NewbornId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Intervent__Newbo__6D0D32F4");

            entity.HasOne(d => d.PostnatalVisits).WithMany(p => p.Interventions)
                .HasForeignKey(d => d.PostnatalVisitsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Intervent__Postn__6C190EBB");

            entity.HasOne(d => d.Prenatal).WithMany(p => p.Interventions)
                .HasForeignKey(d => d.PrenatalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Intervent__Prena__6B24EA82");
        });

        modelBuilder.Entity<LabSpecialist>(entity =>
        {
            entity.HasKey(e => e.LabSpecialistId).HasName("PK__LabSpeci__C89DDF2F91D060E1");

            entity.ToTable("LabSpecialist");

            entity.Property(e => e.LabSpecialistId).HasColumnName("LabSpecialist_ID");
            entity.Property(e => e.UsersId).HasColumnName("Users_ID");

            entity.HasOne(d => d.Users).WithMany(p => p.LabSpecialists)
                .HasForeignKey(d => d.UsersId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__LabSpecia__Users__49C3F6B7");
        });

        modelBuilder.Entity<MedicalTest>(entity =>
        {
            entity.HasKey(e => e.MedicalTestId).HasName("PK__MedicalT__9ADAEC20D615AE41");

            entity.ToTable("MedicalTest");

            entity.Property(e => e.MedicalTestId).HasColumnName("MedicalTest_Id");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.ExaminationType)
                .HasMaxLength(100)
                .HasColumnName("Examination_type");
            entity.Property(e => e.HealthProfileId).HasColumnName("HealthProfile_ID");
            entity.Property(e => e.LabSpecialistId).HasColumnName("LabSpecialist_ID");
            entity.Property(e => e.MeasruingUnit)
                .HasMaxLength(255)
                .HasColumnName("Measruing_unit");

            entity.HasOne(d => d.HealthProfile).WithMany(p => p.MedicalTests)
                .HasForeignKey(d => d.HealthProfileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__MedicalTe__Healt__75A278F5");

            entity.HasOne(d => d.LabSpecialist).WithMany(p => p.MedicalTests)
                .HasForeignKey(d => d.LabSpecialistId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__MedicalTe__LabSp__74AE54BC");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.MessageId).HasName("PK__Messages__C87C0C9CF8319B7D");

            entity.Property(e => e.ImagePath).HasMaxLength(300);
            entity.Property(e => e.SentAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Receiver).WithMany(p => p.MessageReceivers)
                .HasForeignKey(d => d.ReceiverId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Messages_Receiver");

            entity.HasOne(d => d.Sender).WithMany(p => p.MessageSenders)
                .HasForeignKey(d => d.SenderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Messages_Sender");
        });

        modelBuilder.Entity<Mother>(entity =>
        {
            entity.HasKey(e => e.MotherId).HasName("PK__Mother__BD227568C6C114EF");

            entity.ToTable("Mother");

            entity.Property(e => e.MotherId).HasColumnName("Mother_Id");
            entity.Property(e => e.FormerHealthFacility).HasMaxLength(255);
            entity.Property(e => e.HealthProfileId).HasColumnName("HealthProfile_ID");
            entity.Property(e => e.UsersId).HasColumnName("Users_ID");

            entity.HasOne(d => d.HealthProfile).WithMany(p => p.Mothers)
                .HasForeignKey(d => d.HealthProfileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Mother__HealthPr__46E78A0C");

            entity.HasOne(d => d.Users).WithMany(p => p.Mothers)
                .HasForeignKey(d => d.UsersId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Mother__Users_ID__45F365D3");
        });

        modelBuilder.Entity<Newborn>(entity =>
        {
            entity.HasKey(e => e.NewbornsId).HasName("PK__Newborns__44DEA7DBB2E8674A");

            entity.Property(e => e.NewbornsId).HasColumnName("Newborns_Id");
            entity.Property(e => e.AgeAtBirth).HasColumnName("Age_at_birth");
            entity.Property(e => e.BirthId).HasColumnName("Birth_Id");
            entity.Property(e => e.BirthResult)
                .HasMaxLength(50)
                .HasColumnName("Birth_result");
            entity.Property(e => e.NumberOfBirths).HasColumnName("Number_of_births");
            entity.Property(e => e.Nutrition).HasMaxLength(50);

            entity.HasOne(d => d.Birth).WithMany(p => p.Newborns)
                .HasForeignKey(d => d.BirthId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Newborns__Birth___60A75C0F");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationsId).HasName("PK__Notifica__9688F63CD1834EA7");

            entity.Property(e => e.NotificationsId).HasColumnName("Notifications_Id");
            entity.Property(e => e.Content).HasMaxLength(255);
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.DoctorId).HasColumnName("doctor_Id");
            entity.Property(e => e.MotherId).HasColumnName("Mother_Id");
            entity.Property(e => e.State).HasMaxLength(50);
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.Type).HasMaxLength(50);

            entity.HasOne(d => d.Doctor).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK__Notificat__docto__07C12930");

            entity.HasOne(d => d.Mother).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.MotherId)
                .HasConstraintName("FK__Notificat__Mothe__08B54D69");
        });

        modelBuilder.Entity<PasswordReset>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Password__3214EC0753170ABB");

            entity.Property(e => e.ExpiryTime).HasColumnType("datetime");
            entity.Property(e => e.Token).HasMaxLength(255);

            entity.HasOne(d => d.User).WithMany(p => p.PasswordResets)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_PasswordResets_Users");
        });

        modelBuilder.Entity<PostnatalVisit>(entity =>
        {
            entity.HasKey(e => e.PostnatalVisitsId).HasName("PK__Postnata__480C9A07A9D17C29");

            entity.Property(e => e.PostnatalVisitsId).HasColumnName("PostnatalVisits_Id");
            entity.Property(e => e.BirthId).HasColumnName("Birth_Id");
            entity.Property(e => e.ComplicationNotes)
                .HasMaxLength(255)
                .HasColumnName("complicationNotes");
            entity.Property(e => e.CurrentDates).HasColumnName("Current_dates");
            entity.Property(e => e.IntervetionNotes)
                .HasMaxLength(255)
                .HasColumnName("intervetionNotes");
            entity.Property(e => e.Muac).HasColumnName("MUAC");
            entity.Property(e => e.PreviousVisits).HasColumnName("Previous_Visits");

            entity.HasOne(d => d.Birth).WithMany(p => p.PostnatalVisits)
                .HasForeignKey(d => d.BirthId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Postnatal__Birth__6477ECF3");
        });

        modelBuilder.Entity<Prenatal>(entity =>
        {
            entity.HasKey(e => e.PrenatalId).HasName("PK__Prenatal__F52DCC7E37695659");

            entity.ToTable("Prenatal");

            entity.Property(e => e.PrenatalId).HasColumnName("Prenatal_Id");
            entity.Property(e => e.DoctorId).HasColumnName("doctor_Id");
            entity.Property(e => e.ExpectedDueDate)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("expected_due_date");
            entity.Property(e => e.HealthProfileId).HasColumnName("HealthProfile_ID");
            entity.Property(e => e.MotherId).HasColumnName("Mother_Id");
            entity.Property(e => e.Nots)
                .HasMaxLength(255)
                .HasColumnName("nots");
            entity.Property(e => e.TypeOfPregnancy)
                .HasMaxLength(255)
                .HasColumnName("Type_of_pregnancy");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Prenatals)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK__Prenatal__doctor__5070F446");

            entity.HasOne(d => d.HealthProfile).WithMany(p => p.Prenatals)
                .HasForeignKey(d => d.HealthProfileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Prenatal__Health__4F7CD00D");

            entity.HasOne(d => d.Mother).WithMany(p => p.Prenatals)
                .HasForeignKey(d => d.MotherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Prenatal__Mother__5165187F");
        });

        modelBuilder.Entity<Prenatal1>(entity =>
        {
            entity.HasKey(e => e.PrenatalId).HasName("PK__Prenatal__F52DCC7E2DE04475");

            entity.ToTable("Prenatal1");

            entity.Property(e => e.PrenatalId).HasColumnName("Prenatal_Id");
            entity.Property(e => e.DoctorId).HasColumnName("doctor_Id");
            entity.Property(e => e.ExpectedDueDate)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("expected_due_date");
            entity.Property(e => e.HealthProfileId).HasColumnName("HealthProfile_ID");
            entity.Property(e => e.MotherId).HasColumnName("Mother_Id");
            entity.Property(e => e.TypeOfPregnancy)
                .HasMaxLength(255)
                .HasColumnName("Type_of_pregnancy");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Prenatal1s)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK__Prenatal1__docto__1DB06A4F");

            entity.HasOne(d => d.HealthProfile).WithMany(p => p.Prenatal1s)
                .HasForeignKey(d => d.HealthProfileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Prenatal1__Healt__1CBC4616");

            entity.HasOne(d => d.Mother).WithMany(p => p.Prenatal1s)
                .HasForeignKey(d => d.MotherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Prenatal1__Mothe__1EA48E88");
        });

        modelBuilder.Entity<PrenatalVisit>(entity =>
        {
            entity.HasKey(e => e.PrenatalVisitsId).HasName("PK__Prenatal__98B3728E5CBD3E13");

            entity.Property(e => e.PrenatalVisitsId).HasColumnName("PrenatalVisits_Id");
            entity.Property(e => e.CurrentDates).HasColumnName("Current_dates");
            entity.Property(e => e.HighBloodPressure).HasColumnName("High_blood_pressure");
            entity.Property(e => e.Muac).HasColumnName("MUAC");
            entity.Property(e => e.Nots)
                .HasMaxLength(255)
                .HasColumnName("nots");
            entity.Property(e => e.PregnancyDurationWeeks).HasColumnName("Pregnancy_duration_weeks");
            entity.Property(e => e.PrenatalId).HasColumnName("Prenatal_Id");
            entity.Property(e => e.PreviousVisits).HasColumnName("Previous_visits");

            entity.HasOne(d => d.Prenatal).WithMany(p => p.PrenatalVisits)
                .HasForeignKey(d => d.PrenatalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PrenatalV__Prena__6754599E");

            entity.HasMany(d => d.ComplicationsNavigation).WithMany(p => p.PrenatalVisitsNavigation)
                .UsingEntity<Dictionary<string, object>>(
                    "PrenatalVisitComplication",
                    r => r.HasOne<Complication>().WithMany()
                        .HasForeignKey("ComplicationId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_PVC_Complication"),
                    l => l.HasOne<PrenatalVisit>().WithMany()
                        .HasForeignKey("PrenatalVisitId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_PVC_PrenatalVisit"),
                    j =>
                    {
                        j.HasKey("PrenatalVisitId", "ComplicationId");
                        j.ToTable("PrenatalVisitComplication");
                    });
        });

        modelBuilder.Entity<ReportEntry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ReportEn__3214EC07D9F6FD7B");

            entity.Property(e => e.AdminName).HasMaxLength(150);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FileName).HasMaxLength(255);

            entity.HasOne(d => d.Admin).WithMany(p => p.ReportEntries)
                .HasForeignKey(d => d.AdminId)
                .HasConstraintName("FK__ReportEnt__Admin__7BE56230");
        });

        modelBuilder.Entity<ShiftPeriod>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ShiftPer__3214EC079A16A90E");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<TypeOfDoctor>(entity =>
        {
            entity.HasKey(e => e.TypeOfDoctorId).HasName("PK__TypeOfDo__9DF11327375E496E");

            entity.ToTable("TypeOfDoctor");

            entity.Property(e => e.TypeOfDoctorId).HasColumnName("TypeOfDoctor_ID");
            entity.Property(e => e.TypeOfDoctor1)
                .HasMaxLength(255)
                .HasColumnName("type_of_doctor");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UsersId).HasName("PK__Users__EB68290D98C3B468");

            entity.Property(e => e.UsersId).HasColumnName("Users_ID");
            entity.Property(e => e.AdminId).HasColumnName("Admin_ID");
            entity.Property(e => e.City).HasMaxLength(255);
            entity.Property(e => e.Country).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Fname)
                .HasMaxLength(25)
                .HasColumnName("FName");
            entity.Property(e => e.Images).HasMaxLength(255);
            entity.Property(e => e.Lname)
                .HasMaxLength(25)
                .HasColumnName("LName");
            entity.Property(e => e.Mname)
                .HasMaxLength(25)
                .HasColumnName("MName");
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Sex).HasMaxLength(25);
            entity.Property(e => e.State).HasMaxLength(50);
            entity.Property(e => e.Street).HasMaxLength(255);
            entity.Property(e => e.UserName).HasMaxLength(255);
            entity.Property(e => e.UserRule).HasMaxLength(50);

            entity.HasOne(d => d.Admin).WithMany(p => p.Users)
                .HasForeignKey(d => d.AdminId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Users__Admin_ID__398D8EEE");
        });

        modelBuilder.Entity<Users1>(entity =>
        {
            entity.HasKey(e => e.UsersId).HasName("PK__Users1__EB68290DF01CAB59");

            entity.ToTable("Users1");

            entity.Property(e => e.UsersId).HasColumnName("Users_ID");
            entity.Property(e => e.AdminId).HasColumnName("Admin_ID");
            entity.Property(e => e.City).HasMaxLength(255);
            entity.Property(e => e.Country).HasMaxLength(255);
            entity.Property(e => e.Fname)
                .HasMaxLength(25)
                .HasColumnName("FName");
            entity.Property(e => e.Images).HasMaxLength(255);
            entity.Property(e => e.Lname)
                .HasMaxLength(25)
                .HasColumnName("LName");
            entity.Property(e => e.Mname)
                .HasMaxLength(25)
                .HasColumnName("MName");
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Sex).HasMaxLength(25);
            entity.Property(e => e.State).HasMaxLength(50);
            entity.Property(e => e.Street).HasMaxLength(255);
            entity.Property(e => e.UserName).HasMaxLength(255);
            entity.Property(e => e.UserRule).HasMaxLength(50);

            entity.HasOne(d => d.Admin).WithMany(p => p.Users1s)
                .HasForeignKey(d => d.AdminId)
                .HasConstraintName("FK__Users1__Admin_ID__17036CC0");
        });

        modelBuilder.Entity<VaccinationCart>(entity =>
        {
            entity.HasKey(e => e.VaccinationCartId).HasName("PK__Vaccinat__D80D0724E8E29E54");

            entity.ToTable("VaccinationCart");

            entity.Property(e => e.VaccinationCartId).HasColumnName("VaccinationCart_Id");
            entity.Property(e => e.ChildId).HasColumnName("Child_Id");
            entity.Property(e => e.DoctorId).HasColumnName("doctor_Id");
            entity.Property(e => e.HealthProfileId).HasColumnName("HealthProfile_ID");
            entity.Property(e => e.NameOfFacility)
                .HasMaxLength(255)
                .HasColumnName("Name_of_facility");
            entity.Property(e => e.VaccinesId).HasColumnName("Vaccines_Id");

            entity.HasOne(d => d.Child).WithMany(p => p.VaccinationCarts)
                .HasForeignKey(d => d.ChildId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Vaccinati__Child__7F2BE32F");

            entity.HasOne(d => d.Doctor).WithMany(p => p.VaccinationCarts)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK__Vaccinati__docto__00200768");

            entity.HasOne(d => d.HealthProfile).WithMany(p => p.VaccinationCarts)
                .HasForeignKey(d => d.HealthProfileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Vaccinati__Healt__7E37BEF6");

            entity.HasOne(d => d.Vaccines).WithMany(p => p.VaccinationCarts)
                .HasForeignKey(d => d.VaccinesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Vaccinati__Vacci__7D439ABD");
        });

        modelBuilder.Entity<VaccinationCart1>(entity =>
        {
            entity.HasKey(e => e.VaccinationCartId).HasName("PK__Vaccinat__D80D072415D7B7DE");

            entity.ToTable("VaccinationCart1");

            entity.Property(e => e.VaccinationCartId).HasColumnName("VaccinationCart_Id");
            entity.Property(e => e.ChildId).HasColumnName("Child_Id");
            entity.Property(e => e.DateOfVaccination).HasDefaultValueSql("(CONVERT([date],getdate()))");
            entity.Property(e => e.DoctorId).HasColumnName("doctor_Id");
            entity.Property(e => e.HealthProfileId).HasColumnName("HealthProfile_ID");
            entity.Property(e => e.NameOfFacility)
                .HasMaxLength(255)
                .HasColumnName("Name_of_facility");
            entity.Property(e => e.Notes).HasMaxLength(100);
            entity.Property(e => e.VaccinesId).HasColumnName("Vaccines_Id");

            entity.HasOne(d => d.Child).WithMany(p => p.VaccinationCart1s)
                .HasForeignKey(d => d.ChildId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Vaccinati__Child__6CD828CA");

            entity.HasOne(d => d.Doctor).WithMany(p => p.VaccinationCart1s)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK__Vaccinati__docto__6DCC4D03");

            entity.HasOne(d => d.HealthProfile).WithMany(p => p.VaccinationCart1s)
                .HasForeignKey(d => d.HealthProfileId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Vaccinati__Healt__6BE40491");

            entity.HasOne(d => d.Vaccines).WithMany(p => p.VaccinationCart1s)
                .HasForeignKey(d => d.VaccinesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Vaccinati__Vacci__6AEFE058");
        });

        modelBuilder.Entity<Vaccine>(entity =>
        {
            entity.HasKey(e => e.VaccinesId).HasName("PK__Vaccines__C073557DEB6F57F2");

            entity.Property(e => e.VaccinesId).HasColumnName("Vaccines_Id");
            entity.Property(e => e.AgeOfCategoryId).HasColumnName("Age_of_Category_ID");
            entity.Property(e => e.VaccinesName)
                .HasMaxLength(100)
                .HasColumnName("Vaccines_Name");

            entity.HasOne(d => d.AgeOfCategory).WithMany(p => p.VaccinesNavigation)
                .HasForeignKey(d => d.AgeOfCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Vaccines__Age_of__7A672E12");
        });

        modelBuilder.Entity<VaccineAgeCategory>(entity =>
        {
            entity.HasKey(e => e.VaccineAgeCategoryId).HasName("PK__VaccineA__F37BDA9BEEC11FF1");

            entity.ToTable("VaccineAgeCategory");

            entity.HasIndex(e => new { e.VaccinesId, e.AgeOfCategoryId }, "UQ_VaccineAgeCategory").IsUnique();

            entity.Property(e => e.VaccineAgeCategoryId).HasColumnName("VaccineAgeCategory_Id");
            entity.Property(e => e.AgeOfCategoryId).HasColumnName("Age_of_Category_Id");
            entity.Property(e => e.VaccinesId).HasColumnName("Vaccines_Id");

            entity.HasOne(d => d.AgeOfCategory).WithMany(p => p.VaccineAgeCategories)
                .HasForeignKey(d => d.AgeOfCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__VaccineAg__Age_o__43A1090D");

            entity.HasOne(d => d.Vaccines).WithMany(p => p.VaccineAgeCategories)
                .HasForeignKey(d => d.VaccinesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__VaccineAg__Vacci__42ACE4D4");
        });

        modelBuilder.Entity<Vaccines1>(entity =>
        {
            entity.HasKey(e => e.VaccinesId).HasName("PK__Vaccines__C073557DB0BDA342");

            entity.ToTable("Vaccines1");

            entity.Property(e => e.VaccinesId).HasColumnName("Vaccines_Id");
            entity.Property(e => e.VaccinesName)
                .HasMaxLength(100)
                .HasColumnName("Vaccines_Name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
