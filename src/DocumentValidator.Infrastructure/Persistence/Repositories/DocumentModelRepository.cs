using DocumentValidator.Application.Abstractions;
using DocumentValidator.Domain.DocumentModels;
using Microsoft.EntityFrameworkCore;

namespace DocumentValidator.Infrastructure.Persistence.Repositories;

public sealed class DocumentModelRepository(DocumentValidatorDbContext dbContext) : IDocumentModelRepository
{
    public async Task<IReadOnlyList<DocumentModel>> GetAllAsync(CancellationToken cancellationToken) => await dbContext.DocumentModels.Include(x => x.Groups).OrderBy(x => x.Code).ToListAsync(cancellationToken);
    public async Task<IReadOnlyList<DocumentModel>> GetAllActiveAsync(CancellationToken cancellationToken) => await dbContext.DocumentModels.AsNoTracking().Include(x => x.Groups).Where(x => x.IsActive).OrderBy(x => x.Code).ToListAsync(cancellationToken);
    public Task<DocumentModel?> GetByCodeAsync(string code, CancellationToken cancellationToken) => dbContext.DocumentModels.Include(x => x.Groups).SingleOrDefaultAsync(x => x.Code == code.ToUpper(), cancellationToken);
    public Task AddAsync(DocumentModel model, CancellationToken cancellationToken) => dbContext.DocumentModels.AddAsync(model, cancellationToken).AsTask();
    public Task SaveChangesAsync(CancellationToken cancellationToken) => dbContext.SaveChangesAsync(cancellationToken);
}
