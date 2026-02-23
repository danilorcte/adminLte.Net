using AdminLteNet.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminLteNet.Api;

[ApiController]
[Route("api/system")]
public sealed class SystemController : ControllerBase
{
    [HttpGet("health")]
    [AllowAnonymous]
    public IActionResult Health() => Ok(new { status = "ok", utc = DateTimeOffset.UtcNow });

    [HttpGet("tenants")]
    [Authorize(Policy = "RootOnly")]
    public IActionResult GetTenants() => Ok(new[] { "tenant-a", "tenant-b" });
}

[ApiController]
[Route("api/notifications")]
[Authorize]
public sealed class NotificationsController(NotificationService service, ITenantContextAccessor tenantContext) : ControllerBase
{
    [HttpPost("broadcast")]
    public async Task<IActionResult> Broadcast([FromBody] BroadcastRequest request, CancellationToken cancellationToken)
    {
        await service.NotifyAsync(tenantContext.TenantId, request.UserIds, request.Title, request.Message, tenantContext.UserId, cancellationToken);
        return Accepted();
    }

    [HttpPatch("{id:guid}/read")]
    public IActionResult MarkRead(Guid id)
    {
        return Ok(new { id, read = true });
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        return NoContent();
    }
}

public sealed record BroadcastRequest(string Title, string Message, IReadOnlyCollection<Guid> UserIds);
