using DocumentValidator.Domain.DocumentModels;
using DocumentValidator.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DocumentValidator.Application.Tests;

public sealed class DocumentModelGroupPersistenceTests
{
    [Fact]
    public async Task Migrate_PersisteModeloEmMaisDeUmGrupo()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.db");

        try
        {
            var options = new DbContextOptionsBuilder<DocumentValidatorDbContext>()
                .UseSqlite($"Data Source={databasePath};Pooling=False")
                .Options;

            await using (var dbContext = new DocumentValidatorDbContext(options))
            {
                await dbContext.Database.MigrateAsync();
                var admission = DocumentModelGroup.Create("001", "Documentos admissionais");
                var termination = DocumentModelGroup.Create("002", "Documentos rescisórios");
                var model = DocumentModel.Create("FPDO100", "Contrato", true, 1, null);
                model.SetGroups([admission, termination]);

                dbContext.Add(model);
                await dbContext.SaveChangesAsync();
            }

            await using (var verificationContext = new DocumentValidatorDbContext(options))
            {
                var persisted = await verificationContext.DocumentModels.Include(x => x.Groups).SingleAsync();

                Assert.Equal(["001", "002"], persisted.Groups.Select(x => x.Code).Order().ToArray());
            }
        }
        finally
        {
            if (File.Exists(databasePath)) File.Delete(databasePath);
        }
    }
}
