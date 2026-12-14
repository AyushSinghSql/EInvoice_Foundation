using FinAxis.EInvoice.API.Infrastructure; using FinAxis.EInvoice.Application.DTOs; using FinAxis.EInvoice.Domain.Entities; using FinAxis.EInvoice.Infrastructure.Persistence; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore;
namespace FinAxis.EInvoice.API.Controllers;
[ApiController,Route("api/asp-entity-configs")]
public sealed class AspEntityConfigsController(EInvoiceDbContext db,IClaimsTenantContext tenant):ControllerBase
{
 [HttpGet] public async Task<IActionResult> Get([FromQuery]int page=1,[FromQuery]int pageSize=50,[FromQuery]Guid? entityId=null){
        page=Math.Max(1,page);
        pageSize=Math.Clamp(pageSize,1,200);
        var q=db.AspEntityConfigs.AsNoTracking().Where(x=>x.TenantId==tenant.TenantId);
        
        if(entityId.HasValue)q=q.Where(x=>x.EntityId==entityId);
        var total=await q.CountAsync();
        return Ok(new{page,pageSize,total,items=await q.OrderByDescending(x=>x.ConfigId).Skip((page-1)*pageSize).Take(pageSize).ToListAsync()});
    }
 [HttpGet("{id:long}")] public async Task<IActionResult> GetById(long id)=>await db.AspEntityConfigs.AsNoTracking().FirstOrDefaultAsync(x=>x.TenantId==tenant.TenantId&&x.ConfigId==id) is{} x?Ok(x):NotFound();
 [HttpPost] public async Task<IActionResult> Create(AspEntityConfigRequest r){if(!await db.LegalEntities.AnyAsync(x=>x.TenantId==tenant.TenantId&&x.EntityId==r.EntityId))return BadRequest("Invalid legal entity.");if(!await db.AspProviders.AnyAsync(x=>x.AspId==r.AspId&&x.IsActive))return BadRequest("ASP provider is unavailable.");if(await db.AspEntityConfigs.AnyAsync(x=>x.EntityId==r.EntityId))return Conflict("An ASP configuration already exists for this legal entity.");var x=new AspEntityConfig{TenantId=tenant.TenantId,EntityId=r.EntityId,AspId=r.AspId,Environment=r.Environment,CredentialSecretRef=r.CredentialSecretRef,ApiKeySecretRef=r.ApiKeySecretRef,ParticipantId=r.ParticipantId,ParticipantScheme=r.ParticipantScheme,OnboardingStatus=r.OnboardingStatus,IsActive=r.IsActive,CreatedAt=DateTime.UtcNow};db.AspEntityConfigs.Add(x);await db.SaveChangesAsync();return CreatedAtAction(nameof(GetById),new{id=x.ConfigId},x);}
 [HttpPut("{id:long}")] public async Task<IActionResult> Update(long id,AspEntityConfigRequest r){var x=await db.AspEntityConfigs.FirstOrDefaultAsync(x=>x.TenantId==tenant.TenantId&&x.ConfigId==id);if(x is null)return NotFound();if(r.EntityId!=x.EntityId&&await db.AspEntityConfigs.AnyAsync(y=>y.EntityId==r.EntityId))return Conflict("Target entity already has an ASP configuration.");if(!await db.LegalEntities.AnyAsync(e=>e.TenantId==tenant.TenantId&&e.EntityId==r.EntityId))return BadRequest("Invalid legal entity.");if(!await db.AspProviders.AnyAsync(a=>a.AspId==r.AspId&&a.IsActive))return BadRequest("ASP provider is unavailable.");x.EntityId=r.EntityId;x.AspId=r.AspId;x.Environment=r.Environment;x.CredentialSecretRef=r.CredentialSecretRef;x.ApiKeySecretRef=r.ApiKeySecretRef;x.ParticipantId=r.ParticipantId;x.ParticipantScheme=r.ParticipantScheme;x.OnboardingStatus=r.OnboardingStatus;x.IsActive=r.IsActive;x.ModifiedAt=DateTime.UtcNow;await db.SaveChangesAsync();return NoContent();}
 [HttpDelete("{id:long}")] public async Task<IActionResult> Delete(long id){var x=await db.AspEntityConfigs.FirstOrDefaultAsync(x=>x.TenantId==tenant.TenantId&&x.ConfigId==id);if(x is null)return NotFound();db.AspEntityConfigs.Remove(x);await db.SaveChangesAsync();return NoContent();}
}
