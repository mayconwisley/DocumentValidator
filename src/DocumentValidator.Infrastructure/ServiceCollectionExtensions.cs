using DocumentValidator.Application.Abstractions;
using DocumentValidator.Infrastructure.FileSystem;
using DocumentValidator.Infrastructure.Pdf;
using DocumentValidator.Infrastructure.Persistence;
using DocumentValidator.Infrastructure.Persistence.Repositories;
using DocumentValidator.Infrastructure.Reports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DocumentValidator.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDocumentValidatorInfrastructure(this IServiceCollection services, string databasePath)
    {
        services.AddDbContext<DocumentValidatorDbContext>(options => options.UseSqlite($"Data Source={databasePath}"));
        services.AddScoped<IDocumentModelRepository, DocumentModelRepository>();
        services.AddScoped<IDocumentModelGroupRepository, DocumentModelGroupRepository>();
        services.AddSingleton<IDirectoryScanner, DirectoryScanner>();
        services.AddSingleton<IPdfDocumentReader, PdfDocumentReader>();
        services.AddSingleton<IValidationReportExporter, CsvValidationReportExporter>();
        return services;
    }
}
