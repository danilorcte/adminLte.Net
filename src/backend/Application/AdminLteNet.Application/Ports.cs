using AdminLteNet.Domain;

namespace AdminLteNet.Application;

public interface ITenantContextAccessor
{
    Guid TenantId { get; }
    bool IsRootUser { get; }
    Guid UserId { get; }
}

public interface IUserRepository
{
    Task<SystemUser?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task<SystemUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}

public interface INotificationRepository
{
    Task AddAsync(Notification notification, CancellationToken cancellationToken);
    Task<IReadOnlyList<Notification>> GetInboxAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken);
    Task DeleteAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken);
}

public interface IEmailSender
{
    Task SendAsync(Guid tenantId, string to, string subject, string htmlBody, CancellationToken cancellationToken);
}

public interface IFileStorageProvider
{
    string Name { get; }
    Task<string> SaveAsync(Stream content, string sha256Hash, string contentType, CancellationToken cancellationToken);
}

public interface IFileStorageFactory
{
    IFileStorageProvider Resolve(string provider);
}

public sealed class NotificationService(INotificationRepository repository)
{
    public async Task NotifyAsync(Guid tenantId, IEnumerable<Guid> recipients, string title, string message, Guid actorId, CancellationToken cancellationToken)
    {
        foreach (var recipient in recipients.Distinct())
        {
            await repository.AddAsync(new Notification
            {
                TenantId = tenantId,
                RecipientUserId = recipient,
                Title = title,
                Message = message,
                CreatedAtUtc = DateTimeOffset.UtcNow,
                CreatedByUserId = actorId
            }, cancellationToken);
        }
    }
}
