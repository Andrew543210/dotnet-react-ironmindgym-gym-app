namespace IronMindGym.Tests;

internal static class Journal
{
    public static object Workout(params (int ExerciseId, double Kg, int Reps)[] sets) => new
    {
        durationMinutes = 45,
        reviewRating = 4,
        sets = sets.Select(s => new { exerciseId = s.ExerciseId, setTypeId = 1, weightKg = s.Kg, reps = s.Reps, restSeconds = 90 })
    };
}
