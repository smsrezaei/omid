using Entities.Models.ECommerce;
using Microsoft.EntityFrameworkCore;
using Repository.Interceptors;
using System;
using System.Collections.Generic;

namespace Repository;
//dotnet ef dbcontext scaffold "Server=.;Database=ECommerce;User=sa;Password=123;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -o Model
public partial class ECommerceContext : DbContext
{

    public ECommerceContext(DbContextOptions<ECommerceContext> options)
        : base(options)
    {
    }


    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<CommentType> CommentTypes { get; set; }

    public virtual DbSet<Factor> Factors { get; set; }

    public virtual DbSet<FactorDetail> FactorDetails { get; set; }

    public virtual DbSet<Entities.Models.ECommerce.File> Files { get; set; }

    public virtual DbSet<FileEntityType> FileEntityTypes { get; set; }

    public virtual DbSet<LastLogin> LastLogins { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<MessageType> MessageTypes { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<Person> People { get; set; }

    public virtual DbSet<PersonType> PersonTypes { get; set; }

    public virtual DbSet<ProblemReport> ProblemReports { get; set; }

    public virtual DbSet<ProblemReportType> ProblemReportTypes { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ReportType> ReportTypes { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<RoleClaim> RoleClaims { get; set; }

    public virtual DbSet<SmsVerificationCodeHistory> SmsVerificationCodeHistories { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<Entities.Models.ECommerce.User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<City>(entity =>
        {
            entity.ToTable("City", "Common");

            entity.Property(e => e.Id)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(255)
                .HasColumnName("CODE");
            entity.Property(e => e.Owner)
                .HasMaxLength(255)
                .HasColumnName("OWNER");
            entity.Property(e => e.StateId)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("STATE_ID");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("TITLE");
            entity.Property(e => e.Titleen)
                .HasMaxLength(255)
                .HasColumnName("TITLEEN");

            entity.HasOne(d => d.State).WithMany(p => p.Cities)
                .HasForeignKey(d => d.StateId)
                .HasConstraintName("FK_City_State");
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.ToTable("Comment", "Ecommerce");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.CreatedUserName).HasMaxLength(255);

            entity.HasOne(d => d.CommentType).WithMany(p => p.Comments)
                .HasForeignKey(d => d.CommentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Comment_CommentType");
        });

        modelBuilder.Entity<CommentType>(entity =>
        {
            entity.ToTable("CommentType", "Ecommerce");

            entity.Property(e => e.CommentTypeName).HasMaxLength(255);
        });

        modelBuilder.Entity<Factor>(entity =>
        {
            entity.ToTable("Factor", "Wallet");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.Discount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.FactorCode).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(50);
        });

        modelBuilder.Entity<FactorDetail>(entity =>
        {
            entity.ToTable("FactorDetail", "Wallet");

            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 0)");
        });

        modelBuilder.Entity<Entities.Models.ECommerce.File>(entity =>
        {
            entity.ToTable("File", "Common");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.FileExtension).HasMaxLength(255);
            entity.Property(e => e.FileName).HasMaxLength(255);
            entity.Property(e => e.FileSize).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.FileType).HasMaxLength(255);

            entity.HasOne(d => d.FileEntityType).WithMany(p => p.Files)
                .HasForeignKey(d => d.FileEntityTypeId)
                .HasConstraintName("FK_File_FileEntityType");
        });

        modelBuilder.Entity<FileEntityType>(entity =>
        {
            entity.ToTable("FileEntityType", "Common");

            entity.Property(e => e.FileEntityTypeName).HasMaxLength(255);
        });

        modelBuilder.Entity<LastLogin>(entity =>
        {
            entity.ToTable("LastLogin", "Observation");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.ToTable("Message", "Common");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.FullName).HasMaxLength(255);
            entity.Property(e => e.MessageText).HasMaxLength(1000);
            entity.Property(e => e.MobileNumber).HasMaxLength(50);
            entity.Property(e => e.Subject).HasMaxLength(255);

            entity.HasOne(d => d.MessageType).WithMany(p => p.Messages)
                .HasForeignKey(d => d.MessageTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Message_MessageType");
        });

        modelBuilder.Entity<MessageType>(entity =>
        {
            entity.ToTable("MessageType", "Common");

            entity.Property(e => e.MessageTypeName).HasMaxLength(255);
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.ToTable("Permission", "Common");

            entity.HasIndex(e => new { e.Action, e.Controller }, "IX_Permission").IsUnique();

            entity.Property(e => e.Action).HasMaxLength(255);
            entity.Property(e => e.Controller).HasMaxLength(255);
            entity.Property(e => e.Roles).HasMaxLength(255);
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.ToTable("Person", "Common");

            entity.HasIndex(e => e.UserId, "IX_Person").IsUnique();

            entity.Property(e => e.CityId).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.CompanyName).HasMaxLength(255);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("EMail");
            entity.Property(e => e.EnFamily).HasMaxLength(255);
            entity.Property(e => e.EnName).HasMaxLength(255);
            entity.Property(e => e.Family).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.JobTitle).HasMaxLength(255);
            entity.Property(e => e.MajorFieldOrientation).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.NationalCode).HasMaxLength(50);
            entity.Property(e => e.PhoneNumber).HasMaxLength(50);
            entity.Property(e => e.StudentNumber).HasMaxLength(50);
            entity.Property(e => e.WebSite).HasMaxLength(255);

