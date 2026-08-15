using System.IO;
using DocumentValidator.Application.Validation;
using DocumentValidator.Domain.Validation;

namespace DocumentValidator.Wpf.ViewModels;

public sealed class FolderValidationItemViewModel
{
    private readonly FolderValidationResult _result;

    public FolderValidationItemViewModel(FolderValidationResult result) => _result = result;

    public FolderValidationResult Result => _result;
    public string Matricula => string.Join(" | ", _result.Documents
        .Select(document => DocumentFileNameParser.Parse(document.FileName).Registration)
        .OfType<string>()
        .Distinct(StringComparer.Ordinal));
    public string Pasta => Path.GetFileName(_result.FolderPath);
    public int QuantidadePdfs => _result.Documents.Count;
    public string GruposIdentificados => string.Join(", ", (_result.DetectedGroups ?? []).Select(FormatGroup));
    public string ModelosEncontrados => string.Join(", ", _result.Documents
        .Where(document => document.ModelCode is not null)
        .Select(document => document.ModelCode)
        .Distinct(StringComparer.OrdinalIgnoreCase));
    public string Pendencias => string.Join(" | ", GetPendingItems().DefaultIfEmpty("Nenhuma"));
    public string Paginas => $"{_result.IndividualPages} / {_result.MergedPages?.ToString() ?? "-"}";
    public string Status => FolderValidationStatusDisplay.ToPortuguese(_result.Status);

    private IEnumerable<string> GetPendingItems()
    {
        var missing = JoinIssueCodes(ValidationIssueType.MissingRequired);
        if (!string.IsNullOrEmpty(missing)) yield return $"Ausentes: {missing}";

        var duplicates = JoinIssueCodes(ValidationIssueType.DuplicateDocument);
        if (!string.IsNullOrEmpty(duplicates)) yield return $"Duplicados: {duplicates}";

        var unrecognizedCount = _result.Documents.Count(document => document.Status == DocumentValidationStatus.Unrecognized);
        if (unrecognizedCount > 0) yield return $"Não reconhecidos: {unrecognizedCount}";

        foreach (var issue in _result.Issues.Where(issue => issue.Type is not ValidationIssueType.MissingRequired and not ValidationIssueType.DuplicateDocument))
        {
            yield return issue.Message;
        }
    }

    private string JoinIssueCodes(ValidationIssueType type) => string.Join(", ", _result.Issues
        .Where(issue => issue.Type == type)
        .Select(issue => issue.ModelCode)
        .OfType<string>());

    private static string FormatGroup(DocumentModelGroupMatch group) =>
        string.IsNullOrWhiteSpace(group.Description) ? group.Code : $"{group.Code} - {group.Description}";
}
