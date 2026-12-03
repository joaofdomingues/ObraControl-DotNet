using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore; using ObraControl.Api.Contracts; using ObraControl.Api.Data; using ObraControl.Api.Models;
namespace ObraControl.Api.Controllers;
[ApiController, Route("api/dashboard"), Authorize]
public sealed class DashboardController(AppDbContext db) : ControllerBase
{
 [HttpGet] public async Task<ActionResult<DashboardDto>> Get()
 {
  var projects=await db.Projects.AsNoTracking().Select(p=>new { p.Id,p.Name,p.Budget,Spent=p.Invoices.Where(i=>i.Status==InvoiceStatus.Validated||i.Status==InvoiceStatus.Approved).Sum(i=>(decimal?)i.Total)??0m,Pending=p.Invoices.Count(i=>i.Status==InvoiceStatus.InReview) }).ToListAsync();
  var rows=projects.Select(p=>new DashboardProjectDto(p.Id,p.Name,p.Budget,p.Spent,p.Budget==0?0:Math.Round(p.Spent/p.Budget*100,1),p.Pending)).ToList();
  return new DashboardDto(rows,await db.Invoices.CountAsync(i=>i.Status==InvoiceStatus.InReview),await db.Invoices.CountAsync(i=>i.Status==InvoiceStatus.Approved),await db.Invoices.CountAsync(i=>i.Status==InvoiceStatus.Rejected));
 }
}
