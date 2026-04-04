using IronMindGym.Models;

namespace IronMindGym.Seed;

public static class ReferenceData
{
    public sealed record SplitDayDefinition(string Code, string Name, string NameUk, string WorkoutName, string WorkoutNameUk);

    public sealed record SplitTypeDefinition(string Code, string Name, string NameUk, SplitDayDefinition[] Days);

    // Matched by code on every start; the order gives the ids of a new database.
    public static readonly SplitTypeDefinition[] SplitTypes =
    [
        new(SplitTypeCode.FullBody, "Full-body", "Усе тіло",
            [new("FULL_BODY", "Full Body", "Усе тіло", "Full Body day", "День на все тіло")]),
        new(SplitTypeCode.UpperLower, "Upper-Lower", "Верх / низ",
        [
            new("UPPER", "Upper", "Верх тіла", "Upper day", "День верху тіла"),
            new("LOWER", "Lower", "Низ тіла", "Lower day", "День низу тіла")
        ]),
        new(SplitTypeCode.LegsBackChest, "Legs-Back-Chest", "Ноги / спина / груди",
        [
            new("LEGS", "Legs", "Ноги", "Legs day", "День ніг"),
            new("BACK", "Back", "Спина", "Back day", "День спини"),
            new("CHEST", "Chest", "Груди", "Chest day", "День грудей")
        ])
    ];

    public static readonly (string Code, string Name, string NameUk)[] SetTypes =
    [
        (SetTypeCode.Working, "Working", "Робочий"),
        (SetTypeCode.WarmUp, "Warm-up", "Розминковий"),
        (SetTypeCode.Failure, "Failure", "До відмови")
    ];
}
