using InsuranceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InsuranceApp.Infrastructure.Persistence.Configurations;

public class InsuranceApplicationConfiguration : IEntityTypeConfiguration<InsuranceApplication>
{
    public void Configure(EntityTypeBuilder<InsuranceApplication> builder)
    {
        builder.ToTable("insurance_applications", table =>
        {
            table.HasCheckConstraint("ck_insurance_applications_premium_positive", "premium > 0");
            table.HasCheckConstraint(
                "ck_insurance_applications_status_valid",
                "status IN ('Submitted', 'Underwriting', 'Approved', 'Rejected')");
        });

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasColumnName("id")
            .HasColumnType("uuid")
            .ValueGeneratedNever();

        builder.Property(a => a.ApplicationNumber)
            .HasColumnName("application_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(a => a.CustomerName)
            .HasColumnName("customer_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(a => a.ProductCode)
            .HasColumnName("product_code")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(a => a.Premium)
            .HasColumnName("premium")
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.Property(a => a.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(a => a.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(a => a.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.HasIndex(a => a.ApplicationNumber)
            .IsUnique()
            .HasDatabaseName("ux_insurance_applications_application_number");

        builder.HasIndex(a => a.Status)
            .HasDatabaseName("ix_insurance_applications_status");

        builder.HasIndex(a => a.CreatedAt)
            .HasDatabaseName("ix_insurance_applications_created_at");

        builder.HasIndex(a => new { a.Status, a.CreatedAt })
            .HasDatabaseName("ix_insurance_applications_status_created_at");
    }
}
