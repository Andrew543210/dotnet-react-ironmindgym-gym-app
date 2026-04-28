namespace IronMindGym.Contracts;

public sealed record NutritionLogEntry(DateOnly Date, double CaloriesKcal, double ProteinG, double FatG, double CarbsG);
