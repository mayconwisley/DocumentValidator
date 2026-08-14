using DocumentValidator.Domain.DocumentModels;
using Xunit;

namespace DocumentValidator.Domain.Tests;

public sealed class DocumentModelTests
{
    [Fact]
    public void Create_NormalizaCodigoEAssinaturaVazia()
    {
        var model = DocumentModel.Create(" fpdo100 ", "Contrato", true, 1, " ");
        Assert.Equal("FPDO100", model.Code); Assert.Null(model.ContentSignature); Assert.True(model.IsActive);
    }

    [Fact]
    public void Create_RejeitaQuantidadeInvalida() => Assert.Throws<ArgumentOutOfRangeException>(() => DocumentModel.Create("A", "A", true, 0, null));
}
