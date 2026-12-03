using Microsoft.EntityFrameworkCore;
using ObraControl.Api.Models;
namespace ObraControl.Api.Data;
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
 public DbSet<AppUser> Users => Set<AppUser>(); public DbSet<Project> Projects => Set<Project>(); public DbSet<Invoice> Invoices => Set<Invoice>(); public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();
 protected override void OnModelCreating(ModelBuilder b)
 {
  b.Entity<AppUser>().HasIndex(x => x.Email).IsUnique(); b.Entity<Project>().HasIndex(x => x.Code).IsUnique();
  b.Entity<Invoice>().HasIndex(x => new { x.SupplierTaxId, x.Number }); b.Entity<Invoice>().Property(x => x.NetAmount).HasPrecision(12,2); b.Entity<Invoice>().Property(x => x.VatAmount).HasPrecision(12,2); b.Entity<Invoice>().Property(x => x.Total).HasPrecision(12,2); b.Entity<Project>().Property(x => x.Budget).HasPrecision(14,2);
 }
}
