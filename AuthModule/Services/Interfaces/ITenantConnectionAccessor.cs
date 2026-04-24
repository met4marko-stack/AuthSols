namespace AuthModule.Services;

public interface ITenantConnectionAccessor
{
    Guid? TenantId { get; }
    string DataBaseName { get; }
    string TenantIndex { get; }
    bool HasTenant { get; }
    void SetTenant(Guid tenantId, string tenantIndex, string dataBaseName);
    void Clear();
}
