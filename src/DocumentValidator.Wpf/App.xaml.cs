using System.IO;
using System.Windows;
using DocumentValidator.Application.DocumentModels;
using DocumentValidator.Application.Validation;
using DocumentValidator.Infrastructure;
using DocumentValidator.Infrastructure.Persistence;
using DocumentValidator.Wpf.Services;
using DocumentValidator.Wpf.ViewModels;
using DocumentValidator.Wpf.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DocumentValidator.Wpf;

public partial class App : System.Windows.Application
{
    private ServiceProvider? _services;
    private async void Application_Startup(object sender, StartupEventArgs e)
    {
        var dataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
        Directory.CreateDirectory(dataDirectory);
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddLogging(builder => builder.AddDebug());
        serviceCollection.AddDocumentValidatorInfrastructure(Path.Combine(dataDirectory, "document-validator.db"));
        serviceCollection.AddSingleton<IFolderPickerService, FolderPickerService>();
        serviceCollection.AddSingleton<IDialogService, DialogService>();
        serviceCollection.AddSingleton<IThemeService, ThemeService>();
        serviceCollection.AddTransient<DocumentModelIdentifier>();
        serviceCollection.AddTransient<MergedPdfValidator>();
        serviceCollection.AddTransient<ValidateFolderUseCase>();
        serviceCollection.AddTransient<ValidateRootDirectoryUseCase>();
        serviceCollection.AddTransient<GetDocumentModelsUseCase>();
        serviceCollection.AddTransient<CreateDocumentModelUseCase>();
        serviceCollection.AddTransient<UpdateDocumentModelUseCase>();
        serviceCollection.AddTransient<DeactivateDocumentModelUseCase>();
        serviceCollection.AddTransient<GetDocumentModelGroupsUseCase>();
        serviceCollection.AddTransient<CreateDocumentModelGroupUseCase>();
        serviceCollection.AddTransient<UpdateDocumentModelGroupUseCase>();
        serviceCollection.AddTransient<DeactivateDocumentModelGroupUseCase>();
        serviceCollection.AddSingleton<MainViewModel>();
        _services = serviceCollection.BuildServiceProvider();
        try
        {
            _services.GetRequiredService<IThemeService>().Initialize();
            await using var scope = _services.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<DocumentValidatorDbContext>().Database.MigrateAsync();
            new MainWindow(_services.GetRequiredService<MainViewModel>()).Show();
        }
        catch (Exception exception)
        {
            MessageBox.Show($"Não foi possível inicializar a aplicação.\n{exception.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(-1);
        }
    }
    protected override void OnExit(ExitEventArgs e) { _services?.Dispose(); base.OnExit(e); }
}
