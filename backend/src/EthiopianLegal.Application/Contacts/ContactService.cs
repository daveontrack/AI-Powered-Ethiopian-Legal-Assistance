using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Application.Contacts;

public sealed class ContactService(ICurrentUser currentUser, IContactRepository repo, IAuditWriter audit)
{
    private Guid RequireOwner() => currentUser.UserId ?? throw new DomainException("No user id.");
    public async Task<Contact> CreateAsync(string name, ContactType type, ContactCategory category, string? email, string? phone, string? organization, string? notes, CancellationToken ct = default)
    {
        var ownerId = RequireOwner();
        var contact = Contact.Create(ownerId, name, type, category);
        contact.UpdateDetails(name, type, category, email, phone, organization, notes);
        await repo.AddAsync(contact, ct);
        await repo.SaveChangesAsync(ct);
        await audit.RecordAsync("contact.created", "contact", contact.Id.ToString(), currentUser.UserId, null, ct);
        return contact;
    }
    public async Task<IReadOnlyList<Contact>> ListAsync(CancellationToken ct = default) => await repo.ListByOwnerAsync(RequireOwner(), ct);
    public async Task<Contact> GetAsync(Guid id, CancellationToken ct = default)
    {
        var contact = await repo.FindAsync(id, ct) ?? throw new NotFoundException("Contact", id);
        if (contact.OwnerId != RequireOwner()) throw new NotFoundException("Contact", id);
        return contact;
    }
    public async Task UpdateAsync(Guid id, string? name, ContactType? type, ContactCategory? category, string? email, string? phone, string? organization, string? notes, CancellationToken ct = default)
    {
        var contact = await GetAsync(id, ct);
        contact.UpdateDetails(name, type, category, email, phone, organization, notes);
        await repo.SaveChangesAsync(ct);
    }
    public async Task AddNoteAsync(Guid id, string text, CancellationToken ct = default)
    {
        var contact = await GetAsync(id, ct);
        contact.AddNote(text, RequireOwner());
        await repo.SaveChangesAsync(ct);
    }
}
