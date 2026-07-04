using IronMindGym.Contracts;
using IronMindGym.Models;

namespace IronMindGym.Services;

public sealed class NutritionProfileSnapshot
{
    public int? CalorieTarget { get; init; }
    public int? ProteinTarget { get; init; }
    public int? FatTarget { get; init; }
    public int? CarbsTarget { get; init; }
}

// Carbohydrates without a target of their own get the energy that protein and fat leave.
public static class NutritionAdviceService
{
    private const int KcalPerProteinGram = 4;
    private const int KcalPerFatGram = 9;
    private const int KcalPerCarbsGram = 4;
    private const double MatchTolerance = 0.1;
    private const double MacroEnergyToleranceKcal = 150;

    private static readonly NutritionTarget NotSet = new(0, TargetSource.NotSet);

    public static NutritionAdvice BuildAdvice(DailyNutrition day, NutritionProfileSnapshot profile, IReadOnlyList<DailyNutrition> recentLogs)
    {
        var calories = Pick(profile.CalorieTarget);
        var protein = Pick(profile.ProteinTarget);
        var fat = Pick(profile.FatTarget);
        var remainingEnergy = RemainingEnergy(calories, protein, fat);
        var carbs = CarbsTarget(profile.CarbsTarget, remainingEnergy);

        (double Logged, NutritionTarget Target)[] pairs =
            [(day.CaloriesKcal, calories), (day.ProteinG, protein), (day.FatG, fat), (day.CarbsG, carbs)];
        var targetsSet = pairs.Count(p => p.Target.Value > 0);
        var matched = pairs.Count(p => p.Target.Value > 0 && Math.Abs(p.Logged - p.Target.Value) <= p.Target.Value * MatchTolerance);
        var macroEnergy = day.ProteinG * KcalPerProteinGram + day.FatG * KcalPerFatGram + day.CarbsG * KcalPerCarbsGram;
        var week = recentLogs.Where(l => l.Date <= day.Date && l.Date >= day.Date.AddDays(-6)).ToList();

        return new NutritionAdvice(
            calories, protein, fat, carbs,
            TargetsSet: targetsSet,
            TargetsMatched: matched,
            Score: targetsSet == 0 ? 0 : matched * 100 / targetsSet,
            TargetsExceedEnergy: remainingEnergy < 0 && profile.CarbsTarget is null,
            MacroEnergyKcal: Math.Round(macroEnergy),
            MacrosDisagreeWithEnergy: Math.Abs(macroEnergy - day.CaloriesKcal) > MacroEnergyToleranceKcal,
            WeekDaysLogged: week.Count,
            WeekAverageKcal: week.Count > 0 ? Math.Round(week.Average(l => l.CaloriesKcal)) : 0);
    }

    private static NutritionTarget Pick(int? personal) =>
        personal is { } chosen ? new(chosen, TargetSource.Personal) : NotSet;

    // Null until all three targets are known, as there is nothing to subtract from.
    private static double? RemainingEnergy(NutritionTarget calories, NutritionTarget protein, NutritionTarget fat) =>
        calories.Value > 0 && protein.Value > 0 && fat.Value > 0
            ? calories.Value - protein.Value * KcalPerProteinGram - fat.Value * KcalPerFatGram
            : null;

    private static NutritionTarget CarbsTarget(int? personal, double? remainingEnergy)
    {
        if (personal is { } chosen)
            return new(chosen, TargetSource.Personal);
        return remainingEnergy is { } energy ? new(Math.Max(0, Math.Round(energy / KcalPerCarbsGram)), TargetSource.Remainder) : NotSet;
    }
}
