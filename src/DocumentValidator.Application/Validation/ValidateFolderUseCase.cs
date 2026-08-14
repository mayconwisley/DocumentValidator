using DocumentValidator.Application.Abstractions;
using DocumentValidator.Domain.DocumentModels;
using DocumentValidator.Domain.Validation;

namespace DocumentValidator.Application.Validation;

public sealed class ValidateFolderUseCase(IPdfDocumentReader pdfReader, DocumentModelIdentifier identifier, MergedPdfValidator mergedPdfValidator)
{
    public async Task<FolderValidationResult> ExecuteAsync(FolderScanResult folder, IReadOnlyDictionary<string, DocumentModel> models, CancellationToken cancellationToken)
    {
        var documents = new List<DocumentValidationResult>();
        var issues = new List<ValidationIssue>();
        var byCode = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in folder.PdfFiles)
        {
            var code = identifier.Identify(file, models);
            if (code is null) continue;
            if (!byCode.TryGetValue(code, out var files)) byCode[code] = files = [];
            files.Add(file);
        }
        foreach (var model in models.Values)
        {
            byCode.TryGetValue(model.Code, out var occurrences);
            var count = occurrences?.Count ?? 0;
            if (model.IsRequired && count == 0) issues.Add(new(ValidationIssueType.MissingRequired, $"Documento obrigatório ausente: {model.Code}.", model.Code));
            else if (count != 0 && count != model.ExpectedOccurrences) issues.Add(new(count > model.ExpectedOccurrences ? ValidationIssueType.DuplicateDocument : ValidationIssueType.OccurrenceMismatch, $"Ocorrências de {model.Code}: esperado {model.ExpectedOccurrences}, encontrado {count}.", model.Code));
        }

        var reads = new Dictionary<string, PdfReadResult>(StringComparer.OrdinalIgnoreCase);
        var readFailures = new Dictionary<string, Exception>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in folder.PdfFiles)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try { reads[file] = await pdfReader.ReadAsync(file, cancellationToken); }
            catch (OperationCanceledException) { throw; }
            catch (Exception exception) { readFailures[file] = exception; issues.Add(new(ValidationIssueType.PdfReadError, "Não foi possível ler o PDF.", FilePath: file)); }
        }

        var recognized = new HashSet<string>(byCode.Values.SelectMany(static x => x), StringComparer.OrdinalIgnoreCase);
        var unknown = folder.PdfFiles.Where(file => !recognized.Contains(file) && reads.ContainsKey(file)).ToDictionary(file => file, file => reads[file], StringComparer.OrdinalIgnoreCase);
        var individualPages = recognized.Where(reads.ContainsKey).Sum(file => reads[file].PageCount);
        var merged = mergedPdfValidator.Validate(unknown, individualPages);

        foreach (var file in folder.PdfFiles)
        {
            var code = identifier.Identify(file, models);
            if (readFailures.TryGetValue(file, out _)) { documents.Add(new(file, Path.GetFileName(file), code, code is null ? null : models[code].Name, null, DocumentValidationStatus.Error, "Falha ao ler PDF.")); continue; }
            if (string.Equals(file, merged.FilePath, StringComparison.OrdinalIgnoreCase)) { documents.Add(new(file, Path.GetFileName(file), null, null, reads[file].PageCount, DocumentValidationStatus.Merged, "PDF mesclado identificado.")); continue; }
            if (code is null) { documents.Add(new(file, Path.GetFileName(file), null, null, reads[file].PageCount, DocumentValidationStatus.Unrecognized, "PDF não reconhecido.")); issues.Add(new(ValidationIssueType.UnrecognizedDocument, "PDF não reconhecido.", FilePath: file)); continue; }
            var status = DocumentValidationStatus.Valid;
            string? message = null;
            if (byCode[code].Count > models[code].ExpectedOccurrences) { status = DocumentValidationStatus.Duplicate; message = "Ocorrência duplicada."; }
            if (models[code].ContentSignature is { } signature && !TextNormalizer.Normalize(string.Join(" ", reads[file].Pages)).Contains(TextNormalizer.Normalize(signature), StringComparison.Ordinal))
            {
                status = DocumentValidationStatus.ContentMismatch; message = "Assinatura de conteúdo não encontrada.";
                issues.Add(new(ValidationIssueType.ContentMismatch, $"Conteúdo incompatível com {code}.", code, file));
            }
            documents.Add(new(file, Path.GetFileName(file), code, models[code].Name, reads[file].PageCount, status, message));
        }
        if (merged.IsAmbiguous) issues.Add(new(ValidationIssueType.MergedPdfAmbiguous, "Não foi possível identificar o PDF mesclado com segurança."));
        if (merged.FilePath is not null && !merged.IsCompatible) issues.Add(new(ValidationIssueType.MergedPdfPagesMismatch, "A quantidade de páginas do PDF mesclado é incompatível com os documentos individuais.", FilePath: merged.FilePath));
        var statusFolder = ResolveStatus(issues);
        return new(folder.FolderPath, documents, issues, individualPages, merged.ContentPages, statusFolder, merged.FilePath);
    }

    private static FolderValidationStatus ResolveStatus(IReadOnlyCollection<ValidationIssue> issues) =>
        issues.Any(x => x.Type == ValidationIssueType.PdfReadError) ? FolderValidationStatus.Error :
        issues.Any(x => x.Type == ValidationIssueType.MissingRequired) ? FolderValidationStatus.Incomplete :
        issues.Count > 0 ? FolderValidationStatus.Divergent : FolderValidationStatus.Complete;
}
