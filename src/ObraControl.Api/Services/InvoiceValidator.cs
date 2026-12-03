using ObraControl.Api.Contracts;
namespace ObraControl.Api.Services;
public sealed class InvoiceValidator
{
 public string[] Validate(InvoiceCreateRequest x)
 {
  var errors = new List<string>();
  if (string.IsNullOrWhiteSpace(x.Number)) errors.Add("Invoice number is required.");
  if (!IsValidPortugueseNif(x.SupplierTaxId)) errors.Add("Supplier NIF is invalid.");
  if (string.IsNullOrWhiteSpace(x.SupplierName)) errors.Add("Supplier name is required.");
  if (x.InvoiceDate.Date > DateTime.UtcNow.Date.AddDays(1)) errors.Add("Invoice date cannot be in the future.");
  if (string.IsNullOrWhiteSpace(x.Category)) errors.Add("Category is required.");
  if (x.NetAmount <= 0 || x.VatAmount < 0 || x.Total <= 0) errors.Add("Amounts must be positive (VAT may be zero).");
  if (x.VatRate < 0 || x.VatRate > 100) errors.Add("VAT rate must be between 0 and 100.");
  if (Math.Abs(x.NetAmount * x.VatRate / 100m - x.VatAmount) > 0.03m) errors.Add("VAT amount does not match the declared rate.");
  if (Math.Abs(x.NetAmount + x.VatAmount - x.Total) > 0.03m) errors.Add("Invoice total does not equal net plus VAT.");
  return errors.ToArray();
 }
 public static bool IsValidPortugueseNif(string? nif)
 {
  if (nif is null || nif.Length != 9 || !nif.All(char.IsDigit)) return false;
  int[] weights = {9,8,7,6,5,4,3,2}; int sum = 0;
  for (int i=0;i<8;i++) sum += (nif[i]-'0') * weights[i];
  int check = 11 - (sum % 11); if (check >= 10) check = 0;
  return check == nif[8]-'0';
 }
}
