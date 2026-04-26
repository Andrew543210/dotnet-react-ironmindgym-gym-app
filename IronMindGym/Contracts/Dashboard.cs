namespace IronMindGym.Contracts;

public sealed record RankStep
{
    public string Name { get; init; } = string.Empty;
    public double MinStrengthCoefficient { get; init; }
    public bool IsCurrent { get; init; }
}

public sealed record DashboardResponse(
    string Username,
    double? WeightKg,
    int TotalWorkouts,
    NutritionTotalsResponse? TodayNutrition,
    List<GoalResponse> Goals,
    List<WorkoutSessionListItem> RecentWorkouts,
    string RankName,
    double StrengthCoefficient,
    double RankPositionPercent,
    List<RankStep> RankSteps,
    int PlannedWorkoutsPerWeek,
    int CompletedThisWeek);

public sealed record NutritionTotalsResponse(double CaloriesKcal, double ProteinG, double FatG, double CarbsG);
