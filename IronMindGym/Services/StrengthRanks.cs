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
}
