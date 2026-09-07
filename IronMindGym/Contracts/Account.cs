using System.ComponentModel.DataAnnotations;
using IronMindGym.Models;

namespace IronMindGym.Contracts;

public sealed record ProfileSettings : AthleteBasics
{
    [Required(ErrorMessage = "Enter a username.")]
    [RegularExpression(AccountRules.UsernamePattern, ErrorMessage = AccountRules.UsernameMessage)]
    public string Username { get; init; } = string.Empty;

    [Range(AccountRules.MinAge, AccountRules.MaxAge, ErrorMessage = AccountRules.AgeMessage)]
    public int Age { get; init; }

    [Range(500, 10000, ErrorMessage = "The calorie target must be between 500 and 10000 kcal.")]
    public int? CalorieTarget { get; init; }

    [Range(1, 1000, ErrorMessage = "The protein target must be between 1 and 1000 g.")]
    public int? ProteinTarget { get; init; }

    [Range(1, 1000, ErrorMessage = "The fat target must be between 1 and 1000 g.")]
    public int? FatTarget { get; init; }

    [Range(1, 2000, ErrorMessage = "The carbohydrate target must be between 1 and 2000 g.")]
    public int? CarbsTarget { get; init; }

    [EnumDataType(typeof(EnergyEquation), ErrorMessage = "Choose an energy equation: none, male or female.")]
    public EnergyEquation EnergyEquation { get; init; } = EnergyEquation.None;
}
