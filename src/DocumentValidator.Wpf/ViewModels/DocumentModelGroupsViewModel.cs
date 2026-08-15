using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentValidator.Application.DocumentModels;
using DocumentValidator.Wpf.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DocumentValidator.Wpf.ViewModels;

public partial class DocumentModelGroupsViewModel : ObservableObject
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IDialogService _dialogs;

    public ObservableCollection<DocumentModelGroupItemViewModel> Items { get; } = [];
    [ObservableProperty] private string code = string.Empty;
    [ObservableProperty] private string description = string.Empty;
    [ObservableProperty] private bool isActive = true;
    [ObservableProperty] private DocumentModelGroupItemViewModel? selectedItem;

    public event Func<Task>? Changed;

    public DocumentModelGroupsViewModel(IServiceScopeFactory scopeFactory, IDialogService dialogs)
    {
        _scopeFactory = scopeFactory;
        _dialogs = dialogs;
    }

    public async Task LoadAsync()
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var groups = await scope.ServiceProvider.GetRequiredService<GetDocumentModelGroupsUseCase>().ExecuteAsync(CancellationToken.None);
        Items.Clear();
        foreach (var group in groups) Items.Add(new(group.Code, group.Description, group.IsActive));
    }

    partial void OnSelectedItemChanged(DocumentModelGroupItemViewModel? value)
    {
        if (value is null) return;
        Code = value.Code;
        Description = value.Description;
        IsActive = value.IsActive;
    }

    [RelayCommand] private async Task SaveAsync()
    {
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var input = new DocumentModelGroupInput(Code, Description, IsActive);
            if (SelectedItem is null) await scope.ServiceProvider.GetRequiredService<CreateDocumentModelGroupUseCase>().ExecuteAsync(input, CancellationToken.None);
            else await scope.ServiceProvider.GetRequiredService<UpdateDocumentModelGroupUseCase>().ExecuteAsync(SelectedItem.Code, input, CancellationToken.None);
            await LoadAsync();
            if (Changed is not null) await Changed.Invoke();
            Clear();
        }
        catch (Exception exception) { _dialogs.Error(exception.Message); }
    }

    [RelayCommand] private async Task DeactivateAsync()
    {
        if (SelectedItem is null) return;
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<DeactivateDocumentModelGroupUseCase>().ExecuteAsync(SelectedItem.Code, CancellationToken.None);
            await LoadAsync();
            if (Changed is not null) await Changed.Invoke();
            Clear();
        }
        catch (Exception exception) { _dialogs.Error(exception.Message); }
    }

    [RelayCommand] private void Clear() { SelectedItem = null; Code = Description = string.Empty; IsActive = true; }
}

public sealed record DocumentModelGroupItemViewModel(string Code, string Description, bool IsActive);
