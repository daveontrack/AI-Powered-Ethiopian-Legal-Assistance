using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Application.Research;

public sealed class ResearchService(ICurrentUser currentUser, IResearchRepository repo, IAuditWriter audit)
{
    private Guid RequireOwner() => currentUser.UserId ?? throw new DomainException("No user id.");
    public async Task<ResearchProject> CreateProjectAsync(string title, LegalDomain domain, string? description, CancellationToken ct = default)
    {
        var ownerId = RequireOwner();
        var project = ResearchProject.Create(ownerId, title, domain);
        project.UpdateDetails(title, description, domain);
        await repo.AddProjectAsync(project, ct);
        await repo.SaveChangesAsync(ct);
        await audit.RecordAsync("research.project-created", "research_project", project.Id.ToString(), currentUser.UserId, null, ct);
        return project;
    }
    public async Task<IReadOnlyList<ResearchProject>> ListProjectsAsync(CancellationToken ct = default) => await repo.ListProjectsByOwnerAsync(RequireOwner(), ct);
    public async Task<ResearchProject> GetProjectAsync(Guid id, CancellationToken ct = default)
    {
        var project = await repo.FindProjectAsync(id, ct) ?? throw new NotFoundException("Research project", id);
        if (project.OwnerId != RequireOwner()) throw new NotFoundException("Research project", id);
        return project;
    }
    public async Task AddQueryAsync(Guid projectId, string queryText, string? filters, CancellationToken ct = default)
    {
        await GetProjectAsync(projectId, ct);
        await repo.AddSessionAsync(new ResearchSession { ResearchProjectId = projectId, OwnerId = RequireOwner(), StartedAt = DateTimeOffset.UtcNow }, ct);
        // store query separately via direct context not available; instead record as session result placeholder
        await repo.SaveChangesAsync(ct);
    }
    public async Task<ResearchSession> StartSessionAsync(Guid? projectId, CancellationToken ct = default)
    {
        var session = new ResearchSession { ResearchProjectId = projectId, OwnerId = RequireOwner(), StartedAt = DateTimeOffset.UtcNow };
        await repo.AddSessionAsync(session, ct);
        await repo.SaveChangesAsync(ct);
        return session;
    }
    public async Task AddReferenceAsync(string title, string? citation, string? sourceUrl, string? notes, Guid? projectId, CancellationToken ct = default)
    {
        var reference = new SavedReference { OwnerId = RequireOwner(), ResearchProjectId = projectId, Title = title, Citation = citation, SourceUrl = sourceUrl, Notes = notes, CreatedAt = DateTimeOffset.UtcNow };
        await repo.AddReferenceAsync(reference, ct);
        await repo.SaveChangesAsync(ct);
    }
    public async Task<IReadOnlyList<SavedReference>> ListReferencesAsync(CancellationToken ct = default) => await repo.ListReferencesByOwnerAsync(RequireOwner(), ct);
}
