using System.Globalization;

namespace IronMindGym.Localization;

public static class Localized
{
    public static bool IsUkrainian => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "uk";

    public static StringComparer Order => StringComparer.Create(CultureInfo.CurrentUICulture, ignoreCase: true);
}
