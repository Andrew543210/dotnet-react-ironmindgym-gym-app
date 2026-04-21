using System.Linq.Expressions;
using IronMindGym.Contracts;
using IronMindGym.Localization;
using IronMindGym.Models;

namespace IronMindGym.Services;

// A workout is named after its training day; one logged without a split has the general name.
public static class WorkoutNames
{
    public const string GeneralDayName = "Training Day";

    public static string Of(string? workoutName, string? workoutNameUk) => workoutName is null
        ? Localized.Pick(GeneralDayName, "Тренувальний день")
        : Localized.Pick(workoutName, workoutNameUk);

    public static readonly Expression<Func<WorkoutSession, WorkoutSessionListItem>> ListItem = s => new WorkoutSessionListItem
    {
        Id = s.Id,
        SessionDate = s.SessionDate,
        Name = Of(s.SplitDay!.WorkoutName, s.SplitDay.WorkoutNameUk),
        DurationMinutes = s.DurationMinutes
    };
}
