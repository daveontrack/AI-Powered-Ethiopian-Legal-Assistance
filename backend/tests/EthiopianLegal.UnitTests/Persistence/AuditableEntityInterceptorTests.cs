using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Infrastructure.Persistence;
using EthiopianLegal.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace EthiopianLegal.UnitTests.Persistence;

public sealed class AuditableEntityInterceptorTests
{
    [Fact]
    public async Task Save_SetsCreatedAndUpdatedTimestamps()
    {
        var clock = new FakeClock(new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero));
        await using var context = CreateContext(clock);

        var entry = new AuditEntry { Action = "case.create" };
        context.AuditEntries.Add(entry);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        Assert.Equal(clock.UtcNow, entry.CreatedAt);
        Assert.Equal(clock.UtcNow, entry.UpdatedAt);
    }

    [Fact]
    public async Task Update_ChangesUpdatedAtButKeepsCreatedAt()
    {
        var clock = new FakeClock(new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero));
        await using var context = CreateContext(clock);

        var entry = new AuditEntry { Action = "case.create" };
        context.AuditEntries.Add(entry);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        var createdAt = entry.CreatedAt;

        clock.UtcNow = createdAt.AddHours(2);
        entry.Action = "case.update";
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        Assert.Equal(createdAt, entry.CreatedAt);
        Assert.Equal(clock.UtcNow, entry.UpdatedAt);
    }

    private static LegalAssistanceDbContext CreateContext(IClock clock)
    {
        var options = new DbContextOptionsBuilder<LegalAssistanceDbContext>()
            .UseInMemoryDatabase($"audit-{Guid.NewGuid():N}")
            .AddInterceptors(new AuditableEntityInterceptor(clock))
            .Options;

        return new LegalAssistanceDbContext(options);
    }

    private sealed class FakeClock(DateTimeOffset utcNow) : IClock
    {
        public DateTimeOffset UtcNow { get; set; } = utcNow;
    }
}
