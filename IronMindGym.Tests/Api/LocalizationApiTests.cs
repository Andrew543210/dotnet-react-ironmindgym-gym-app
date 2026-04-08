using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text.RegularExpressions;
using IronMindGym.Contracts;
using IronMindGym.Localization;

namespace IronMindGym.Tests.Api;

public partial class LocalizationApiTests
{
    [GeneratedRegex("[А-Яа-яІіЇїЄєҐґ]")]
    private static partial Regex Cyrillic();

    private static void AllTranslated<T>(List<T> rows, Func<T, string> english, Func<T, string?> ukrainian, string what)
    {
        var missing = rows.Where(r => ukrainian(r) is not { } text || !Cyrillic().IsMatch(text)).Select(english).ToList();
        Assert.True(missing.Count == 0, $"{what} without Ukrainian text: {string.Join(", ", missing)}");
    }

    [Fact]
    public void EverySeededReferenceNameHasAUkrainianTranslation()
    {
        using var app = new TestApplication();

        var exercises = app.Query(db => db.Exercises.ToList());
        AllTranslated(exercises, e => e.Name, e => e.NameUk, "Exercises");
        AllTranslated(exercises, e => e.Name, e => e.DescriptionUk, "Exercise descriptions");
        AllTranslated(app.Query(db => db.MuscleGroups.ToList()), e => e.Name, e => e.NameUk, "Muscle groups");
        AllTranslated(app.Query(db => db.MuscleSubGroups.ToList()), e => e.Name, e => e.NameUk, "Muscle subgroups");
        AllTranslated(app.Query(db => db.SetTypes.ToList()), e => e.Name, e => e.NameUk, "Set types");
        AllTranslated(app.Query(db => db.SplitTypes.ToList()), e => e.Name, e => e.NameUk, "Split types");
        AllTranslated(app.Query(db => db.SplitDays.ToList()), e => e.Name, e => e.NameUk, "Split days");
        AllTranslated(app.Query(db => db.SplitDays.ToList()), e => e.WorkoutName, e => e.WorkoutNameUk, "Workout titles");
        AllTranslated(app.Query(db => db.Ranks.ToList()), e => e.Name, e => e.NameUk, "Ranks");
        var research = app.Query(db => db.ResearchItems.ToList());
        AllTranslated(research, e => e.Title, e => e.TitleUk, "Research titles");
        AllTranslated(research, e => e.Title, e => e.ThesisTextUk, "Research summaries");
        Assert.Empty(exercises.GroupBy(e => e.NameUk).Where(g => g.Count() > 1).Select(g => g.Key));
    }

    [Fact]
    public void EveryValidationRuleOfTheApiHasAMessageWithAUkrainianTranslation()
    {
        var rules = typeof(SessionResponse).Assembly.GetTypes()
            .Where(t => t.Namespace == typeof(SessionResponse).Namespace)
            .SelectMany(t => t.GetProperties().Select(p => (Member: $"{t.Name}.{p.Name}", Attributes: p.GetCustomAttributes<ValidationAttribute>(true)))
                .Concat(t.GetConstructors().SelectMany(c => c.GetParameters())
                    .Select(p => (Member: $"{t.Name}({p.Name})", Attributes: p.GetCustomAttributes<ValidationAttribute>(true)))))
            .SelectMany(m => m.Attributes.Select(a => (m.Member, a.ErrorMessage)))
            .ToList();

        Assert.NotEmpty(rules);
        var missing = rules.Where(r => r.ErrorMessage is null || !ServerMessages.English.Contains(r.ErrorMessage)).Select(r => r.Member).Distinct().ToList();
        Assert.True(missing.Count == 0, $"Rules without a translated message: {string.Join(", ", missing)}");
    }
}
