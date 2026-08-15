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
    private IReadOnlyList<DocumentModelItemViewModel> _allItems = [];
    public ObservableCollection<DocumentModelItemViewModel> Items { get; } = [];
    public ObservableCollection<DocumentModelGroupSelectionItemViewModel> AvailableGroups { get; } = [];
    public DocumentModelGroupsViewModel? Groups { get; set; }
    [ObservableProperty] private string code = string.Empty;
    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private bool isRequired = true;
    [ObservableProperty] private int expectedOccurrences = 1;
    [ObservableProperty] private string? contentSignature;
    [ObservableProperty] private bool isActive = true;
    [ObservableProperty] private DocumentModelItemViewModel? selectedItem;
    [ObservableProperty] private DocumentModelGroupSelectionItemViewModel? selectedGroup;
    public DocumentModelsViewModel(IServiceScopeFactory scopeFactory, IDialogService dialogs) { _scopeFactory = scopeFactory; _dialogs = dialogs; }
    public async Task LoadAsync()
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var modelsUseCase = scope.ServiceProvider.GetRequiredService<GetDocumentModelsUseCase>();
        var groupsUseCase = scope.ServiceProvider.GetRequiredService<GetDocumentModelGroupsUseCase>();
        var models = await modelsUseCase.ExecuteAsync(CancellationToken.None);
        var groups = await groupsUseCase.GetActiveAsync(CancellationToken.None);
        var selectedGroupCode = SelectedGroup?.Code;
        _allItems = models.Select(model => new DocumentModelItemViewModel(
            model.Code,
            model.Name,
            model.IsRequired,
            model.ExpectedOccurrences,
            model.ContentSignature,
            model.Groups.Select(x => x.Id).ToArray(),
            model.Groups.Select(x => x.Code).ToArray(),
            model.IsActive)).ToArray();
        AvailableGroups.Clear();
        foreach (var group in groups)
            AvailableGroups.Add(new(group.Id, group.Code, group.Description));
        SelectedGroup = AvailableGroups.FirstOrDefault(group => string.Equals(group.Code, selectedGroupCode, StringComparison.OrdinalIgnoreCase))
            ?? AvailableGroups.FirstOrDefault();
        RefreshItems();
    }
    partial void OnSelectedItemChanged(DocumentModelItemViewModel? value)
    {
        if (value is null) return;
        Code = value.Code; Name = value.Name; IsRequired = value.IsRequired; ExpectedOccurrences = value.ExpectedOccurrences; ContentSignature = value.ContentSignature; IsActive = value.IsActive;
    }
    partial void OnSelectedGroupChanged(DocumentModelGroupSelectionItemViewModel? value)
    {
        RefreshItems();
        Clear();
    }
    [RelayCommand] private async Task SaveAsync()
    {
        try
        {
            if (SelectedGroup is null) throw new InvalidOperationException("Cadastre e selecione um grupo antes de cadastrar os modelos.");
            await using var scope = _scopeFactory.CreateAsyncScope();
            var displayName = string.IsNullOrWhiteSpace(Name) ? Code : Name;
            var groupIds = SelectedItem is null
                ? new[] { SelectedGroup.Id }
                : SelectedItem.GroupIds.Append(SelectedGroup.Id).Distinct().ToArray();
            var input = new DocumentModelInput(Code, displayName, IsRequired, ExpectedOccurrences, ContentSignature, groupIds, IsActive);
            if (SelectedItem is null) await scope.ServiceProvider.GetRequiredService<CreateDocumentModelUseCase>().ExecuteAsync(input, CancellationToken.None);
            else await scope.ServiceProvider.GetRequiredService<UpdateDocumentModelUseCase>().ExecuteAsync(SelectedItem.Code, input, CancellationToken.None);
            await LoadAsync(); Clear();
        }
        catch (Exception exception) { _dialogs.Error(exception.Message); }
    }
    [RelayCommand] private async Task DeactivateAsync() { if (SelectedItem is null) return; try { await using var scope = _scopeFactory.CreateAsyncScope(); await scope.ServiceProvider.GetRequiredService<DeactivateDocumentModelUseCase>().ExecuteAsync(SelectedItem.Code, CancellationToken.None); await LoadAsync(); Clear(); } catch (Exception exception) { _dialogs.Error(exception.Message); } }
    [RelayCommand] private void Clear()
    {
        SelectedItem = null; Code = Name = string.Empty; IsRequired = true; ExpectedOccurrences = 1; ContentSignature = null; IsActive = true;
    }

    private void RefreshItems()
    {
        Items.Clear();
        if (SelectedGroup is null) return;
        foreach (var model in _allItems.Where(model => model.GroupIds.Count == 0 || model.GroupIds.Contains(SelectedGroup.Id)))
            Items.Add(model);
    }
}
public sealed record DocumentModelItemViewModel(string Code, string Name, bool IsRequired, int ExpectedOccurrences, string? ContentSignature, IReadOnlyList<Guid> GroupIds, IReadOnlyList<string> GroupCodes, bool IsActive)
{
    public string Groups => string.Join(", ", GroupCodes);
    public string Vinculo => GroupIds.Count == 0 ? "Sem grupo" : "Associado";
}

public sealed record DocumentModelGroupSelectionItemViewModel(Guid Id, string Code, string Description)
{
    public string DisplayName => string.IsNullOrWhiteSpace(Description) ? Code : $"{Code} - {Description}";
}
