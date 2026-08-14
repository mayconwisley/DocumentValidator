using System.Globalization;
using System.Text;
using CsvHelper;
using DocumentValidator.Application.Abstractions;
using DocumentValidator.Domain.Validation;

namespace DocumentValidator.Infrastructure.Reports;

public sealed class CsvValidationReportExporter : IValidationReportExporter
{
    public async Task ExportAsync(string path, IReadOnlyList<FolderValidationResult> results, CancellationToken cancellationToken)
    {
        await using var writer = new StreamWriter(path, false, new UTF8Encoding(true));
        await using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
        var rows = results.Select(x => new ExportRow(
            Path.GetFileName(x.FolderPath), x.Status.ToString(),
            Join(x, ValidationIssueType.MissingRequired), Join(x, ValidationIssueType.DuplicateDocument),
            x.Documents.Count(d => d.Status == DocumentValidationStatus.Unrecognized),
            x.IndividualPages, x.MergedPages, string.Join(" | ", x.Issues.Select(i => i.Message))));
        await csv.WriteRecordsAsync(rows, cancellationToken);
    }
    private static string Join(FolderValidationResult result, ValidationIssueType type) => string.Join("; ", result.Issues.Where(x => x.Type == type).Select(x => x.ModelCode ?? string.Empty));
    private sealed record ExportRow(string Pasta, string Status, string Ausentes, string Duplicados, int NaoReconhecidos, int PaginasIndividuais, int? PaginasMesclado, string Observacoes);
}
