using CatShelter.Models;
using CatShelter.Enums;
using Microsoft.EntityFrameworkCore;

namespace CatShelter.Data;

public class CatShelterDbContext : DbContext
{
    public CatShelterDbContext(DbContextOptions<CatShelterDbContext> options)
        : base(options) { }

    public DbSet<Cat> Cats => Set<Cat>();
    public DbSet<Visitor> Visitors => Set<Visitor>();
    public DbSet<Volunteer> Volunteers => Set<Volunteer>();
    public DbSet<AdoptionRequest> AdoptionRequests => Set<AdoptionRequest>();
    public DbSet<CareSchedule> CareSchedules => Set<CareSchedule>();
    public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();
    public DbSet<Visit> Visits => Set<Visit>();
    public DbSet<Donation> Donations => Set<Donation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cat>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Breed).HasMaxLength(100);
            entity.Property(c => c.Description).HasMaxLength(1000);
            entity.Property(c => c.PhotoUrl).HasMaxLength(500);
            entity.Property(c => c.Status)
                  .HasConversion<string>();
            entity.Property(c => c.Gender)
                  .HasConversion<string>();
        });

        modelBuilder.Entity<Visitor>(entity =>
        {
            entity.HasKey(v => v.Id);
            entity.Property(v => v.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(v => v.LastName).IsRequired().HasMaxLength(100);
            entity.Property(v => v.Email).IsRequired().HasMaxLength(200);
            entity.HasIndex(v => v.Email).IsUnique();
            entity.Property(v => v.Phone).HasMaxLength(20);
        });

        modelBuilder.Entity<Volunteer>(entity =>
        {
            entity.HasKey(v => v.Id);
            entity.Property(v => v.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(v => v.LastName).IsRequired().HasMaxLength(100);
            entity.Property(v => v.Email).IsRequired().HasMaxLength(200);
            entity.HasIndex(v => v.Email).IsUnique();
            entity.Property(v => v.Status)
                  .HasConversion<string>();
        });

        modelBuilder.Entity<AdoptionRequest>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Status)
                  .HasConversion<string>();
            entity.Property(a => a.HousingType).HasMaxLength(50);
            entity.Property(a => a.AdminComment).HasMaxLength(500);

            entity.HasOne(a => a.Cat)
                  .WithMany(c => c.AdoptionRequests)
                  .HasForeignKey(a => a.CatId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Visitor)
                  .WithMany(v => v.AdoptionRequests)
                  .HasForeignKey(a => a.VisitorId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CareSchedule>(entity =>
        {
            entity.HasKey(cs => cs.Id);
            entity.Property(cs => cs.Status)
                  .HasConversion<string>();
            entity.Property(cs => cs.Notes).HasMaxLength(500);

            entity.HasOne(cs => cs.Cat)
                  .WithMany(c => c.CareSchedules)
                  .HasForeignKey(cs => cs.CatId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(cs => cs.Volunteer)
                  .WithMany(v => v.CareSchedules)
                  .HasForeignKey(cs => cs.VolunteerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MedicalRecord>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.Property(m => m.Diagnosis).IsRequired().HasMaxLength(500);
            entity.Property(m => m.Treatment).HasMaxLength(1000);
            entity.Property(m => m.VetName).HasMaxLength(200);

            entity.HasOne(m => m.Cat)
                  .WithMany(c => c.MedicalRecords)
                  .HasForeignKey(m => m.CatId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Visit>(entity =>
        {
            entity.HasKey(v => v.Id);
            entity.Property(v => v.Notes).HasMaxLength(500);

            entity.HasOne(v => v.Visitor)
                  .WithMany(vis => vis.Visits)
                  .HasForeignKey(v => v.VisitorId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Donation>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Amount)
                  .HasColumnType("decimal(18,2)");
            entity.Property(d => d.Currency).HasMaxLength(10);
            entity.Property(d => d.Message).HasMaxLength(500);

            entity.HasOne(d => d.Visitor)
                  .WithMany(v => v.Donations)
                  .HasForeignKey(d => d.VisitorId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cat>().HasData(
            new Cat
            {
                Id = 1, Name = "Мурчик", AgeMonths = 12, Breed = "Мікс",
                Gender = Gender.Male, Description = "Ласкавий і грайливий котик",
                Status = CatStatus.Available, IsVaccinated = true,
                IsSterilized = true, ArrivedAt = new DateTime(2024, 1, 15)
            },
            new Cat
            {
                Id = 2, Name = "Сніжинка", AgeMonths = 8, Breed = "Британська",
                Gender = Gender.Female, Description = "Тиха і спокійна кішечка",
                Status = CatStatus.Available, IsVaccinated = true,
                IsSterilized = false, ArrivedAt = new DateTime(2024, 3, 10)
            },
            new Cat
            {
                Id = 3, Name = "Рудик", AgeMonths = 36, Breed = "Мейн-кун",
                Gender = Gender.Male, Description = "Великий і добродушний",
                Status = CatStatus.Quarantine, IsVaccinated = false,
                IsSterilized = false, ArrivedAt = new DateTime(2024, 5, 1)
            }
        );
    }
}
