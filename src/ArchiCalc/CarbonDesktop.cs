using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace ArchiCalc;

/// <summary>Carbon design values shared by the calculator window.</summary>
internal static class CarbonDesktop
{
    public static readonly Thickness ControlPadding = new(WorkspaceSpacing.Related, WorkspaceSpacing.Fine,
        WorkspaceSpacing.Related, WorkspaceSpacing.Fine);
    public static ResourceDictionary Resources => Microsoft.UI.Xaml.Application.Current.Resources;
    public static IDictionary<object, object> ThemeDictionaries => Resources.MergedDictionaries
        .Single(dictionary => dictionary.Source?.AbsolutePath == "/Carbon.WinUI.xaml").ThemeDictionaries;
    public static double BodySize => (double)Resources["EstiBodySize"];
    public static FontFamily Font => (FontFamily)Resources["EstiFont"];
}
