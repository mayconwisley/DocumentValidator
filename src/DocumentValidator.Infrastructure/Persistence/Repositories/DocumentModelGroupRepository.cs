using DocumentValidator.Application.Abstractions;
using DocumentValidator.Domain.DocumentModels;
using Microsoft.EntityFrameworkCore;

namespace DocumentValidator.Infrastructure.Persistence.Repositories;

public sealed class DocumentModelGroupRepository(DocumentValidatorDbContext dbContext) : IDocumentModelGroupRepository
{
    public async Task<IReadOnlyList<DocumentModelGroup>> GetAllAsync(CancellationToken cancellationToken) => await dbContext.DocumentModelGroups.OrderBy(x => x.Code).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<DocumentModelGroup>> GetAllActiveAsync(CancellationToken cancellationToken) => await dbContext.DocumentModelGroups.AsNoTracking().Where(x => x.IsActive).OrderBy(x => x.Code).ToListAsync(cancellationToken);

    public Task<DocumentModelGroup?> GetByCodeAsync(string code, CancellationToken cancellationToken) => dbContext.DocumentModelGroups.SingleOrDefaultAsync(x => x.Code == code.ToUpper(), cancellationToken);

    public async Task<IReadOnlyList<DocumentModelGroup>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) =>
        ids.Count == 0 ? [] : await dbContext.DocumentModelGroups.Where(x => ids.Contains(x.Id)).ToListAsync(cancellationToken);

    public Task AddAsync(DocumentModelGroup group, CancellationToken cancellationToken) => dbContext.DocumentModelGroups.AddAsync(group, cancellationToken).AsTask();

    public Task SaveChangesAsync(CancellationToken cancellationToken) => dbContext.SaveChangesAsync(cancellationToken);
}
