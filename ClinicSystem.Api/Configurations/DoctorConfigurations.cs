using ClinicSystem.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSystem.Api.Configurations;

public class DoctorConfigurations : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.Property(d => d.FullName)
            .IsRequired().HasMaxLength(100);

        builder.Property(d => d.Email)
            .IsRequired().HasMaxLength(100);
        builder.HasIndex(d => d.Email).IsUnique();
        
        builder.Property(d => d.Phone)
            .IsRequired().HasMaxLength(20);
        builder.HasIndex(d => d.Phone).IsUnique();
        
        builder.Property(d => d.Title)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);
        
        builder.HasOne(d => d.Clinic)
            .WithMany(p => p.Doctors)
            .HasForeignKey(d => d.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}