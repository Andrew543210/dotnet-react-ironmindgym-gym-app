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

    public sealed record ResearchNote(
        string Title, string Summary, string TitleUk, string SummaryUk, string SourceName, string SourceUrl, DateOnly PublishedAt);

    public static readonly ResearchNote[] ResearchNotes =
    [
        new("Build movement into your week",
            "WHO guidance counts everyday movement as well as structured exercise. Walking, cycling and strength work can all contribute to an active week. Recommendations differ by age and circumstances.",
            "Додайте рух у свій тиждень",
            "Рекомендації ВООЗ враховують як повсякденний рух, так і структуровані тренування. Ходьба, їзда на велосипеді й силові вправи — усе це робить тиждень активним. Рекомендації залежать від віку та обставин.",
            "WHO · Public health guidance", "https://www.who.int/news-room/fact-sheets/detail/physical-activity", new DateOnly(2026, 11, 4)),
        new("Recovery includes consistent sleep",
            "CDC guidance emphasizes both sleep duration and quality. A consistent bedtime and wake-up time are practical starting habits; sleep requirements vary with age.",
            "Відновлення — це й регулярний сон",
            "Рекомендації CDC наголошують і на тривалості, і на якості сну. Сталий час відходу до сну й пробудження — практичні звички для початку; потреба уві сні залежить від віку.",
            "CDC · Sleep guidance", "https://www.cdc.gov/sleep/about/index.html", new DateOnly(2024, 5, 15)),
        new("Protein and resistance training",
            "The ISSN position stand reviews how dietary protein supports adaptations to exercise in healthy, active people. It discusses total daily intake, protein quality and timing, rather than a single rule for everyone.",
            "Білок і силові тренування",
            "Позиційна заява ISSN розглядає, як харчовий білок підтримує адаптацію до тренувань у здорових активних людей. Ідеться про загальне добове споживання, якість і час прийому білка, а не про одне правило для всіх.",
            "Jäger et al. · ISSN position stand, 2017", "https://pmc.ncbi.nlm.nih.gov/articles/PMC5477153/", new DateOnly(2017, 6, 20)),
        new("Weekly training volume and muscle growth",
            "This systematic review and meta-analysis found a dose-response relationship between weekly resistance-training sets and muscle growth in the included studies. It does not establish one optimal set count for every lifter.",
            "Тижневий обсяг тренувань і ріст м’язів",
            "Цей систематичний огляд і метааналіз виявив дозозалежний зв’язок між кількістю тижневих підходів силових тренувань і ростом м’язів у включених дослідженнях. Єдиної оптимальної кількості підходів для кожного він не встановлює.",
            "Schoenfeld et al. · Journal of Sports Sciences, 2017", "https://pubmed.ncbi.nlm.nih.gov/27433992/", new DateOnly(2017, 6, 1))
    ];
}
