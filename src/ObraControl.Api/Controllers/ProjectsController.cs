using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore; using ObraControl.Api.Data;
namespace ObraControl.Api.Controllers;
[ApiController, Route("api/projects"), Authorize]
public sealed class ProjectsController(AppDbContext db) : ControllerBase
{ [HttpGet] public async Task<IActionResult> Get() => Ok(await db.Projects.AsNoTracking().OrderBy(x=>x.Name).Select(x=>new { x.Id,x.Name,x.Code,x.Budget }).ToListAsync()); }
