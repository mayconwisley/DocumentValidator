using DocumentValidator.Application.Abstractions;
using DocumentValidator.Domain.DocumentModels;

namespace DocumentValidator.Application.DocumentModels;

public sealed record DocumentModelInput(string Code, string Name, bool IsRequired, int ExpectedOccurrences, string? ContentSignature, IReadOnlyCollection<Guid> GroupIds, bool IsActive = true);

public sealed class GetDocumentModelsUseCase(IDocumentModelRepository repository)
{
    public Task<IReadOnlyList<DocumentModel>> ExecuteAsync(CancellationToken cancellationToken) => repository.GetAllAsync(cancellationToken);
}

public sealed class CreateDocumentModelUseCase(IDocumentModelRepository repository, IDocumentModelGroupRepository groupRepository)
{
    public async Task ExecuteAsync(DocumentModelInput input, CancellationToken cancellationToken)
    {
        var groups = await groupRepository.GetByIdsAsync(input.GroupIds, cancellationToken);
        var existing = await repository.GetByCodeAsync(input.Code, cancellationToken);
        if (existing is not null)
        {
            existing.SetGroups(existing.Groups.Concat(groups));
            await repository.SaveChangesAsync(cancellationToken);
            return;
        }

        var model = DocumentModel.Create(input.Code, input.Name, input.IsRequired, input.ExpectedOccurrences, input.ContentSignature);
        model.SetGroups(groups);
        await repository.AddAsync(model, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
    }
}

public sealed class UpdateDocumentModelUseCase(IDocumentModelRepository repository, IDocumentModelGroupRepository groupRepository)
{
    public async Task ExecuteAsync(string currentCode, DocumentModelInput input, CancellationToken cancellationToken)
    {
        var model = await repository.GetByCodeAsync(currentCode, cancellationToken) ?? throw new InvalidOperationException("Modelo não encontrado.");
        var duplicate = await repository.GetByCodeAsync(input.Code, cancellationToken);
        if (duplicate is not null && duplicate.Id != model.Id) throw new InvalidOperationException("Já existe um modelo com este código.");
        model.Update(input.Code, input.Name, input.IsRequired, input.ExpectedOccurrences, input.ContentSignature, input.IsActive);
        model.SetGroups(await groupRepository.GetByIdsAsync(input.GroupIds, cancellationToken));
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
