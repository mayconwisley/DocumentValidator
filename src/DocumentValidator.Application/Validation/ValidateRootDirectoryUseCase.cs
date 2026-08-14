using System.Collections.Concurrent;
using DocumentValidator.Application.Abstractions;
using DocumentValidator.Domain.Validation;
using Microsoft.Extensions.Logging;

namespace DocumentValidator.Application.Validation;

public sealed record RootValidationProgress(int CompletedFolders, int TotalFolders, FolderValidationResult Result);

public sealed class ValidateRootDirectoryUseCase(IDirectoryScanner scanner, IDocumentModelRepository repository, ValidateFolderUseCase validateFolder, ILogger<ValidateRootDirectoryUseCase> logger)
{
    public async Task<IReadOnlyList<FolderValidationResult>> ExecuteAsync(string rootPath, IProgress<RootValidationProgress>? progress, CancellationToken cancellationToken)
    {
        var folders = await scanner.ScanAsync(rootPath, cancellationToken);
        var models = await repository.GetAllActiveAsync(cancellationToken);
        var catalog = models.ToDictionary(x => x.Code, StringComparer.OrdinalIgnoreCase);
        logger.LogInformation("Iniciando análise de {FolderCount} pastas e {PdfCount} PDFs em {RootPath}.", folders.Count, folders.Sum(x => x.PdfFiles.Count), rootPath);
        var results = new ConcurrentBag<FolderValidationResult>();
        var completed = 0;
        await Parallel.ForEachAsync(folders, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(2, Environment.ProcessorCount / 2), CancellationToken = cancellationToken }, async (folder, token) =>
        {
            var result = await validateFolder.ExecuteAsync(folder, catalog, token);
            results.Add(result);
            var count = Interlocked.Increment(ref completed);
            progress?.Report(new(count, folders.Count, result));
        });
        return results.OrderBy(x => x.FolderPath, StringComparer.OrdinalIgnoreCase).ToArray();
    }
}
