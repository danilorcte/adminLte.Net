namespace AdminLteNet.SharedKernel;

public interface ITenantScoped
{
    Guid TenantId { get; }
}

public interface IAuditableEntity
{
    DateTimeOffset CreatedAtUtc { get; }
    Guid CreatedByUserId { get; }
    DateTimeOffset? LastUpdatedAtUtc { get; }
    Guid? LastUpdatedByUserId { get; }
}
