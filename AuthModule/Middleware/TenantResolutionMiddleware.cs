using System.Text.Json;
using AuthModule.Services;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AuthModule.Middleware;

public class TenantResolutionMiddleware
{
    private static readonly string[] TenantClaimAliases = ["tenantId", "tenant", "tenant_id", "tid"];

    private readonly RequestDelegate _next;

    public TenantResolutionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext httpContext,
        ITenantService tenantService,
        ITenantConnectionAccessor tenantConnectionAccessor)
    {
        // 1. Saltamos la resolución para rutas de documentación
        if (ShouldSkipTenantResolution(httpContext.Request.Path))
        {
            await _next(httpContext);
            return;
        }

        tenantConnectionAccessor.Clear();

        // 2. Intentar obtener tenantId de claims (si el usuario ya está autenticado)
        string rawTenantId = GetTenantIdFromClaims(httpContext);
        
        // 4. Intentar obtenerlo del Body (Especialmente para el Login)
        if (string.IsNullOrWhiteSpace(rawTenantId))
        {
            rawTenantId = await GetTenantIdFromBody(httpContext);
        }

        // 5. Validación: Si no hay TenantId, detenemos la petición
        if (string.IsNullOrWhiteSpace(rawTenantId))
        {
            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            await httpContext.Response.WriteAsJsonAsync(new { message = "Es obligatorio enviar un 'tenantId' para acceder a este recurso." });
            return;
        }

        if (!Guid.TryParse(rawTenantId, out var tenantId))
        {
            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            await httpContext.Response.WriteAsJsonAsync(new { message = "El tenantId enviado no es válido." });
            return;
        }

        // 6. Buscamos el Tenant (El servicio se encarga de mirar RAM/Cache primero)
        var tenantCatalog = await tenantService.GetByIdAsync(tenantId);
        if (tenantCatalog is null)
        {
            httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
            await httpContext.Response.WriteAsJsonAsync(new { message = "No se encontró un tenant para el ID enviado." });
            return;
        }

        // 7. Guardamos en el Accessor para que toda la APP sepa qué base de datos usar
        tenantConnectionAccessor.SetTenant(tenantCatalog.Id, tenantCatalog.Index, tenantCatalog.DataBaseName);

        await _next(httpContext);
    }

    private static string GetTenantIdFromClaims(HttpContext httpContext)
    {
        if (httpContext.User?.Identity?.IsAuthenticated != true)
            return null;

        var tenantClaim = httpContext.User.Claims.FirstOrDefault(claim =>
            TenantClaimAliases.Any(alias =>
                string.Equals(claim.Type, alias, StringComparison.OrdinalIgnoreCase) ||
                claim.Type.EndsWith($"/{alias}", StringComparison.OrdinalIgnoreCase)));

        return tenantClaim?.Value;
    }

    private async Task<string> GetTenantIdFromBody(HttpContext httpContext)
    {
        if (httpContext.Request.ContentType?.Contains("application/json", StringComparison.OrdinalIgnoreCase) != true)
            return null;

        httpContext.Request.EnableBuffering();

        try
        {
            using var reader = new StreamReader(
                   httpContext.Request.Body,
                   encoding: System.Text.Encoding.UTF8,
                   detectEncodingFromByteOrderMarks: false,
                   leaveOpen: true);

            var body = await reader.ReadToEndAsync();
            httpContext.Request.Body.Position = 0; 

            if (string.IsNullOrWhiteSpace(body)) return null;

            using var jsonDoc = JsonDocument.Parse(body);
            if (jsonDoc.RootElement.TryGetProperty("tenantId", out var tenantIdProp))
            {
                return tenantIdProp.GetString();
            }
        }
        catch
        {
            if (httpContext.Request.Body.CanSeek)
                httpContext.Request.Body.Position = 0;
        }

        return null;
    }

    private static bool ShouldSkipTenantResolution(PathString path)
    {
        return path.StartsWithSegments("/swagger")
            || path.StartsWithSegments("/openapi");
    }
}
