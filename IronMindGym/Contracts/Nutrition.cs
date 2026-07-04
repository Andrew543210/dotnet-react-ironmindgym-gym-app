namespace IronMindGym.Contracts;

public sealed record NutritionLogEntry(DateOnly Date, double CaloriesKcal, double ProteinG, double FatG, double CarbsG);

public enum TargetSource
{
    NotSet,
    Personal,
    Remainder
}

public sealed record NutritionTarget(double Value, TargetSource Source);

public sealed record NutritionAdvice(
    NutritionTarget Calories,
    NutritionTarget Protein,
    NutritionTarget Fat,
    NutritionTarget Carbs,
    int TargetsSet,
    int TargetsMatched,
    int Score,
    bool TargetsExceedEnergy,
    double MacroEnergyKcal,
    bool MacrosDisagreeWithEnergy,
    int WeekDaysLogged,
    double WeekAverageKcal);
