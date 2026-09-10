using IronMindGym.Models;

namespace IronMindGym.Contracts;

public sealed record DataExport(
    DateTime ExportedAtUtc,
    ExportedAccount Account,
    ExportedTargets? NutritionTargets,
    ExportedPlan? Plan,
    ExportedLifts? StartingLifts,
    List<ExportedWeighIn> Weight,
    List<ExportedNutritionDay> Nutrition,
    List<ExportedWorkout> Workouts,
    List<ExportedProgress> Progress,
    List<ExportedGoal> Goals,
    List<ExportedComment> Comments);

public sealed record ExportedAccount(string Username, string Email, int Age, double? HeightCm, string? TimeZone);

public sealed record ExportedTargets(EnergyEquation EnergyEquation, int? CaloriesKcal, int? ProteinG, int? FatG, int? CarbsG);

public sealed record ExportedPlan(string Split, int WorkoutsPerWeek);

public sealed record ExportedLifts(double BenchPressKg, double SquatKg, double DeadliftKg);

public sealed record ExportedWeighIn(DateOnly Date, double ValueKg);

public sealed record ExportedNutritionDay(DateOnly Date, double CaloriesKcal, double ProteinG, double FatG, double CarbsG);

public sealed record ExportedWorkout(string Name, DateTime SessionDate, int DurationMinutes, int? Rating, string? Notes, List<ExportedExercise> Exercises);

public sealed record ExportedExercise(string Name, List<ExportedSet> Sets);

public sealed record ExportedSet(int SetNumber, string SetType, double WeightKg, int Reps, int DurationSeconds, int Intensity, int RestSeconds);

public sealed record ExportedProgress(
    string Name,
    double InitialWeightKg,
    double CurrentWeightKg,
    int InitialReps,
    int CurrentReps,
    int InitialDurationSeconds,
    int CurrentDurationSeconds,
    int InitialIntensity,
    int CurrentIntensity);

public sealed record ExportedGoal(string Title, DateOnly Deadline, bool IsCompleted);

public sealed record ExportedComment(DateTime WrittenAt, string Text);
