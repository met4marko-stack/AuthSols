using AuthModule.Data;
using AuthModule.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;

namespace AuthModule.Services;

public interface ITenantService
{
    Task<TenantConection> GetByIdAsync(Guid tenantId);
}

public class TenantService : ITenantService
{
    private readonly TenantDbContext _context;
    private readonly IMemoryCache _cache;
    private const string CacheKeyPrefix = "tenant_";

    public TenantService(TenantDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<TenantConection> GetByIdAsync(Guid tenantId)
    {
        string cacheKey = $"{CacheKeyPrefix}{tenantId}";

        if (!_cache.TryGetValue(cacheKey, out TenantConection tenant))
        {
            tenant = await _context.Tenants
                .FirstOrDefaultAsync(t => t.Id == tenantId);

            if (tenant != null)
            {
                _cache.Set(cacheKey, tenant, TimeSpan.FromMinutes(30));
            }
        }

        return tenant;
    }
}
