using DocumentValidator.Domain.Validation;
using System.IO;

namespace DocumentValidator.Wpf.ViewModels;

public sealed class FolderValidationItemViewModel
{
    private readonly FolderValidationResult _result;
    public FolderValidationItemViewModel(FolderValidationResult result) { _result = result; }
    public FolderValidationResult Result => _result;
    public string Pasta => Path.GetFileName(_result.FolderPath);
    public int QuantidadePdfs => _result.Documents.Count;
    public string ModelosEncontrados => string.Join(", ", _result.Documents.Where(x => x.ModelCode is not null).Select(x => x.ModelCode).Distinct());
    public string Ausentes => string.Join(", ", _result.Issues.Where(x => x.Type == ValidationIssueType.MissingRequired).Select(x => x.ModelCode));
    public string Duplicados => string.Join(", ", _result.Issues.Where(x => x.Type == ValidationIssueType.DuplicateDocument).Select(x => x.ModelCode));
    public int NaoReconhecidos => _result.Documents.Count(x => x.Status == DocumentValidationStatus.Unrecognized);
    public string PdfMesclado => _result.MergedPdfPath is null ? "-" : Path.GetFileName(_result.MergedPdfPath);
    public int PaginasIndividuais => _result.IndividualPages;
    public int? PaginasMesclado => _result.MergedPages;
    public FolderValidationStatus Status => _result.Status;
    public string Observacoes => string.Join(" | ", _result.Issues.Select(x => x.Message));
}
