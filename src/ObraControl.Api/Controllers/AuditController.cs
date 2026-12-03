using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore; using ObraControl.Api.Data; using ObraControl.Api.Models;
namespace ObraControl.Api.Controllers;
[ApiController, Route("api/audit"), Authorize(Roles=Roles.Reviewer+","+Roles.Director)]
public sealed class AuditController(AppDbContext db) : ControllerBase
{ [HttpGet] public async Task<IActionResult> Get() => Ok(await db.AuditEvents.AsNoTracking().OrderByDescending(x=>x.TimestampUtc).Take(100).ToListAsync()); }
