using InsuranceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InsuranceApp.Infrastructure.Persistence.Configurations;

public class ApplicationImageConfiguration : IEntityTypeConfiguration<ApplicationImage>
{
    public const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    public void Configure(EntityTypeBuilder<ApplicationImage> builder)
    {
        builder.ToTable("application_images", table =>
        {
            table.HasCheckConstraint(
                "ck_application_images_file_size",
                $"file_size > 0 AND file_size <= {MaxFileSizeBytes}");
        });

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Id)
            .HasColumnName("id")
            .HasColumnType("uuid")
            .ValueGeneratedNever();

        builder.Property(i => i.ApplicationId)
            .HasColumnName("application_id")
            .HasColumnType("uuid")
            .IsRequired();

        builder.Property(i => i.FileName)
            .HasColumnName("file_name")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(i => i.ContentType)
            .HasColumnName("content_type")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(i => i.FileSize)
            .HasColumnName("file_size")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(i => i.ImageData)
            .HasColumnName("image_data")
            .HasColumnType("bytea")
            .IsRequired();

        builder.Property(i => i.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.HasOne(i => i.Application)
            .WithMany(a => a.Images)
            .HasForeignKey(i => i.ApplicationId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("fk_application_images_insurance_applications_application_id");

        builder.HasIndex(i => i.ApplicationId)
            .HasDatabaseName("ix_application_images_application_id");
    }
}
