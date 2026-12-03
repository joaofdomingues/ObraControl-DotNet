using ObraControl.Api.Models;
namespace ObraControl.Api.Contracts;
public sealed record LoginRequest(string Email, string Password);
public sealed record LoginResponse(string Token, string Name, string Email, string Role);
public sealed record InvoiceCreateRequest(string Number, string SupplierTaxId, string SupplierName, DateTime InvoiceDate, int ProjectId, string Category, decimal NetAmount, decimal VatRate, decimal VatAmount, decimal Total);
public sealed record InvoiceDecisionRequest(bool Approve, string? Note);
public sealed record InvoiceDto(int Id, string Number, string SupplierTaxId, string SupplierName, DateTime InvoiceDate, string ProjectName, string Category, decimal NetAmount, decimal VatRate, decimal VatAmount, decimal Total, InvoiceStatus Status, string[] ValidationReasons, DateTime CreatedAtUtc, string? ReviewNote);
public sealed record DashboardProjectDto(int ProjectId, string ProjectName, decimal Budget, decimal Spent, decimal BudgetUsagePercent, int PendingInvoices);
public sealed record DashboardDto(IReadOnlyList<DashboardProjectDto> Projects, int InReviewCount, int ApprovedCount, int RejectedCount);
