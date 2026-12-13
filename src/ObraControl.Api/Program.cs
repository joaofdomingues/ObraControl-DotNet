using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ObraControl.Api.Data;
using ObraControl.Api.Models;
using ObraControl.Api.Services;

var builder = WebApplication.CreateBuilder(args);
var cs = builder.Configuration.GetConnectionString("Default")!;
builder.Services.AddDbContext<AppDbContext>(o => o.UseMySql(cs, ServerVersion.AutoDetect(cs)));
builder.Services.AddScoped<InvoiceValidator>();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();

var jwtKey = builder.Configuration["Jwt:Key"] ?? Environment.GetEnvironmentVariable("Jwt__Key") ?? "LOCAL_DEVELOPMENT_ONLY_CHANGE_THIS_KEY_123456789";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "ObraControl",
        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "ObraControlClients",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ObraControl API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    await DemoSeed.SeedAsync(scope.ServiceProvider);
}

app.MapGet("/", () => Results.Ok(new { service = "ObraControl API", status = "running" }));
app.MapGet("/portal", (HttpContext ctx) =>
{
    var baseUrl = $"{ctx.Request.Scheme}://{ctx.Request.Host}";
    var html = ObraControl.WebPortal.DashboardPageBuilder.BuildHtml(baseUrl);
    return Results.Content(html, "text/html; charset=utf-8");
});

app.Run();

static class DemoSeed
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<AppDbContext>();
        if (!await db.Projects.AnyAsync())
            db.Projects.AddRange(
                new Project { Name = "Residencial Aveiro", Code = "OBR-001", Budget = 125000m },
                new Project { Name = "Armazém Ílhavo", Code = "OBR-002", Budget = 85000m },
                new Project { Name = "Reabilitação Centro", Code = "OBR-003", Budget = 64000m }
            );

        if (!await db.Users.AnyAsync())
        {
            var password = Environment.GetEnvironmentVariable("DemoUsers__Password");
            if (!string.IsNullOrWhiteSpace(password) && password.Length >= 12)
            {
                var hasher = sp.GetRequiredService<IPasswordHasher<AppUser>>();
                foreach (var (email, name, role) in new[]
                {
                    ("operator@obracontrol.local", "Demo Operator", Roles.Operator),
                    ("reviewer@obracontrol.local", "Demo Reviewer", Roles.Reviewer),
                    ("director@obracontrol.local", "Demo Director", Roles.Director)
                })
                {
                    var u = new AppUser { Email = email, Name = name, Role = role };
                    u.PasswordHash = hasher.HashPassword(u, password);
                    db.Users.Add(u);
                }
            }
        }

        await db.SaveChangesAsync();
    }
}