namespace IronMindGym.Localization;

// Services write their messages in English and use them as keys; a Ukrainian request gets these texts.
public static class ServerMessages
{
    private static readonly Dictionary<string, string> Ukrainian = new(StringComparer.Ordinal)
    {
        [InvalidInput] = "Дані запиту некоректні.",
        [UnverifiedRequest] = "Не вдалося перевірити запит. Оновіть сторінку й спробуйте ще раз.",
    };

    public const string InvalidInput = "The input was not valid.";
    public const string UnverifiedRequest = "The request could not be verified. Reload the page and try again.";

    public static IReadOnlyCollection<string> English => Ukrainian.Keys;

    public static string Translate(string english) =>
        Localized.IsUkrainian && Ukrainian.TryGetValue(english, out var ukrainian) ? ukrainian : english;

    public static void TranslateErrors(IDictionary<string, string[]> errors)
    {
        foreach (var (field, messages) in errors)
            errors[field] = [.. messages.Select(Translate)];
    }
}
