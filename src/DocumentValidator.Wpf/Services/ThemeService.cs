using Microsoft.Win32;
using System.Windows;

namespace DocumentValidator.Wpf.Services;

public interface IThemeService
{
    bool IsDarkTheme { get; }

    void Initialize();

    void ToggleTheme();
}

public sealed class ThemeService : IThemeService
{
    private const string LightThemePath = "Themes/LightTheme.xaml";
    private const string DarkThemePath = "Themes/DarkTheme.xaml";
    private const string PersonalizeRegistryPath =
        @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

    public bool IsDarkTheme { get; private set; }

    public void Initialize()
    {
        var appsUseLightTheme = Registry.GetValue(
            PersonalizeRegistryPath,
            "AppsUseLightTheme",
            defaultValue: 1);

        IsDarkTheme = appsUseLightTheme is int value && value == 0;
        ApplyTheme();
    }

    public void ToggleTheme()
    {
        IsDarkTheme = !IsDarkTheme;
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        var resources = System.Windows.Application.Current.Resources.MergedDictionaries;
        var currentTheme = resources.FirstOrDefault(dictionary =>
            dictionary.Source?.OriginalString.EndsWith("Theme.xaml", StringComparison.OrdinalIgnoreCase) == true);

        if (currentTheme is not null)
        {
            resources.Remove(currentTheme);
        }

        resources.Insert(0, new ResourceDictionary
        {
            Source = new Uri(IsDarkTheme ? DarkThemePath : LightThemePath, UriKind.Relative)
        });
    }
}