            entity.HasOne(d => d.City).WithMany(p => p.People)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("FK_Person_City");

            entity.HasOne(d => d.PersonType).WithMany(p => p.People)
                .HasForeignKey(d => d.PersonTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Person_PersonType");
        });

        modelBuilder.Entity<PersonType>(entity =>
        {
            entity.ToTable("PersonType", "Common");

            entity.Property(e => e.PersonTypeName).HasMaxLength(255);
        });

        modelBuilder.Entity<ProblemReport>(entity =>
        {
            entity.ToTable("ProblemReport", "Common");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.ReportType).WithMany(p => p.ProblemReports)
                .HasForeignKey(d => d.ReportTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProblemReport_ReportType");
        });

        modelBuilder.Entity<ProblemReportType>(entity =>
        {
            entity.ToTable("ProblemReportType", "Common");

            entity.Property(e => e.ProblemReportTypeName).HasMaxLength(255);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Product", "Ecommerce");

            entity.Property(e => e.Name).HasMaxLength(255);
        });

        modelBuilder.Entity<ReportType>(entity =>
        {
            entity.ToTable("ReportType", "Common");

            entity.Property(e => e.ReportTypeName).HasMaxLength(255);

            entity.HasOne(d => d.ProblemReportType).WithMany(p => p.ReportTypes)
                .HasForeignKey(d => d.ProblemReportTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ReportType_ProblemReportType");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Roles", "Common");

            entity.Property(e => e.RoleName).HasMaxLength(256);
        });

        modelBuilder.Entity<RoleClaim>(entity =>
        {
            entity.ToTable("RoleClaims", "Common");

            entity.HasOne(d => d.Role).WithMany(p => p.RoleClaims)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RoleClaims_Roles");
        });

        modelBuilder.Entity<SmsVerificationCodeHistory>(entity =>
        {
            entity.ToTable("SmsVerificationCodeHistory", "Observation");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.ToTable("State", "Common");

            entity.Property(e => e.Id)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(255)
                .HasColumnName("CODE");
            entity.Property(e => e.CountryId)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("COUNTRY_ID");
            entity.Property(e => e.Nationalcode)
                .HasMaxLength(255)
                .HasColumnName("NATIONALCODE");
            entity.Property(e => e.Telcode)
                .HasMaxLength(255)
                .HasColumnName("TELCODE");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("TITLE");
            entity.Property(e => e.Title2)
                .HasMaxLength(255)
                .HasColumnName("TITLE2");
        });

        modelBuilder.Entity<Entities.Models.ECommerce.User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_User");

            entity.ToTable("Users", "Common");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.TinaUserId).HasMaxLength(50);
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.ToTable("UserRoles", "Common");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
          .AddInterceptors(new SoftDeleteInterceptor());

    }


}
