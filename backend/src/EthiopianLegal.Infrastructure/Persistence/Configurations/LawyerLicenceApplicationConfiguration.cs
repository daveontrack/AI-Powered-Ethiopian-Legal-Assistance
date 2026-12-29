using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Domain.ValueObjects;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="LawyerLicenceApplication"/> to <c>legal.lawyer_licence_applications</c>.
/// </summary>
public sealed class LawyerLicenceApplicationConfiguration : IEntityTypeConfiguration<LawyerLicenceApplication>
{
    public void Configure(EntityTypeBuilder<LawyerLicenceApplication> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("lawyer_licence_applications", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(application => application.Id);

        builder.Property(application => application.FullName)
            .HasConversion(name => name.Value, value => PersonName.Create(value))
            .HasMaxLength(PersonName.MaxLength)
            .IsRequired();

        builder.Property(application => application.Email)
            .HasConversion(email => email.Value, value => EmailAddress.Create(value))
            .HasMaxLength(EmailAddress.MaxLength)
            .IsRequired();

        builder.Property(application => application.PhoneNumber).HasMaxLength(32).IsRequired();
        builder.Property(application => application.LicenceNumber).HasMaxLength(64).IsRequired();
        builder.Property(application => application.LicenceType).HasMaxLength(100).IsRequired();
        builder.Property(application => application.ExpiryDate).HasColumnType("date");

        builder.Property(application => application.Status)
            .HasConversion(
                value => EnumText.ToStorage(value),
                text => EnumText.Parse<LawyerVerificationStatus>(text))
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(application => application.ReviewNotes).HasMaxLength(2000);

        builder.HasIndex(application => application.LicenceNumber).IsUnique();
        builder.HasIndex(application => new { application.Status, application.SubmittedAt });
        builder.HasIndex(application => application.ReviewerProfileId);

        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(application => application.ReviewerProfileId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
