using AdminLteNet.SharedKernel;

namespace AdminLteNet.Domain;

public enum UserRole
{
    Root = 0,
    TenantAdmin = 1,
    TenantSupervisor = 2,
    TenantUser = 3
}

public sealed record Permission(string Value);

public sealed class Company
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; init; }
    public required string Plan { get; set; }
    public required string MainSettingsJson { get; set; }
    public required ICollection<PaymentHistoryItem> PaymentHistory { get; init; } = new List<PaymentHistoryItem>();
    public required SmtpConfiguration SmtpConfiguration { get; set; }
}

public sealed class PaymentHistoryItem
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTimeOffset PaidAtUtc { get; init; }
    public decimal Amount { get; init; }
    public required string Currency { get; init; }
    public required string Notes { get; init; }
}

public sealed class SmtpConfiguration : ITenantScoped
{
    public Guid TenantId { get; init; }
    public required string Host { get; init; }
    public int Port { get; init; }
    public bool UseSsl { get; init; }
    public required string Username { get; init; }
    public required string EncryptedPassword { get; init; }
    public required string SenderEmail { get; init; }
    public required string SenderName { get; init; }
}

public sealed class SystemUser : ITenantScoped
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid TenantId { get; init; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public bool CanChangePermissions { get; set; }
    public required ICollection<Permission> Permissions { get; init; } = new List<Permission>();
}

public sealed class Notification : ITenantScoped, IAuditableEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid TenantId { get; init; }
    public required Guid RecipientUserId { get; init; }
    public required string Title { get; init; }
    public required string Message { get; init; }
    public bool IsRead { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; init; }
    public Guid CreatedByUserId { get; init; }
    public DateTimeOffset? LastUpdatedAtUtc { get; private set; }
    public Guid? LastUpdatedByUserId { get; private set; }

    public void MarkAsRead(Guid byUserId)
    {
        IsRead = true;
        LastUpdatedByUserId = byUserId;
        LastUpdatedAtUtc = DateTimeOffset.UtcNow;
    }
}

public sealed class CatalogItem : ITenantScoped
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid TenantId { get; init; }
    public required string Type { get; init; } // Produto ou Serviço
    public required string Name { get; set; }
    public required string Group { get; set; }
    public decimal Price { get; set; }
}

public sealed class FileDescriptor : ITenantScoped
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid TenantId { get; init; }
    public required string Sha256Hash { get; init; }
    public required string OriginalName { get; init; }
    public required string ContentType { get; init; }
    public long SizeInBytes { get; init; }
    public required string StorageProvider { get; init; }
    public required string StorageKey { get; init; }
}
