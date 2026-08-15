using DocumentValidator.Application.Abstractions;
using DocumentValidator.Domain.DocumentModels;

namespace DocumentValidator.Application.DocumentModels;

public sealed record DocumentModelGroupInput(string Code, string? Description, bool IsActive = true);

public sealed class GetDocumentModelGroupsUseCase(IDocumentModelGroupRepository repository)
{
    public Task<IReadOnlyList<DocumentModelGroup>> ExecuteAsync(CancellationToken cancellationToken) => repository.GetAllAsync(cancellationToken);

    public Task<IReadOnlyList<DocumentModelGroup>> GetActiveAsync(CancellationToken cancellationToken) => repository.GetAllActiveAsync(cancellationToken);
}

public sealed class CreateDocumentModelGroupUseCase(IDocumentModelGroupRepository repository)
{
    public async Task ExecuteAsync(DocumentModelGroupInput input, CancellationToken cancellationToken)
    {
        if (await repository.GetByCodeAsync(input.Code, cancellationToken) is not null)
            throw new InvalidOperationException("Já existe um grupo com este código.");

        await repository.AddAsync(DocumentModelGroup.Create(input.Code, input.Description), cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
    }
}

public sealed class UpdateDocumentModelGroupUseCase(IDocumentModelGroupRepository repository)
{
    public async Task ExecuteAsync(string currentCode, DocumentModelGroupInput input, CancellationToken cancellationToken)
    {
        var group = await repository.GetByCodeAsync(currentCode, cancellationToken) ?? throw new InvalidOperationException("Grupo não encontrado.");
        var duplicate = await repository.GetByCodeAsync(input.Code, cancellationToken);
        if (duplicate is not null && duplicate.Id != group.Id)
            throw new InvalidOperationException("Já existe um grupo com este código.");

        group.Update(input.Code, input.Description, input.IsActive);
        await repository.SaveChangesAsync(cancellationToken);
    }
}

public sealed class DeactivateDocumentModelGroupUseCase(IDocumentModelGroupRepository repository)
{
    public async Task ExecuteAsync(string code, CancellationToken cancellationToken)
    {
        var group = await repository.GetByCodeAsync(code, cancellationToken) ?? throw new InvalidOperationException("Grupo não encontrado.");
        group.Deactivate();
        await repository.SaveChangesAsync(cancellationToken);
    }
}
