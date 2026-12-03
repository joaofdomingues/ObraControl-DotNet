using System.Security.Claims; using System.Text.Json; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore; using ObraControl.Api.Contracts; using ObraControl.Api.Data; using ObraControl.Api.Models; using ObraControl.Api.Services;
namespace ObraControl.Api.Controllers;
[ApiController, Route("api/invoices"), Authorize]
public sealed class InvoicesController(AppDbContext db, InvoiceValidator validator, AuditService audit) : ControllerBase
{
 int UserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var id)?id:0; string Email => User.FindFirstValue(ClaimTypes.Email)??"unknown";
 [HttpGet] public async Task<IActionResult> List([FromQuery] InvoiceStatus? status) { var q=db.Invoices.Include(x=>x.Project).AsNoTracking().AsQueryable(); if(status.HasValue) q=q.Where(x=>x.Status==status); return Ok(await q.OrderByDescending(x=>x.CreatedAtUtc).Select(x=>ToDto(x)).ToListAsync()); }
 [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id) { var x=await db.Invoices.Include(i=>i.Project).AsNoTracking().FirstOrDefaultAsync(i=>i.Id==id); return x is null?NotFound():Ok(ToDto(x)); }
 [HttpPost, Authorize(Roles=Roles.Operator+","+Roles.Reviewer)] public async Task<IActionResult> Create(InvoiceCreateRequest r)
 {
  if(!await db.Projects.AnyAsync(p=>p.Id==r.ProjectId)) return BadRequest(new { message="Unknown project." });
  var reasons=validator.Validate(r).ToList();
  if(await db.Invoices.AnyAsync(i=>i.SupplierTaxId==r.SupplierTaxId && i.Number==r.Number)) reasons.Add("Duplicate supplier invoice number.");
  var inv=new Invoice { Number=r.Number.Trim(), SupplierTaxId=r.SupplierTaxId, SupplierName=r.SupplierName.Trim(), InvoiceDate=r.InvoiceDate, ProjectId=r.ProjectId, Category=r.Category.Trim(), NetAmount=r.NetAmount, VatRate=r.VatRate, VatAmount=r.VatAmount, Total=r.Total, Status=reasons.Count==0?InvoiceStatus.Validated:InvoiceStatus.InReview, ValidationReasonsJson=JsonSerializer.Serialize(reasons), SubmittedById=UserId, ContentHash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes($"{r.SupplierTaxId}|{r.Number}|{r.Total}"))) };
  db.Invoices.Add(inv); await db.SaveChangesAsync(); await audit.RecordAsync(UserId,Email,"invoice_submitted",inv.Id,$"status={inv.Status}; reasons={reasons.Count}"); await db.Entry(inv).Reference(x=>x.Project).LoadAsync(); return CreatedAtAction(nameof(Get),new{id=inv.Id},ToDto(inv));
 }
 [HttpPost("{id:int}/decision"), Authorize(Roles=Roles.Reviewer)] public async Task<IActionResult> Decide(int id, InvoiceDecisionRequest r)
 {
  var inv=await db.Invoices.FindAsync(id); if(inv is null)return NotFound(); if(inv.Status is InvoiceStatus.Approved or InvoiceStatus.Rejected)return Conflict(new{message="Invoice already reviewed."});
  inv.Status=r.Approve?InvoiceStatus.Approved:InvoiceStatus.Rejected; inv.ReviewedById=UserId; inv.ReviewNote=string.IsNullOrWhiteSpace(r.Note)?null:r.Note.Trim(); await db.SaveChangesAsync(); await audit.RecordAsync(UserId,Email,r.Approve?"invoice_approved":"invoice_rejected",id,inv.ReviewNote); return NoContent();
 }
 static InvoiceDto ToDto(Invoice x) => new(x.Id,x.Number,x.SupplierTaxId,x.SupplierName,x.InvoiceDate,x.Project?.Name??"",x.Category,x.NetAmount,x.VatRate,x.VatAmount,x.Total,x.Status,JsonSerializer.Deserialize<string[]>(x.ValidationReasonsJson)??[],x.CreatedAtUtc,x.ReviewNote);
}
