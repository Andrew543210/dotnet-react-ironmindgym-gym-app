namespace IronMindGym.Localization;

// Services write their messages in English and use them as keys; a Ukrainian request gets these texts.
public static class ServerMessages
{
    private static readonly Dictionary<string, string> Ukrainian = new(StringComparer.Ordinal)
    {
        ["Invalid email or password."] = "Неправильна пошта або пароль.",
        ["A user with this email already exists."] = "Користувач із такою поштою вже існує.",
        ["This username is already taken."] = "Це ім’я користувача вже зайняте.",
        ["Email or username is already registered."] = "Ця пошта або ім’я користувача вже зареєстровані.",
        ["Enter your email."] = "Введіть електронну пошту.",
        ["Enter a valid email address."] = "Введіть коректну адресу електронної пошти.",
        ["Emails are limited to 120 characters."] = "Адреса пошти — не довше 120 символів.",
        ["Enter your password."] = "Введіть пароль.",
        ["Enter a password."] = "Введіть пароль.",
        ["Use a password of at least 10 characters."] = "Пароль має містити щонайменше 10 символів.",
        ["This password is easy to guess. Choose a less common one."] = "Цей пароль легко вгадати. Оберіть менш поширений.",
        ["Passwords are limited to 128 characters."] = "Пароль — не довше 128 символів.",
        ["Repeat the password."] = "Повторіть пароль.",
        ["Passwords must match."] = "Паролі мають збігатися.",
        ["Enter a username."] = "Введіть ім’я користувача.",
        ["Use 2–50 letters, numbers, underscores, dots or hyphens."] = "Використовуйте 2–50 латинських літер, цифр, підкреслень, крапок або дефісів.",
        ["Enter your age."] = "Введіть вік.",
        ["Age must be between 12 and 100."] = "Вік має бути від 12 до 100.",
        ["Time zone names are limited to 64 characters."] = "Назва часового поясу — не довше 64 символів.",

        ["The text contains a character that cannot be stored."] = "Текст містить символ, який неможливо зберегти.",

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
