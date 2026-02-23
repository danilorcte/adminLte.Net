using AdminLteNet.Application;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace AdminLteNet.Infrastructure;

public static class InfrastructureSetup
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ITenantContextAccessor, HttpTenantContextAccessor>();
        services.AddSingleton<IFileStorageFactory, FileStorageFactory>();
        services.AddSingleton<IFileStorageProvider, LocalFileStorageProvider>();
        services.AddSingleton<IFileStorageProvider, AzureBlobFileStorageProvider>();
        services.AddSingleton<IFileStorageProvider, AwsS3FileStorageProvider>();
        services.AddSingleton<IEmailSender, SmtpEmailSender>();

        return services;
    }

    public static IApplicationBuilder UseTenantResolution(this IApplicationBuilder app)
        => app.UseMiddleware<TenantResolutionMiddleware>();
}

public sealed class TenantResolutionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue("X-Tenant-Id", out var tenantHeader)
            && !context.Request.Query.TryGetValue("tenantId", out tenantHeader))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsync("Tenant ausente.");
            return;
        }

        context.Items["TenantId"] = Guid.TryParse(tenantHeader, out var tenantId) ? tenantId : Guid.Empty;
        await next(context);
    }
}

public sealed class HttpTenantContextAccessor(IHttpContextAccessor httpContextAccessor) : ITenantContextAccessor
{
    private HttpContext Context => httpContextAccessor.HttpContext ?? throw new InvalidOperationException("HttpContext indisponível");

    public Guid TenantId => Context.Items.TryGetValue("TenantId", out var value) && value is Guid id ? id : Guid.Empty;
    public bool IsRootUser => Context.User.IsInRole("Root");
    public Guid UserId => Guid.TryParse(Context.User.FindFirst("sub")?.Value, out var userId) ? userId : Guid.Empty;
}

public sealed class FileStorageFactory(IEnumerable<IFileStorageProvider> providers) : IFileStorageFactory
{
    public IFileStorageProvider Resolve(string provider)
        => providers.FirstOrDefault(x => x.Name.Equals(provider, StringComparison.OrdinalIgnoreCase))
           ?? throw new InvalidOperationException($"Storage provider '{provider}' não encontrado");
}

public sealed class LocalFileStorageProvider : IFileStorageProvider
{
    public string Name => "local";
    public Task<string> SaveAsync(Stream content, string sha256Hash, string contentType, CancellationToken cancellationToken)
    {
        // Implementar escrita em disco ou blob compatível com hash.
        return Task.FromResult($"local/{sha256Hash}");
    }
}

public sealed class AzureBlobFileStorageProvider : IFileStorageProvider
{
    public string Name => "azure";
    public Task<string> SaveAsync(Stream content, string sha256Hash, string contentType, CancellationToken cancellationToken)
        => Task.FromResult($"azure/{sha256Hash}");
}

public sealed class AwsS3FileStorageProvider : IFileStorageProvider
{
    public string Name => "aws";
    public Task<string> SaveAsync(Stream content, string sha256Hash, string contentType, CancellationToken cancellationToken)
        => Task.FromResult($"aws/{sha256Hash}");
}

public sealed class SmtpEmailSender : IEmailSender
{
    public Task SendAsync(Guid tenantId, string to, string subject, string htmlBody, CancellationToken cancellationToken)
    {
        // Resolver SMTP por tenant e enviar via MailKit/SMTP client.
        return Task.CompletedTask;
    }
}
