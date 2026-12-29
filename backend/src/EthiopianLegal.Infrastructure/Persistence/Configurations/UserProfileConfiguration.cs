using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Domain.ValueObjects;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="UserProfile"/> to <c>legal.user_profiles</c>.
/// </summary>
public sealed class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("user_profiles", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(profile => profile.Id);
        builder.Property(profile => profile.Id).ValueGeneratedNever();

        builder.Property(profile => profile.DisplayName)
            .HasConversion(name => name.Value, value => PersonName.Create(value))
            .HasMaxLength(PersonName.MaxLength)
            .IsRequired();

        builder.Property(profile => profile.Email)
            .HasConversion(email => email.Value, value => EmailAddress.Create(value))
            .HasMaxLength(EmailAddress.MaxLength)
            .IsRequired();

        builder.Property(profile => profile.PhoneNumber).HasMaxLength(32);

        builder.Property(profile => profile.Role)
            .HasConversion(value => EnumText.ToStorage(value), text => EnumText.Parse<UserRole>(text))
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(profile => profile.Status)
            .HasConversion(value => EnumText.ToStorage(value), text => EnumText.Parse<UserAccountStatus>(text))
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(profile => profile.SuspensionReason).HasMaxLength(500);

        builder.HasIndex(profile => profile.Email).IsUnique();
        builder.HasIndex(profile => profile.Status);

        builder.HasMany(profile => profile.LicenceApplications)
            .WithOne(application => application.Applicant)
            .HasForeignKey(application => application.ApplicantProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(profile => profile.Cases)
            .WithOne(legalCase => legalCase.Owner)
            .HasForeignKey(legalCase => legalCase.OwnerProfileId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
