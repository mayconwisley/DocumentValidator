using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentValidator.Application.Abstractions;
using DocumentValidator.Application.Validation;
using DocumentValidator.Domain.Validation;
using DocumentValidator.Wpf.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DocumentValidator.Wpf.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IServiceScopeFactory _scopeFactory; private readonly IFolderPickerService _picker; private readonly IDialogService _dialogs;
    private CancellationTokenSource? _cancellationTokenSource;
    public ObservableCollection<FolderValidationItemViewModel> Results { get; } = [];
    public DocumentModelsViewModel DocumentModels { get; }
    [ObservableProperty] private string rootPath = string.Empty;
    [ObservableProperty] private bool isAnalyzing;
    [ObservableProperty] private int analyzedFolders;
    [ObservableProperty] private int completeFolders;
    [ObservableProperty] private int incompleteFolders;
    [ObservableProperty] private int divergentFolders;
    [ObservableProperty] private int errorFolders;
    [ObservableProperty] private string totalTime = "-";
    [ObservableProperty] private string progressText = "Pronto para analisar.";
    public MainViewModel(IServiceScopeFactory scopeFactory, IFolderPickerService picker, IDialogService dialogs) { _scopeFactory = scopeFactory; _picker = picker; _dialogs = dialogs; DocumentModels = new(scopeFactory, dialogs); }
    public async Task InitializeAsync() => await DocumentModels.LoadAsync();
    [RelayCommand] private void SelectFolder() { var selected = _picker.SelectFolder(); if (selected is not null) RootPath = selected; }
    [RelayCommand(CanExecute = nameof(CanAnalyze))] private async Task AnalyzeAsync()
    {
        if (!Directory.Exists(RootPath)) { _dialogs.Error("Selecione uma pasta raiz válida."); return; }
        IsAnalyzing = true; AnalyzeCommand.NotifyCanExecuteChanged(); Results.Clear(); ResetSummary(); _cancellationTokenSource = new(); var stopwatch = Stopwatch.StartNew();
        try
        {
            var progress = new Progress<RootValidationProgress>(value => { Results.Add(new(value.Result)); AnalyzedFolders = value.CompletedFolders; ProgressText = $"Analisadas {value.CompletedFolders} de {value.TotalFolders} pastas."; });
            await using var scope = _scopeFactory.CreateAsyncScope();
            var validated = await scope.ServiceProvider.GetRequiredService<ValidateRootDirectoryUseCase>().ExecuteAsync(RootPath, progress, _cancellationTokenSource.Token);
            Results.Clear(); foreach (var item in validated) Results.Add(new(item));
            CompleteFolders = validated.Count(x => x.Status == FolderValidationStatus.Complete); IncompleteFolders = validated.Count(x => x.Status == FolderValidationStatus.Incomplete); DivergentFolders = validated.Count(x => x.Status == FolderValidationStatus.Divergent); ErrorFolders = validated.Count(x => x.Status == FolderValidationStatus.Error); AnalyzedFolders = validated.Count; ProgressText = "Análise concluída.";
        }
        catch (OperationCanceledException) { ProgressText = "Análise cancelada."; }
        catch (Exception exception) { _dialogs.Error($"Falha ao analisar a pasta: {exception.Message}"); ProgressText = "Análise interrompida por erro."; }
        finally { stopwatch.Stop(); TotalTime = stopwatch.Elapsed.ToString(@"mm\:ss"); IsAnalyzing = false; _cancellationTokenSource.Dispose(); _cancellationTokenSource = null; AnalyzeCommand.NotifyCanExecuteChanged(); }
    }
    private bool CanAnalyze() => !IsAnalyzing;
    [RelayCommand] private void Cancel() => _cancellationTokenSource?.Cancel();
    [RelayCommand] private async Task ExportCsvAsync()
    {
        if (Results.Count == 0) { _dialogs.Information("Não há resultados para exportar."); return; }
        var path = _picker.SelectCsvPath(); if (path is null) return;
        try { await using var scope = _scopeFactory.CreateAsyncScope(); var values = Results.Select(x => x.Result).ToArray(); await scope.ServiceProvider.GetRequiredService<IValidationReportExporter>().ExportAsync(path, values, CancellationToken.None); _dialogs.Information("CSV exportado com sucesso."); } catch (Exception exception) { _dialogs.Error($"Falha ao exportar CSV: {exception.Message}"); }
    }
    private void ResetSummary() { AnalyzedFolders = CompleteFolders = IncompleteFolders = DivergentFolders = ErrorFolders = 0; TotalTime = "-"; ProgressText = "Iniciando análise..."; }
}
