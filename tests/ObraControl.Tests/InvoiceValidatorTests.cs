using ObraControl.Api.Contracts; using ObraControl.Api.Services; using Xunit;
namespace ObraControl.Tests;
public sealed class InvoiceValidatorTests
{
 private readonly InvoiceValidator _validator=new();
 [Fact] public void ValidInvoiceHasNoErrors(){var r=new InvoiceCreateRequest("FT 1","501964843","Fornecedor Lda",DateTime.UtcNow.Date,1,"Materiais",100m,23m,23m,123m);Assert.Empty(_validator.Validate(r));}
 [Fact] public void IncorrectTotalIsRejected(){var r=new InvoiceCreateRequest("FT 1","501964843","Fornecedor Lda",DateTime.UtcNow.Date,1,"Materiais",100m,23m,23m,130m);Assert.Contains(_validator.Validate(r),x=>x.Contains("total"));}
 [Fact] public void InvalidNifIsRejected(){var r=new InvoiceCreateRequest("FT 1","123456780","Fornecedor Lda",DateTime.UtcNow.Date,1,"Materiais",100m,23m,23m,123m);Assert.Contains(_validator.Validate(r),x=>x.Contains("NIF"));}
}
