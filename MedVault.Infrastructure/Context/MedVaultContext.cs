using Microsoft.EntityFrameworkCore;

namespace MedVault.Domain.Models;

public partial class MedVaultContext : DbContext
{
    public MedVaultContext()
    {
    }

    public MedVaultContext(DbContextOptions<MedVaultContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DoctorProfile> DoctorProfiles { get; set; }

    public virtual DbSet<DoctorSpecialization> DoctorSpecializations { get; set; }

    public virtual DbSet<DocumentType> DocumentTypes { get; set; }

    public virtual DbSet<OutsideDoctorProfile> OutsideDoctorProfiles { get; set; }

    public virtual DbSet<PatientDocument> PatientDocuments { get; set; }

    public virtual DbSet<PatientHealthInfo> PatientHealthInfos { get; set; }

    public virtual DbSet<PatientProfile> PatientProfiles { get; set; }

    public virtual DbSet<QrCode> QrCodes { get; set; }

    public virtual DbSet<Reminder> Reminders { get; set; }


    public virtual DbSet<User> Users { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=MedVault;Username=postgres;Password=postgres");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DoctorProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("doctorprofile_pkey");

            entity.ToTable("doctorprofile");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.HospitalAddress).HasColumnName("hospitaladdress");
            entity.Property(e => e.HospitalContactNumber)
                .HasMaxLength(15)
                .HasColumnName("hospitalcontactnumber");
            entity.Property(e => e.HospitalName)
                .HasMaxLength(255)
                .HasColumnName("hospitalname");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.NumberOfActivePatients).HasColumnName("numberofactivepatients");
            entity.Property(e => e.Qualification)
                .HasMaxLength(255)
                .HasColumnName("qualification");
            entity.Property(e => e.SpecializationId).HasColumnName("specializationid");
            entity.Property(e => e.UserId).HasColumnName("userid");
            entity.Property(e => e.YearsOfExperience).HasColumnName("yearsofexperience");

            entity.HasOne(d => d.Specialization).WithMany(p => p.DoctorProfiles)
                .HasForeignKey(d => d.SpecializationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("doctorprofile_specializationid_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.DoctorProfiles)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("doctorprofile_userid_fkey");
        });

        modelBuilder.Entity<DoctorSpecialization>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("doctorspecialization_pkey");

