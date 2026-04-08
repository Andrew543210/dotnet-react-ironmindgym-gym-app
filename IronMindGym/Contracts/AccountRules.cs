namespace IronMindGym.Contracts;

// The rules registration, sign-in and the profile share, with the message of each.
internal static class AccountRules
{
    public const string UsernamePattern = "^[A-Za-z0-9_.-]{2,50}$";
    public const string UsernameMessage = "Use 2–50 letters, numbers, underscores, dots or hyphens.";

    public const int EmailMaxLength = 120;
    public const string EmailTooLongMessage = "Emails are limited to 120 characters.";

    public const int PasswordMinLength = 10;
    public const int PasswordMaxLength = 128;
    public const string PasswordTooShortMessage = "Use a password of at least 10 characters.";
    public const string PasswordTooLongMessage = "Passwords are limited to 128 characters.";

    public const int MinAge = 12;
    public const int MaxAge = 100;
    public const string AgeMessage = "Age must be between 12 and 100.";
}
