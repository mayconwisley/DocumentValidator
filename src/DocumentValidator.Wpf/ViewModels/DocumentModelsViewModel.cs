using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentValidator.Application.DocumentModels;
using Microsoft.Extensions.DependencyInjection;
using DocumentValidator.Wpf.Services;

namespace DocumentValidator.Wpf.ViewModels;

public partial class DocumentModelsViewModel : ObservableObject
{
    private readonly IServiceScopeFactory _scopeFactory; private readonly IDialogService _dialogs;
    public ObservableCollection<DocumentModelItemViewModel> Items { get; } = [];
    [ObservableProperty] private string code = string.Empty;
    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private bool isRequired = true;
    [ObservableProperty] private int expectedOccurrences = 1;
    [ObservableProperty] private string? contentSignature;
    [ObservableProperty] private bool isActive = true;
    [ObservableProperty] private DocumentModelItemViewModel? selectedItem;
    public DocumentModelsViewModel(IServiceScopeFactory scopeFactory, IDialogService dialogs) { _scopeFactory = scopeFactory; _dialogs = dialogs; }
    public async Task LoadAsync()
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var models = await scope.ServiceProvider.GetRequiredService<GetDocumentModelsUseCase>().ExecuteAsync(CancellationToken.None);
        Items.Clear(); foreach (var model in models) Items.Add(new(model.Code, model.Name, model.IsRequired, model.ExpectedOccurrences, model.ContentSignature, model.IsActive));
    }
    partial void OnSelectedItemChanged(DocumentModelItemViewModel? value) { if (value is null) return; Code = value.Code; Name = value.Name; IsRequired = value.IsRequired; ExpectedOccurrences = value.ExpectedOccurrences; ContentSignature = value.ContentSignature; IsActive = value.IsActive; }
    [RelayCommand] private async Task SaveAsync()
    {
        try { await using var scope = _scopeFactory.CreateAsyncScope(); var displayName = string.IsNullOrWhiteSpace(Name) ? Code : Name; var input = new DocumentModelInput(Code, displayName, IsRequired, ExpectedOccurrences, ContentSignature, IsActive); if (SelectedItem is null) await scope.ServiceProvider.GetRequiredService<CreateDocumentModelUseCase>().ExecuteAsync(input, CancellationToken.None); else await scope.ServiceProvider.GetRequiredService<UpdateDocumentModelUseCase>().ExecuteAsync(SelectedItem.Code, input, CancellationToken.None); await LoadAsync(); Clear(); }
        catch (Exception exception) { _dialogs.Error(exception.Message); }
    }
    [RelayCommand] private async Task DeactivateAsync() { if (SelectedItem is null) return; try { await using var scope = _scopeFactory.CreateAsyncScope(); await scope.ServiceProvider.GetRequiredService<DeactivateDocumentModelUseCase>().ExecuteAsync(SelectedItem.Code, CancellationToken.None); await LoadAsync(); Clear(); } catch (Exception exception) { _dialogs.Error(exception.Message); } }
    [RelayCommand] private void Clear() { SelectedItem = null; Code = Name = string.Empty; IsRequired = true; ExpectedOccurrences = 1; ContentSignature = null; IsActive = true; }
}
public sealed record DocumentModelItemViewModel(string Code, string Name, bool IsRequired, int ExpectedOccurrences, string? ContentSignature, bool IsActive);
