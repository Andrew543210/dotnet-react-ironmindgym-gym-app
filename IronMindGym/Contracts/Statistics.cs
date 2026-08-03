namespace IronMindGym.Contracts;

public sealed record PersonalRecordItem
{
    public string MuscleGroupName { get; init; } = string.Empty;
    public string MuscleSubGroupName { get; init; } = string.Empty;
    public string ExerciseName { get; init; } = string.Empty;
    public double MaxWeightKg { get; init; }
    public DateTime AchievedAt { get; init; }
}
