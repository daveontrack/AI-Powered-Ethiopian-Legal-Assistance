using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

public sealed class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("tasks", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(4000);
        builder.Property(x => x.Priority).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<TaskPriority>(t)).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Status).HasConversion(v => EnumText.ToStorage<EthiopianLegal.Domain.Enums.TaskStatus>(v), t => EnumText.Parse<EthiopianLegal.Domain.Enums.TaskStatus>(t)).HasMaxLength(32).IsRequired();
        builder.HasOne<LegalCase>().WithMany().HasForeignKey(x => x.CaseId).OnDelete(DeleteBehavior.SetNull);
        builder.HasIndex(x => x.OwnerId);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.DueAt);
    }
}

public sealed class TaskAssignmentConfiguration : IEntityTypeConfiguration<TaskAssignment>
{
    public void Configure(EntityTypeBuilder<TaskAssignment> builder)
    {
        builder.ToTable("task_assignments", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.TaskItem).WithMany(x => x.Assignments).HasForeignKey(x => x.TaskItemId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.TaskItemId, x.UserId }).IsUnique();
    }
}

public sealed class TaskActivityConfiguration : IEntityTypeConfiguration<TaskActivity>
{
    public void Configure(EntityTypeBuilder<TaskActivity> builder)
    {
        builder.ToTable("task_activities", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Action).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Details).HasMaxLength(4000);
        builder.HasOne(x => x.TaskItem).WithMany(x => x.Activities).HasForeignKey(x => x.TaskItemId).OnDelete(DeleteBehavior.Cascade);
    }
}
