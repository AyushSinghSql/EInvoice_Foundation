using FinAxis.EInvoice.Application.DTOs; using FinAxis.EInvoice.Domain.Entities; using FinAxis.EInvoice.Infrastructure.Persistence; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore;
namespace FinAxis.EInvoice.API.Controllers;
[ApiController,Route("api/asp-providers")]
public sealed class AspProvidersController(EInvoiceDbContext db):ControllerBase
{
 [HttpGet] public async Task<IActionResult> Get([FromQuery]int page=1,[FromQuery]int pageSize=50,[FromQuery]string? search=null){
        page=Math.Max(1,page);pageSize=Math.Clamp(pageSize,1,200);
        var q=db.AspProviders.AsNoTracking();
        if(!string.IsNullOrWhiteSpace(search))q=q.Where(x=>x.AspCode.Contains(search)||x.AspName.Contains(search));
        var total=await q.CountAsync();
        
        return Ok(new{page,pageSize,total,items=await q.OrderBy(x=>x.AspName).Skip((page-1)*pageSize).Take(pageSize).ToListAsync()});}
 [HttpGet("{id:long}")] public async Task<IActionResult> GetById(long id)=>await db.AspProviders.AsNoTracking().FirstOrDefaultAsync(x=>x.AspId==id) is{} x?Ok(x):NotFound();
 [HttpPost] public async Task<IActionResult> Create(AspProviderRequest r){if(await db.AspProviders.AnyAsync(x=>x.AspCode==r.AspCode))return Conflict("ASP code already exists.");var x=new AspProvider{AspCode=r.AspCode, AspName=r.AspName,ApiBaseUrl=r.ApiBaseUrl,DocumentationUrl=r.DocumentationUrl,SupportsOutgoing=r.SupportsOutgoing,SupportsIncoming=r.SupportsIncoming,SupportsCreditNotes=r.SupportsCreditNotes,SupportsWebhooks=r.SupportsWebhooks,IsAccredited=r.IsAccredited,AccreditationStatus=r.AccreditationStatus,IsActive=r.IsActive,CreatedAt=DateTime.UtcNow};db.AspProviders.Add(x);await db.SaveChangesAsync();return CreatedAtAction(nameof(GetById),new{id=x.AspId},x);}
 [HttpPut("{id:long}")] public async Task<IActionResult> Update(long id,AspProviderRequest r){var x=await db.AspProviders.FindAsync(id);if(x is null)return NotFound();if(await db.AspProviders.AnyAsync(y=>y.AspId!=id&&y.AspCode==r.AspCode))return Conflict("ASP code already exists.");x.AspCode=r.AspCode;x.AspName=r.AspName;x.ApiBaseUrl=r.ApiBaseUrl;x.DocumentationUrl=r.DocumentationUrl;x.SupportsOutgoing=r.SupportsOutgoing;x.SupportsIncoming=r.SupportsIncoming;x.SupportsCreditNotes=r.SupportsCreditNotes;x.SupportsWebhooks=r.SupportsWebhooks;x.IsAccredited=r.IsAccredited;x.AccreditationStatus=r.AccreditationStatus;x.IsActive=r.IsActive;await db.SaveChangesAsync();return NoContent();}
 [HttpDelete("{id:long}")] public async Task<IActionResult> Delete(long id){var x=await db.AspProviders.FindAsync(id);if(x is null)return NotFound();if(await db.AspEntityConfigs.AnyAsync(c=>c.AspId==id))return Conflict("ASP provider is referenced. Deactivate it instead.");db.AspProviders.Remove(x);await db.SaveChangesAsync();return NoContent();}
}
