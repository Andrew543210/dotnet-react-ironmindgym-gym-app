using IronMindGym.Models;

namespace IronMindGym.Services;

// The coefficient is the bench press, squat and deadlift total per kg of bodyweight. Every step of the scale
// has the same width, whatever its coefficient range.
public static class StrengthRanks
{
    public static readonly (string Name, string NameUk, double MinStrengthCoefficient)[] Ladder =
    [
        ("Noodle Nomad", "Макаронний мандрівник", 0.0),
        ("Couch Crusader", "Диванний хрестоносець", 0.5),
        ("Barbell Intern", "Стажер штанги", 1.0),
        ("Dumbbell Bard", "Гантельний бард", 1.5),
        ("Iron Squire", "Залізний зброєносець", 2.0),
        ("Steel Disciple", "Сталевий учень", 2.5),
        ("Gym Centurion", "Центуріон залу", 3.0),
        ("Berserker Prime", "Верховний берсерк", 3.5),
        ("Titanium Overlord", "Титановий володар", 4.0),
        ("Celestial Colossus", "Небесний колос", 4.5),
        ("Omnipotent Origin", "Всемогутнє першоджерело", 5.0)
    ];

    private static readonly StrengthRank StartingRank = new()
    {
        Name = Ladder[0].Name,
        NameUk = Ladder[0].NameUk,
        MinStrengthCoefficient = Ladder[0].MinStrengthCoefficient
    };

    public static double Coefficient(InitialBenchmarks? lifts, double? bodyweightKg) =>
        lifts is null || bodyweightKg is not > 0
            ? 0
            : Math.Round((lifts.BenchPressKg + lifts.SquatKg + lifts.DeadliftKg) / bodyweightKg.Value, 2);

    public static StrengthRank RankOf(IEnumerable<StrengthRank> ladder, double coefficient) =>
        ladder.OrderByDescending(r => r.MinStrengthCoefficient).FirstOrDefault(r => coefficient >= r.MinStrengthCoefficient)
        ?? StartingRank;

    public static double ScalePosition(double coefficient, IReadOnlyList<StrengthRank> ladder)
    {
        if (ladder.Count <= 1)
            return 0;
        var sorted = ladder.OrderBy(r => r.MinStrengthCoefficient).ToList();
        if (coefficient <= sorted[0].MinStrengthCoefficient)
            return 0;
        var steps = sorted.Count - 1;
        for (var i = 0; i < steps; i++)
        {
            var left = sorted[i].MinStrengthCoefficient;
            var right = sorted[i + 1].MinStrengthCoefficient;
            if (coefficient <= right)
            {
                var withinStep = right <= left ? 0 : (coefficient - left) / (right - left);
                return Math.Clamp((i + withinStep) / steps * 100.0, 0, 100);
            }
        }
        return 100;
    }
}
