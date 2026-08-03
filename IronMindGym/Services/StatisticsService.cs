using IronMindGym.Contracts;
using IronMindGym.Data;
using IronMindGym.Localization;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Services;

public sealed class StatisticsService(IronMindDbContext db)
{
    public async Task<List<PersonalRecordItem>> RecordsAsync(int userId, CancellationToken cancellationToken)
    {
        var records = await db.PersonalRecords.AsNoTracking()
            .Where(pr => pr.UserId == userId)
            .Select(pr => new PersonalRecordItem
            {
                MuscleGroupName = Localized.Pick(pr.Exercise.MuscleSubGroup.MuscleGroup.Name, pr.Exercise.MuscleSubGroup.MuscleGroup.NameUk),
                MuscleSubGroupName = Localized.Pick(pr.Exercise.MuscleSubGroup.Name, pr.Exercise.MuscleSubGroup.NameUk),
                ExerciseName = Localized.Pick(pr.Exercise.Name, pr.Exercise.NameUk),
                MaxWeightKg = pr.MaxWeightKg,
                AchievedAt = pr.AchievedAt
            })
            .ToListAsync(cancellationToken);
        return records
            .OrderBy(pr => pr.MuscleGroupName, Localized.Order)
            .ThenBy(pr => pr.MuscleSubGroupName, Localized.Order)
            .ThenBy(pr => pr.ExerciseName, Localized.Order)
            .ToList();
    }
}
