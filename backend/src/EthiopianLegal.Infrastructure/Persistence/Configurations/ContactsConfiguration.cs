using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

public sealed class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.ToTable("contacts", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.ContactType).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<ContactType>(t)).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Category).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<ContactCategory>(t)).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(256);
        builder.Property(x => x.Phone).HasMaxLength(32);
        builder.Property(x => x.Organization).HasMaxLength(200);
        builder.Property(x => x.Notes).HasMaxLength(4000);
        builder.HasIndex(x => x.OwnerId);
        builder.HasIndex(x => x.ContactType);
        builder.HasIndex(x => new { x.OwnerId, x.Email }).IsUnique().HasFilter("\"Email\" IS NOT NULL");
    }
}

public sealed class ContactNoteConfiguration : IEntityTypeConfiguration<ContactNote>
{
    public void Configure(EntityTypeBuilder<ContactNote> builder)
    {
        builder.ToTable("contact_notes", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Text).HasMaxLength(4000).IsRequired();
        builder.HasOne(x => x.Contact).WithMany(x => x.ContactNotes).HasForeignKey(x => x.ContactId).OnDelete(DeleteBehavior.Cascade);
    }
}
