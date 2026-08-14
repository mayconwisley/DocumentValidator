using DocumentValidator.Domain.DocumentModels;
using DocumentValidator.Domain.Validation;

namespace DocumentValidator.Application.Abstractions;

public interface IDocumentModelRepository
{
    Task<IReadOnlyList<DocumentModel>> GetAllAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<DocumentModel>> GetAllActiveAsync(CancellationToken cancellationToken);
    Task<DocumentModel?> GetByCodeAsync(string code, CancellationToken cancellationToken);
    Task AddAsync(DocumentModel model, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}

public sealed record FolderScanResult(string FolderPath, IReadOnlyList<string> PdfFiles);
public interface IDirectoryScanner { Task<IReadOnlyList<FolderScanResult>> ScanAsync(string rootPath, CancellationToken cancellationToken); }

public sealed record PdfReadResult(int PageCount, IReadOnlyList<string> Pages);
public interface IPdfDocumentReader { Task<PdfReadResult> ReadAsync(string filePath, CancellationToken cancellationToken); }

public interface IValidationReportExporter { Task ExportAsync(string path, IReadOnlyList<FolderValidationResult> results, CancellationToken cancellationToken); }
