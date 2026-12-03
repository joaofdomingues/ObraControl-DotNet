using System.IdentityModel.Tokens.Jwt; using System.Security.Claims; using System.Text; using Microsoft.AspNetCore.Identity; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore; using Microsoft.IdentityModel.Tokens; using ObraControl.Api.Contracts; using ObraControl.Api.Data; using ObraControl.Api.Models; using ObraControl.Api.Services;
namespace ObraControl.Api.Controllers;
[ApiController, Route("api/auth")]
public sealed class AuthController(AppDbContext db, IPasswordHasher<AppUser> hasher, IConfiguration config, AuditService audit) : ControllerBase
{
 [HttpPost("login")] public async Task<ActionResult<LoginResponse>> Login(LoginRequest r)
 {
  var email=r.Email.Trim().ToLowerInvariant(); var u=await db.Users.SingleOrDefaultAsync(x=>x.Email==email && x.Active);
  if(u is null || hasher.VerifyHashedPassword(u,u.PasswordHash,r.Password)!=PasswordVerificationResult.Success) return Unauthorized(new { message="Invalid credentials." });
  var key=config["Jwt:Key"] ?? Environment.GetEnvironmentVariable("Jwt__Key") ?? "LOCAL_DEVELOPMENT_ONLY_CHANGE_THIS_KEY_123456789";
  var claims=new[]{new Claim(ClaimTypes.NameIdentifier,u.Id.ToString()),new Claim(ClaimTypes.Name,u.Name),new Claim(ClaimTypes.Email,u.Email),new Claim(ClaimTypes.Role,u.Role)};
  var token=new JwtSecurityToken(config["Jwt:Issuer"]??"ObraControl",config["Jwt:Audience"]??"ObraControlClients",claims,expires:DateTime.UtcNow.AddHours(8),signingCredentials:new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),SecurityAlgorithms.HmacSha256));
  await audit.RecordAsync(u.Id,u.Email,"login"); return Ok(new LoginResponse(new JwtSecurityTokenHandler().WriteToken(token),u.Name,u.Email,u.Role));
 }
 [Microsoft.AspNetCore.Authorization.Authorize, HttpGet("me")] public IActionResult Me() => Ok(new { name=User.Identity?.Name, email=User.FindFirstValue(ClaimTypes.Email), role=User.FindFirstValue(ClaimTypes.Role) });
}
