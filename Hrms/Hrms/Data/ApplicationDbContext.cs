using Hrms.Models.UserModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace Hrms.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // HRMS Tables
        public DbSet<User> Users { get; set; }
        public DbSet<Leaves> Leaves { get; set; }
        public DbSet<Attendence> Attendances { get; set; }
        public DbSet<Payroll> Payments { get; set; }
        public DbSet<Contactus> ContactMsg { get; set; }
        public DbSet<CareerApplication> CareerApplications { get; set; }

        public DbSet<Support> Supports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Apply CareerApplication configuration
            modelBuilder.ApplyConfiguration(new CareerApplicationConfiguration());

            // Seed Admin User
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                FullName = "Wasay",
                Email = "admin@gmail.com",
                Password = "123456",
                Phone = "03001234567",
                Role = "Admin",
                Department = "Management",
                ImageUrl = "/images/person_1.jpg",
                DateCreated = DateTime.Now
            });
        }
    }

    // Fluent API configuration for CareerApplication
    public class CareerApplicationConfiguration : IEntityTypeConfiguration<CareerApplication>
    {
        public void Configure(EntityTypeBuilder<CareerApplication> builder)
        {
            builder.ToTable("CareerApplications");

            // Primary Key
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(c => c.FullName)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(c => c.Email)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.Phone)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(c => c.Position)
                   .IsRequired()
                   .HasMaxLength(100);

            // ResumePath stores uploaded file path
            builder.Property(c => c.ResumePath)
                   .HasMaxLength(250);

            builder.Property(c => c.DateApplied)
                   .IsRequired()
                   .HasDefaultValueSql("GETDATE()");
        }
    }
}
