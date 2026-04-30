using System.ComponentModel.DataAnnotations;
using IronMindGym.Models;

namespace IronMindGym.Contracts;

public sealed record ProfileAchievement(string Name, string ConditionDescription, DateTime AchievedAt);

public sealed record LanguageRequest(
    [Required(ErrorMessage = "Choose English or Ukrainian.")] Language? Language);
