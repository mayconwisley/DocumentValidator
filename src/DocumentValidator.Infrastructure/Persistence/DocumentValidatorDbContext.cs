using DocumentValidator.Domain.DocumentModels;
using Microsoft.EntityFrameworkCore;

namespace DocumentValidator.Infrastructure.Persistence;

public sealed class DocumentValidatorDbContext(DbContextOptions<DocumentValidatorDbContext> options) : DbContext(options)
{
    public DbSet<DocumentModel> DocumentModels => Set<DocumentModel>();
    public DbSet<DocumentModelGroup> DocumentModelGroups => Set<DocumentModelGroup>();
    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.ApplyConfigurationsFromAssembly(typeof(DocumentValidatorDbContext).Assembly);
}
