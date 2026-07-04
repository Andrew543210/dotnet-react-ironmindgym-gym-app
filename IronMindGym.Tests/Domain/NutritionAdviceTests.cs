using IronMindGym.Contracts;
using IronMindGym.Models;
using IronMindGym.Services;

namespace IronMindGym.Tests.Domain;

public class NutritionAdviceTests
{
    private static NutritionAdvice For(NutritionProfileSnapshot profile, DailyNutrition? day = null, params DailyNutrition[] recent) =>
        NutritionAdviceService.BuildAdvice(day ?? new DailyNutrition { Date = new DateOnly(2026, 11, 20) }, profile, recent);

    [Theory]
    [InlineData(null, null)]
    [InlineData(100, null)]
    [InlineData(null, 60)]
    public void PartialPersonalTargetsDoNotInventCarbohydrates(int? protein, int? fat)
    {
        var advice = For(new NutritionProfileSnapshot { CalorieTarget = 2000, ProteinTarget = protein, FatTarget = fat });

        Assert.Equal(new NutritionTarget(0, TargetSource.NotSet), advice.Carbs);
    }

    [Fact]
    public void ProteinAndFatAboveTheEnergyTargetAreFlagged()
    {
        Assert.Equal(new NutritionTarget(220, TargetSource.Remainder), For(new NutritionProfileSnapshot { CalorieTarget = 2000, ProteinTarget = 100, FatTarget = 80 }).Carbs);

        var overBudget = For(new NutritionProfileSnapshot { CalorieTarget = 500, ProteinTarget = 100, FatTarget = 80 });

        Assert.Equal(new NutritionTarget(0, TargetSource.Remainder), overBudget.Carbs);
        Assert.True(overBudget.TargetsExceedEnergy);
    }

    [Fact]
    public void TheDayMatchesTargetsWithinTenPercentAndChecksItsMacros()
    {
        var profile = new NutritionProfileSnapshot { CalorieTarget = 2000, ProteinTarget = 150, FatTarget = 70, CarbsTarget = 200 };
        var day = new DailyNutrition { Date = new DateOnly(2026, 11, 20), CaloriesKcal = 2100, ProteinG = 120, FatG = 75, CarbsG = 200 };
        var earlier = new DailyNutrition { Date = new DateOnly(2026, 11, 18), CaloriesKcal = 1700 };
        var tooOld = new DailyNutrition { Date = new DateOnly(2026, 11, 1), CaloriesKcal = 4000 };

        var advice = For(profile, day, day, earlier, tooOld);

        Assert.Equal((4, 3, 75), (advice.TargetsSet, advice.TargetsMatched, advice.Score));
        Assert.Equal(1955, advice.MacroEnergyKcal);
        Assert.False(advice.MacrosDisagreeWithEnergy);
        Assert.Equal((2, 1900.0), (advice.WeekDaysLogged, advice.WeekAverageKcal));
        Assert.True(For(profile, new DailyNutrition { CaloriesKcal = 3000, ProteinG = 100 }).MacrosDisagreeWithEnergy);
    }
}
