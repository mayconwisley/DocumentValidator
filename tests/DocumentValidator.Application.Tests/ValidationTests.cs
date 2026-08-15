using DocumentValidator.Application.Abstractions;
using DocumentValidator.Application.Validation;
using DocumentValidator.Domain.DocumentModels;
using DocumentValidator.Domain.Validation;
using System.IO;
using Xunit;

namespace DocumentValidator.Application.Tests;

public sealed class ValidationTests
{
    [Fact]
    public void Identifier_ExtraiCodigoDoPrimeiroSegmentoDoNome()
    {
        var models = Catalog([DocumentModel.Create("FPDO300", "Contrato", true, 1, null)]);
        Assert.Equal("FPDO300", new DocumentModelIdentifier().Identify("000-FPDO300.COL-00202836.PDF", models));
    }

    [Fact]
    public void FileNameParser_ExtraiMatriculaIndependentementeDoMarcador()
    {
        var col = DocumentFileNameParser.Parse("000-FPDO300.COL-00202836.PDF");
        var marcadorAlternativo = DocumentFileNameParser.Parse("000-FPDO300.ADM-00202836.PDF");

        Assert.Equal("FPDO300", col.ModelCode);
        Assert.Equal("00202836", col.Registration);
        Assert.Equal("00202836", marcadorAlternativo.Registration);
    }
    [Theory]
    [InlineData("000-FPDO300.COL-00202836.PDF")]
    [InlineData("000-FPDO300.ADM-00202836.PDF")]
    [InlineData("000-FPDO300.OUTRO-00202836.PDF")]
    public void Identifier_IgnoraOSegmentoAposOPrimeiroPonto(string fileName)
    {
        var models = Catalog([DocumentModel.Create("FPDO300", "Contrato", true, 1, null)]);
        Assert.Equal("FPDO300", new DocumentModelIdentifier().Identify(fileName, models));
    }

    [Fact]
    public void Identifier_NaoIdentificaNomeForaDoPadrao()
    {
        var models = Catalog([DocumentModel.Create("FPDO300", "Contrato", true, 1, null)]);
        Assert.Null(new DocumentModelIdentifier().Identify("FPDO300_00202836.PDF", models));
    }

    [Fact]
    public void TextNormalizer_NormalizaUnicodeECaixas() => Assert.Equal("CONTRATO DE TRABALHO", TextNormalizer.Normalize(" contrato\r\n de   trabalho "));

    [Fact]
    public async Task ValidateFolder_IndicaDocumentoObrigatorioAusente()
    {
        var model = DocumentModel.Create("FPDO100", "Contrato", true, 1, null);
        var result = await Validate([model], []);
        Assert.Equal(FolderValidationStatus.Incomplete, result.Status);
        Assert.Contains(result.Issues, x => x.Type == ValidationIssueType.MissingRequired);
    }

    [Fact]
    public async Task ValidateFolder_NaoMarcaOpcionalAusente()
    {
        var model = DocumentModel.Create("FPDO100", "Contrato", false, 1, null);
        var result = await Validate([model], []);
        Assert.Equal(FolderValidationStatus.Complete, result.Status);
    }

    [Fact]
    public async Task ValidateFolder_IdentificaGrupoPelosModelosEncontrados()
    {
        var admission = DocumentModelGroup.Create("001", "Documentos admissionais");
        var termination = DocumentModelGroup.Create("002", "Documentos rescisórios");
        var contract = DocumentModel.Create("FPDO100", "Contrato", true, 1, null);
        var badge = DocumentModel.Create("FPDO102", "Crachá", true, 1, null);
        var terminationForm = DocumentModel.Create("HRDO100", "Rescisão", true, 1, null);
        contract.SetGroups([admission]);
        badge.SetGroups([admission]);
        terminationForm.SetGroups([termination]);

        var result = await Validate(
            [contract, badge, terminationForm],
            ["000-FPDO100.COL-A.pdf", "000-FPDO102.COL-A.pdf"]);

        Assert.Equal(FolderValidationStatus.Complete, result.Status);
        var group = Assert.Single(result.DetectedGroups!);
        Assert.Equal("001", group.Code);
    }

