using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Domain.ValueObjects;

namespace EthiopianLegal.Domain.Entities;

public sealed class Contact : Entity
{
    private Contact() { }
    private Contact(Guid ownerId, string name, ContactType type)
    {
        OwnerId = ownerId;
        Name = name;
        ContactType = type;
    }
    public Guid OwnerId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public ContactType ContactType { get; private set; }
    public ContactCategory Category { get; private set; } = ContactCategory.Individual;
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? Organization { get; private set; }
    public string? Notes { get; private set; }
    public List<ContactNote> ContactNotes { get; private set; } = [];

    public static Contact Create(Guid ownerId, string name, ContactType type, ContactCategory category = ContactCategory.Individual)
    {
        if (ownerId == Guid.Empty) throw new DomainException("A contact needs an owner.");
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("A contact name is required.");
        var contact = new Contact(ownerId, name.Trim(), type);
        contact.Category = category;
        return contact;
    }
    public void UpdateDetails(string? name, ContactType? type, ContactCategory? category, string? email, string? phone, string? organization, string? notes)
    {
        if (name is not null)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new DomainException("A contact name is required.");
            Name = name.Trim();
        }
        if (type is not null) ContactType = type.Value;
        if (category is not null) Category = category.Value;
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
        Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        Organization = string.IsNullOrWhiteSpace(organization) ? null : organization.Trim();
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
    }
    public void AddNote(string text, Guid actorId)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new DomainException("A note is required.");
        ContactNotes.Add(new ContactNote { ContactId = Id, Text = text.Trim(), CreatedBy = actorId, CreatedAt = DateTimeOffset.UtcNow });
    }
}