            entity.ToTable("doctorspecialization");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Specialization)
                .HasMaxLength(255)
                .HasColumnName("specialization");
        });

        modelBuilder.Entity<DocumentType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("documenttype_pkey");

            entity.ToTable("documenttype");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DocumentName)
                .HasMaxLength(255)
                .HasColumnName("documentname");
        });

        modelBuilder.Entity<OutsideDoctorProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("outsidedoctorprofile_pkey");

            entity.ToTable("outsidedoctorprofile");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ContactNumber)
                .HasMaxLength(15)
                .HasColumnName("contactnumber");
            entity.Property(e => e.FirstName)
                .HasMaxLength(255)
                .HasColumnName("firstname");
            entity.Property(e => e.HospitalName)
                .HasMaxLength(255)
                .HasColumnName("hospitalname");
            entity.Property(e => e.LastName)
                .HasMaxLength(255)
                .HasColumnName("lastname");
            entity.Property(e => e.NumberOfActivePatients).HasColumnName("numberofactivepatients");
            entity.Property(e => e.SpecializationId).HasColumnName("specializationid");

            entity.HasOne(d => d.Specialization).WithMany(p => p.OutsideDoctorProfiles)
                .HasForeignKey(d => d.SpecializationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("outsidedoctorprofile_specializationid_fkey");
        });

        modelBuilder.Entity<PatientDocument>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("patientdocuments_pkey");

            entity.ToTable("patientdocuments");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.DocumentInfo).HasColumnName("documentinfo");
            entity.Property(e => e.DocumentName)
                .HasMaxLength(255)
                .HasColumnName("documentname");
            entity.Property(e => e.DocumentTypeId).HasColumnName("documenttypeid");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("isdeleted");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updatedat");
            entity.Property(e => e.UserId).HasColumnName("userid");

            entity.HasOne(d => d.DocumentType).WithMany(p => p.PatientDocuments)
                .HasForeignKey(d => d.DocumentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("patientdocuments_documenttypeid_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.PatientDocuments)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("patientdocuments_userid_fkey");
        });

        modelBuilder.Entity<PatientHealthInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("patienthealthinfo_pkey");

            entity.ToTable("patienthealthinfo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ConditionSinceYears).HasColumnName("conditionsinceyears");
            entity.Property(e => e.HealthCondition)
                .HasMaxLength(255)
                .HasColumnName("healthcondition");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("isdeleted");
            entity.Property(e => e.IsDoctorRegistered)
                .HasDefaultValue(true)
                .HasColumnName("isdoctorregistered");
            entity.Property(e => e.IsUnderMedication)
                .HasDefaultValue(true)
                .HasColumnName("isundermedication");
            entity.Property(e => e.PatientId).HasColumnName("patientid");
            entity.Property(e => e.TreatingDoctorId).HasColumnName("treatingdoctorid");

            entity.HasOne(d => d.Patient).WithMany(p => p.Patienthealthinfos)
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("patienthealthinfo_patientid_fkey");

            entity.HasOne(d => d.TreatingDoctor).WithMany(p => p.PatientHealthInfos)
                .HasForeignKey(d => d.TreatingDoctorId)
                .HasConstraintName("patienthealthinfo_treatingdoctorid_fkey");
        });

        modelBuilder.Entity<PatientProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("patientprofile_pkey");

            entity.ToTable("patientprofile");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BloodGroup)
                .HasMaxLength(10)
                .HasColumnName("bloodgroup");
            entity.Property(e => e.Bmi)
                .HasPrecision(5, 2)
                .HasColumnName("bmi");
            entity.Property(e => e.EmergencyContactNumber)
                .HasMaxLength(15)
                .HasColumnName("emergencycontactnumber");
            entity.Property(e => e.HasAlcoholAddiction)
                .HasDefaultValue(false)
                .HasColumnName("hasalcoholaddiction");
            entity.Property(e => e.HasOtherAddictions)
                .HasDefaultValue(false)
                .HasColumnName("hasotheraddictions");
            entity.Property(e => e.HasTobaccoAddiction)
                .HasDefaultValue(false)
                .HasColumnName("hastobaccoaddiction");
            entity.Property(e => e.Height)
                .HasPrecision(5, 2)
                .HasColumnName("height");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("isdeleted");
            entity.Property(e => e.UserId).HasColumnName("userid");
            entity.Property(e => e.Weight)
                .HasPrecision(5, 2)
                .HasColumnName("weight");

            entity.HasOne(d => d.User).WithMany(p => p.PatientProfiles)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("patientprofile_userid_fkey");
        });

        modelBuilder.Entity<QrCode>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("qrcode_pkey");

            entity.ToTable("qrcode");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DocumentId).HasColumnName("documentid");
            entity.Property(e => e.ExpiryDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("expirydate");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("isdeleted");
            entity.Property(e => e.QrCodeLink).HasColumnName("qrcodelink");
            entity.Property(e => e.UserId).HasColumnName("userid");

            entity.HasOne(d => d.Document).WithMany(p => p.QrCodes)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("qrcode_documentid_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Qrcodes)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("qrcode_userid_fkey");
        });

        modelBuilder.Entity<Reminder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("reminder_pkey");

            entity.ToTable("reminder");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("isdeleted");
            entity.Property(e => e.Recurrenceinterval).HasColumnName("recurrenceinterval");
            entity.Property(e => e.ReminderDate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("reminderdate");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updatedat");
            entity.Property(e => e.Userid).HasColumnName("userid");

            entity.HasOne(d => d.User).WithMany(p => p.Reminders)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("reminder_userid_fkey");
        });


        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("User_pkey");

            entity.ToTable("User");

            entity.HasIndex(e => e.Email, "User_email_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.City)
                .HasMaxLength(255)
                .HasColumnName("city");
            entity.Property(e => e.ContactNumber).HasMaxLength(15);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Dob).HasColumnName("dob");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(255)
                .HasColumnName("firstname");
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .HasColumnName("gender");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");
            entity.Property(e => e.LastName)
                .HasMaxLength(255)
                .HasColumnName("lastname");
            entity.Property(e => e.MiddleName)
                .HasMaxLength(255)
                .HasColumnName("middlename");
            entity.Property(e => e.PasswordHash).HasColumnName("passwordhash");
            entity.Property(e => e.Role).HasColumnName("Role");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updatedat");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
