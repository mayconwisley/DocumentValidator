using Microsoft.Win32;
using System.Windows;

namespace DocumentValidator.Wpf.Services;

public interface IFolderPickerService { string? SelectFolder(); string? SelectCsvPath(); }
public sealed class FolderPickerService : IFolderPickerService
{
    public string? SelectFolder()
    {
        var dialog = new OpenFolderDialog { Title = "Selecione a pasta raiz" };
        return dialog.ShowDialog() == true ? dialog.FolderName : null;
    }
    public string? SelectCsvPath() { var dialog = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", DefaultExt = ".csv", FileName = "validacao-documentos.csv" }; return dialog.ShowDialog() == true ? dialog.FileName : null; }
}
public interface IDialogService { void Error(string message); void Information(string message); }
public sealed class DialogService : IDialogService
{
    public void Error(string message) => MessageBox.Show(message, "Validador de Documentos", MessageBoxButton.OK, MessageBoxImage.Error);
    public void Information(string message) => MessageBox.Show(message, "Validador de Documentos", MessageBoxButton.OK, MessageBoxImage.Information);
}
