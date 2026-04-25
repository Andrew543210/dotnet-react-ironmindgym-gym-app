using IronMindGym.Models;

namespace IronMindGym.Services;

public sealed record AthleteStrength(double? BodyweightKg, double Coefficient, StrengthRank Rank, IReadOnlyList<StrengthRank> Ladder);

public sealed class StrengthService
{
}
