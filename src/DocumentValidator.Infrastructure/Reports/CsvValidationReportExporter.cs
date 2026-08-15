using System.Globalization;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using DocumentValidator.Application.Abstractions;
using DocumentValidator.Application.Validation;
using DocumentValidator.Domain.Validation;

namespace DocumentValidator.Infrastructure.Reports;

public sealed class CsvValidationReportExporter : IValidationReportExporter
{
    public async Task ExportAsync(string path, IReadOnlyList<FolderValidationResult> results, CancellationToken cancellationToken)
    {
        await using var writer = new StreamWriter(path, false, new UTF8Encoding(true));
        await using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.GetCultureInfo("pt-BR"))
        {
            Delimiter = ";"
        });

        var rows = results.Select(result => new ExportRow(
            Matricula: JoinRegistrations(result),
            Pasta: Path.GetFileName(result.FolderPath),
            Status: FolderValidationStatusDisplay.ToPortuguese(result.Status),
            GruposIdentificados: string.Join(" | ", (result.DetectedGroups ?? []).Select(FormatGroup)),
            ModelosEncontrados: string.Join(" | ", result.Documents
                .Where(document => document.ModelCode is not null)
                .Select(document => document.ModelCode)
                .Distinct(StringComparer.OrdinalIgnoreCase)),
            Ausentes: JoinIssues(result, ValidationIssueType.MissingRequired),
            Duplicados: JoinIssues(result, ValidationIssueType.DuplicateDocument),
            NaoReconhecidos: result.Documents.Count(document => document.Status == DocumentValidationStatus.Unrecognized),
            PdfMesclado: result.MergedPdfPath is null ? string.Empty : Path.GetFileName(result.MergedPdfPath),
            PaginasIndividuais: result.IndividualPages,
            PaginasMesclado: result.MergedPages,
            Observacoes: string.Join(" | ", result.Issues.Select(issue => issue.Message))));

        await csv.WriteRecordsAsync(rows, cancellationToken);
    }

    private static string JoinRegistrations(FolderValidationResult result) => string.Join(" | ", result.Documents
        .Select(document => DocumentFileNameParser.Parse(document.FileName).Registration)
        .Where(static registration => registration is not null)
        .Distinct(StringComparer.Ordinal));

    private static string JoinIssues(FolderValidationResult result, ValidationIssueType type) => string.Join(" | ", result.Issues
        .Where(issue => issue.Type == type)
        .Select(issue => issue.ModelCode)
        .Where(static code => code is not null));

    private static string FormatGroup(DocumentModelGroupMatch group) =>
        string.IsNullOrWhiteSpace(group.Description) ? group.Code : $"{group.Code} - {group.Description}";

    private sealed record ExportRow(
        string Matricula,
        string Pasta,
        string Status,
        string GruposIdentificados,
        string ModelosEncontrados,
        string Ausentes,
        string Duplicados,
        int NaoReconhecidos,
        string PdfMesclado,
        int PaginasIndividuais,
        int? PaginasMesclado,
        string Observacoes);
}