    [Fact]
    public async Task ValidateFolder_IndicaDuplicidadeEDesconhecido()
    {
        var model = DocumentModel.Create("FPDO100", "Contrato", true, 1, null);
        var files = new[] { "000-FPDO100.COL-A.pdf", "001-FPDO100.COL-B.pdf", "OUTRO.pdf" };
        var result = await Validate([model], files);
        Assert.Equal(FolderValidationStatus.Divergent, result.Status);
        Assert.Contains(result.Issues, x => x.Type == ValidationIssueType.DuplicateDocument);
        Assert.Contains(result.Issues, x => x.Type == ValidationIssueType.UnrecognizedDocument);
    }

    [Fact]
    public async Task ValidateFolder_IndicaConteudoIncompativel()
    {
        var model = DocumentModel.Create("FPDO100", "Contrato", true, 1, "CONTRATO DE TRABALHO");
        var result = await Validate([model], ["000-FPDO100.COL-A.pdf"], new Dictionary<string, PdfReadResult> { ["000-FPDO100.COL-A.pdf"] = new(1, ["texto divergente"]) });
        Assert.Equal(FolderValidationStatus.Divergent, result.Status);
        Assert.Contains(result.Issues, x => x.Type == ValidationIssueType.ContentMismatch);
    }

    [Fact]
    public async Task ValidateFolder_ValidaPdfMescladoEIgnoraPaginaDeAssinatura()
    {
        var model = DocumentModel.Create("FPDO100", "Contrato", true, 1, null);
        var reads = new Dictionary<string, PdfReadResult> { ["000-FPDO100.COL-A.pdf"] = new(2, ["a", "b"]), ["ADMISSAO.pdf"] = new(3, ["a", "b", "Este documento foi assinado com certificado digital"]) };
        var result = await Validate([model], ["000-FPDO100.COL-A.pdf", "ADMISSAO.pdf"], reads);
        Assert.Equal(FolderValidationStatus.Complete, result.Status);
        Assert.Equal(2, result.MergedPages);
    }

    [Fact]
    public async Task ValidateFolder_FalhaDePdfNaoInterrompePasta()
    {
        var model = DocumentModel.Create("FPDO100", "Contrato", true, 1, null);
        var result = await Validate([model], ["000-FPDO100.COL-A.pdf"], errors: new HashSet<string> { "000-FPDO100.COL-A.pdf" });
        Assert.Equal(FolderValidationStatus.Error, result.Status);
        Assert.Contains(result.Issues, x => x.Type == ValidationIssueType.PdfReadError);
    }

    [Fact]
    public async Task ValidateFolder_RespeitaCancelamento()
    {
        var cancellation = new CancellationTokenSource(); cancellation.Cancel();
        await Assert.ThrowsAsync<OperationCanceledException>(() => Validate([DocumentModel.Create("FPDO100", "Contrato", true, 1, null)], ["000-FPDO100.COL-001.pdf"], cancellationToken: cancellation.Token));
    }

    private static async Task<FolderValidationResult> Validate(IReadOnlyList<DocumentModel> models, IReadOnlyList<string> names, Dictionary<string, PdfReadResult>? reads = null, IReadOnlySet<string>? errors = null, CancellationToken cancellationToken = default)
    {
        reads ??= names.ToDictionary(x => x, _ => new PdfReadResult(1, ["conteúdo válido"]));
        var files = names.Select(x => Path.Combine("C:\\Temp", x)).ToArray();
        var actualReads = reads.ToDictionary(x => Path.Combine("C:\\Temp", x.Key), x => x.Value);
        var actualErrors = errors?.Select(x => Path.Combine("C:\\Temp", x)).ToHashSet() ?? [];
        var useCase = new ValidateFolderUseCase(new FakeReader(actualReads, actualErrors), new DocumentModelIdentifier(), new MergedPdfValidator());
        return await useCase.ExecuteAsync(new FolderScanResult("C:\\Temp\\Pessoa", files), Catalog(models), cancellationToken);
    }

    private static IReadOnlyDictionary<string, DocumentModel> Catalog(IEnumerable<DocumentModel> models) => models.ToDictionary(x => x.Code, StringComparer.OrdinalIgnoreCase);
    private sealed class FakeReader(IReadOnlyDictionary<string, PdfReadResult> values, IReadOnlySet<string> errors) : IPdfDocumentReader
    {
        public Task<PdfReadResult> ReadAsync(string filePath, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (errors.Contains(filePath)) throw new InvalidDataException();
            return Task.FromResult(values[filePath]);
        }
    }
}
