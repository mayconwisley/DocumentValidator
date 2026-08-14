using DocumentValidator.Application.Abstractions;
using UglyToad.PdfPig;

namespace DocumentValidator.Infrastructure.Pdf;

public sealed class PdfDocumentReader : IPdfDocumentReader
{
    public Task<PdfReadResult> ReadAsync(string filePath, CancellationToken cancellationToken) => Task.Run(() =>
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var document = PdfDocument.Open(filePath);
        var pages = new List<string>(document.NumberOfPages);
        foreach (var page in document.GetPages()) { cancellationToken.ThrowIfCancellationRequested(); pages.Add(page.Text); }
        return new PdfReadResult(document.NumberOfPages, pages);
    }, cancellationToken);
}
