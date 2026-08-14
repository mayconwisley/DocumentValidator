using DocumentValidator.Application.Abstractions;
using DocumentValidator.Domain.DocumentModels;

namespace DocumentValidator.Application.DocumentModels;

public sealed record DocumentModelInput(string Code, string Name, bool IsRequired, int ExpectedOccurrences, string? ContentSignature, bool IsActive = true);

public sealed class GetDocumentModelsUseCase(IDocumentModelRepository repository)
{
    public Task<IReadOnlyList<DocumentModel>> ExecuteAsync(CancellationToken cancellationToken) => repository.GetAllAsync(cancellationToken);
}

public sealed class CreateDocumentModelUseCase(IDocumentModelRepository repository)
{
    public async Task ExecuteAsync(DocumentModelInput input, CancellationToken cancellationToken)
    {
        if (await repository.GetByCodeAsync(input.Code, cancellationToken) is not null) throw new InvalidOperationException("Já existe um modelo com este código.");
        await repository.AddAsync(DocumentModel.Create(input.Code, input.Name, input.IsRequired, input.ExpectedOccurrences, input.ContentSignature), cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
    }
}

public sealed class UpdateDocumentModelUseCase(IDocumentModelRepository repository)
{
    public async Task ExecuteAsync(string currentCode, DocumentModelInput input, CancellationToken cancellationToken)
    {
        var model = await repository.GetByCodeAsync(currentCode, cancellationToken) ?? throw new InvalidOperationException("Modelo não encontrado.");
        var duplicate = await repository.GetByCodeAsync(input.Code, cancellationToken);
        if (duplicate is not null && duplicate.Id != model.Id) throw new InvalidOperationException("Já existe um modelo com este código.");
        model.Update(input.Code, input.Name, input.IsRequired, input.ExpectedOccurrences, input.ContentSignature, input.IsActive);
        await repository.SaveChangesAsync(cancellationToken);
    }
}

public sealed class DeactivateDocumentModelUseCase(IDocumentModelRepository repository)
{
    public async Task ExecuteAsync(string code, CancellationToken cancellationToken)
    {
        var model = await repository.GetByCodeAsync(code, cancellationToken) ?? throw new InvalidOperationException("Modelo não encontrado.");
        model.Deactivate();
        await repository.SaveChangesAsync(cancellationToken);
    }
}
