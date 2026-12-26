using System.ComponentModel.DataAnnotations;
using IronMindGym.Models;

namespace IronMindGym.Contracts;

public sealed record LoginRequest
{
    [Required(ErrorMessage = "Enter your email."), EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [MaxLength(AccountRules.EmailMaxLength, ErrorMessage = AccountRules.EmailTooLongMessage)]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = "Enter your password."), MaxLength(AccountRules.PasswordMaxLength, ErrorMessage = AccountRules.PasswordTooLongMessage)]
    public string Password { get; init; } = string.Empty;

    public bool RememberMe { get; init; }
}

public sealed record RegisterRequest
{
    [Required(ErrorMessage = "Enter a username.")]
    [RegularExpression(AccountRules.UsernamePattern, ErrorMessage = AccountRules.UsernameMessage)]
    public string Username { get; init; } = string.Empty;

    [Required(ErrorMessage = "Enter your email."), EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [MaxLength(AccountRules.EmailMaxLength, ErrorMessage = AccountRules.EmailTooLongMessage)]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = "Enter your age.")]
    [Range(AccountRules.MinAge, AccountRules.MaxAge, ErrorMessage = AccountRules.AgeMessage)]
    public int? Age { get; init; }

    [Required(ErrorMessage = "Enter a password.")]
    [MinLength(AccountRules.PasswordMinLength, ErrorMessage = AccountRules.PasswordTooShortMessage)]
    [MaxLength(AccountRules.PasswordMaxLength, ErrorMessage = AccountRules.PasswordTooLongMessage)]
    public string Password { get; init; } = string.Empty;

    [Required(ErrorMessage = "Repeat the password."), Compare(nameof(Password), ErrorMessage = "Passwords must match.")]
    public string ConfirmPassword { get; init; } = string.Empty;

    [MaxLength(64, ErrorMessage = "Time zone names are limited to 64 characters.")]
    public string? TimeZone { get; init; }
}

public sealed record CsrfTokenResponse(string Token, int? UserId);

public sealed record SessionResponse(int Id, string Username, string Email, string TimeZone, bool SetupComplete, Language? Language);
