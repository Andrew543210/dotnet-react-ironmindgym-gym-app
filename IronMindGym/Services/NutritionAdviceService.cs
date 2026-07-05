using IronMindGym.Contracts;
using IronMindGym.Models;

namespace IronMindGym.Services;

public sealed class NutritionProfileSnapshot
{
    public int? CalorieTarget { get; init; }
    public int? ProteinTarget { get; init; }
    public int? FatTarget { get; init; }
    public int? CarbsTarget { get; init; }
    public EnergyEquation EnergyEquation { get; init; } = EnergyEquation.None;
    public double? WeightKg { get; init; }
    public double? HeightCm { get; init; }
    public int? Age { get; init; }
    public int WorkoutsPerWeek { get; init; }
}

// Personal targets win. Adults with an energy equation get estimates: Mifflin–St Jeor BMR times an activity
// factor, protein and fat per kg of bodyweight and carbohydrates from the rest.
public static class NutritionAdviceService
{
    private const int KcalPerProteinGram = 4;
    private const int KcalPerFatGram = 9;
    private const int KcalPerCarbsGram = 4;
    private const double ProteinPerKg = 1.6;
    private const double FatPerKg = 0.8;
    private const double MatchTolerance = 0.1;
    private const double MacroEnergyToleranceKcal = 150;

    private static readonly NutritionTarget NotSet = new(0, TargetSource.NotSet);

    private sealed record EnergyEstimate(double BasalMetabolicRate, double ActivityFactor, double WeightKg);

    public static NutritionAdvice BuildAdvice(DailyNutrition day, NutritionProfileSnapshot profile, IReadOnlyList<DailyNutrition> recentLogs)
    {
        var estimate = EstimateEnergy(profile);
        var calories = Pick(profile.CalorieTarget, estimate?.BasalMetabolicRate * estimate?.ActivityFactor);
        var protein = Pick(profile.ProteinTarget, estimate?.WeightKg * ProteinPerKg);
        var fat = Pick(profile.FatTarget, estimate?.WeightKg * FatPerKg);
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
            EnergyEquation: estimate is null ? null : profile.EnergyEquation,
            BasalMetabolicRate: Math.Round(estimate?.BasalMetabolicRate ?? 0),
            ActivityMultiplier: estimate?.ActivityFactor ?? 0,
            TargetsSet: targetsSet,
            TargetsMatched: matched,
            Score: targetsSet == 0 ? 0 : matched * 100 / targetsSet,
            TargetsExceedEnergy: remainingEnergy < 0 && profile.CarbsTarget is null,
            MacroEnergyKcal: Math.Round(macroEnergy),
            MacrosDisagreeWithEnergy: Math.Abs(macroEnergy - day.CaloriesKcal) > MacroEnergyToleranceKcal,
            WeekDaysLogged: week.Count,
            WeekAverageKcal: week.Count > 0 ? Math.Round(week.Average(l => l.CaloriesKcal)) : 0);
    }

    private static EnergyEstimate? EstimateEnergy(NutritionProfileSnapshot profile)
    {
        if (profile is not { Age: >= 18 and var age, WeightKg: > 0 and var weightKg, HeightCm: > 0 and var heightCm })
            return null;
        int? sexConstant = profile.EnergyEquation switch
        {
            EnergyEquation.Male => 5,
            EnergyEquation.Female => -161,
            _ => null
        };
        return sexConstant is { } constant
            ? new(10 * weightKg + 6.25 * heightCm - 5 * age + constant, ActivityFactorFor(profile.WorkoutsPerWeek), weightKg)
            : null;
    }

    private static double ActivityFactorFor(int workoutsPerWeek) => workoutsPerWeek switch
    {
        <= 1 => 1.3,
        <= 3 => 1.5,
        <= 5 => 1.6,
        _ => 1.7
    };

    private static NutritionTarget Pick(int? personal, double? estimate)
    {
        if (personal is { } chosen)
            return new(chosen, TargetSource.Personal);
        return estimate is { } estimated ? new(Math.Round(estimated), TargetSource.Estimate) : NotSet;
    }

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
