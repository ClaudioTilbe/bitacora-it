using System;
using System.Linq;
using System.Windows;

namespace Calendario.Services;

public static class ThemeService
{
    public static bool IsDarkMode { get; private set; }

    public static void ApplyTheme(bool darkMode)
    {
        string themeName = darkMode ? "Dark" : "Light";

        var dictionaries =
            Application.Current.Resources.MergedDictionaries;

        var currentTheme = dictionaries.FirstOrDefault(
            dictionary =>
                dictionary.Source != null &&
                dictionary.Source.OriginalString.Contains(
                    "Resources/Themes/",
                    StringComparison.OrdinalIgnoreCase));

        var newTheme = new ResourceDictionary
        {
            Source = new Uri(
                $"Resources/Themes/{themeName}.xaml",
                UriKind.Relative)
        };

        if (currentTheme != null)
        {
            int index = dictionaries.IndexOf(currentTheme);

            dictionaries[index] = newTheme;
        }
        else
        {
            dictionaries.Insert(0, newTheme);
        }

        IsDarkMode = darkMode;
    }

    public static void ToggleTheme()
    {
        ApplyTheme(!IsDarkMode);
    }
}