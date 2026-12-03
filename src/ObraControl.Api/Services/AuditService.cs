using ObraControl.Api.Data; using ObraControl.Api.Models;
namespace ObraControl.Api.Services;
public sealed class AuditService(AppDbContext db)
{
 public async Task RecordAsync(int? userId, string email, string action, int? invoiceId = null, string? detail = null)
 { db.AuditEvents.Add(new AuditEvent { UserId=userId, UserEmail=email, Action=action, InvoiceId=invoiceId, Detail=detail }); await db.SaveChangesAsync(); }
}
