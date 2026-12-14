using System.Security.Claims;
namespace FinAxis.EInvoice.API.Infrastructure;
public interface IClaimsTenantContext { Guid TenantId {get;} }
public sealed class ClaimsTenantContext(IHttpContextAccessor accessor) : IClaimsTenantContext
{
    public Guid TenantId
    {
        get
        {
            var value = accessor.HttpContext?.User.FindFirstValue("tenant_id");
            if (!Guid.TryParse(value, out var tenantId)) throw new UnauthorizedAccessException("Authenticated user is missing a valid tenant_id claim.");
            return tenantId;
        }
    }
}
