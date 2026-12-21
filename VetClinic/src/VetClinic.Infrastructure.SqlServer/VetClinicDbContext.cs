using Microsoft.EntityFrameworkCore;
using VetClinic.Domain.Entities;

namespace VetClinic.Infrastructure.SqlServer;

public sealed class VetClinicDbContext(DbContextOptions<VetClinicDbContext> options) : DbContext(options)
{
    public DbSet<Breed> Breeds => Set<Breed>();
    public DbSet<Specialization> Specializations => Set<Specialization>();
    public DbSet<Owner> Owners => Set<Owner>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<Veterinarian> Veterinarians => Set<Veterinarian>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Breed>()
            .Property(b => b.Name).HasMaxLength(Breed.MaxNameLength);

        modelBuilder.Entity<Specialization>()
            .Property(s => s.Name).HasMaxLength(Specialization.MaxNameLength);

        modelBuilder.Entity<Owner>(entity =>
        {
            entity.Property(o => o.FullName).HasMaxLength(Owner.MaxFullNameLength);
            entity.Property(o => o.Phone).HasMaxLength(Owner.MaxPhoneLength);
            entity.Property(o => o.Address).HasMaxLength(Owner.MaxAddressLength);
        });

        modelBuilder.Entity<Pet>(entity =>
        {
            entity.Property(p => p.Name).HasMaxLength(Pet.MaxNameLength);
            entity.Property(p => p.WeightKg).HasPrecision(28, 24);

            entity.HasOne(p => p.Breed)
                .WithMany()
                .HasForeignKey(p => p.BreedId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Owner)
                .WithMany(o => o.Pets)
                .HasForeignKey(p => p.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Veterinarian>(entity =>
        {
            entity.Property(v => v.PassportNumber).HasMaxLength(Veterinarian.MaxPassportNumberLength);
            entity.Property(v => v.FullName).HasMaxLength(Veterinarian.MaxFullNameLength);
            entity.HasIndex(v => v.PassportNumber).IsUnique();

            entity.HasOne(v => v.Specialization)
                .WithMany()
                .HasForeignKey(v => v.SpecializationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasIndex(a => a.ImportId).IsUnique();

            entity.HasOne(a => a.Pet)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PetId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Veterinarian)
                .WithMany(v => v.Appointments)
                .HasForeignKey(a => a.VeterinarianId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
