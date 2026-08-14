using DocumentValidator.Application.Abstractions;

namespace DocumentValidator.Application.Validation;

public sealed record MergedPdfValidation(string? FilePath, int? ContentPages, bool IsAmbiguous, bool IsCompatible);

public sealed class MergedPdfValidator
{
    private static readonly string[] NameIndicators = ["ADMISSAO", "ADMISSÃO", "MESCL", "UNIFIC", "COMPLETO"];
    private static readonly string[] SignatureIndicators = ["ESTE DOCUMENTO FOI ASSINADO COM CERTIFICADO DIGITAL", "IDENTIFICAÇÃO DO PROCESSO", "VERIFICADOR DE AUTENTICIDADE", "INTEGRIDADE DO DOCUMENTO ASSINADO", "ASSINATURAS:"];

    public MergedPdfValidation Validate(IReadOnlyDictionary<string, PdfReadResult> candidates, int individualPages)
    {
        if (candidates.Count == 0) return new(null, null, false, true);
        var named = candidates.Where(x => NameIndicators.Any(i => Path.GetFileNameWithoutExtension(x.Key).Contains(i, StringComparison.OrdinalIgnoreCase))).ToList();
        KeyValuePair<string, PdfReadResult>? selection = named.Count == 1 ? named[0] : null;
        if (selection is null && named.Count == 0)
        {
            var largest = candidates.OrderByDescending(x => x.Value.PageCount).ToList();
            if (largest.Count == 1 || largest[0].Value.PageCount > largest[1].Value.PageCount)
                selection = largest[0].Value.PageCount > individualPages / 2 ? largest[0] : null;
        }
        if (selection is null) return new(null, null, candidates.Count > 1, true);
        var lastPage = selection.Value.Value.Pages.LastOrDefault() ?? string.Empty;
        var signaturePage = SignatureIndicators.Any(i => TextNormalizer.Normalize(lastPage).Contains(TextNormalizer.Normalize(i), StringComparison.Ordinal));
        var contentPages = Math.Max(0, selection.Value.Value.PageCount - (signaturePage ? 1 : 0));
        return new(selection.Value.Key, contentPages, false, contentPages == individualPages);
    }
}
