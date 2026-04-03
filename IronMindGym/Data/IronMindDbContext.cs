using IronMindGym.Models;
using Microsoft.EntityFrameworkCore;

namespace IronMindGym.Data;

public class IronMindDbContext(DbContextOptions<IronMindDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<InitialBenchmarks> InitialBenchmarks => Set<InitialBenchmarks>();
    public DbSet<WeightLog> WeightLogs => Set<WeightLog>();
    public DbSet<UserGoal> UserGoals => Set<UserGoal>();
    public DbSet<WorkoutPlan> WorkoutPlans => Set<WorkoutPlan>();
    public DbSet<SplitType> SplitTypes => Set<SplitType>();
    public DbSet<SplitDay> SplitDays => Set<SplitDay>();
    public DbSet<StrengthRank> Ranks => Set<StrengthRank>();
    public DbSet<MuscleGroup> MuscleGroups => Set<MuscleGroup>();
    public DbSet<MuscleSubGroup> MuscleSubGroups => Set<MuscleSubGroup>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<SetType> SetTypes => Set<SetType>();
    public DbSet<WorkoutSession> WorkoutSessions => Set<WorkoutSession>();
    public DbSet<PerformedExercise> PerformedExercises => Set<PerformedExercise>();
    public DbSet<WorkoutSet> Sets => Set<WorkoutSet>();
    public DbSet<PersonalRecord> PersonalRecords => Set<PersonalRecord>();
    public DbSet<ExerciseProgress> ExerciseProgress => Set<ExerciseProgress>();
    public DbSet<DailyNutrition> DailyNutritions => Set<DailyNutrition>();
    public DbSet<Friendship> Friendships => Set<Friendship>();
    public DbSet<ActivityLike> ActivityLikes => Set<ActivityLike>();
    public DbSet<FriendComment> FriendComments => Set<FriendComment>();
    public DbSet<Achievement> Achievements => Set<Achievement>();
    public DbSet<UserAchievement> UserAchievements => Set<UserAchievement>();
    public DbSet<ResearchItem> ResearchItems => Set<ResearchItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // citext keeps the entered spelling while unique indexes and lookups ignore letter case.
        modelBuilder.HasPostgresExtension("citext");
        ConfigureAthletes(modelBuilder);
        ConfigureReferenceData(modelBuilder);
        ConfigureJournal(modelBuilder);
        ConfigureFriends(modelBuilder);
    }

    private static void ConfigureAthletes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Email).HasColumnType("citext");
            user.Property(u => u.Username).HasColumnType("citext");
            user.HasIndex(u => u.Email).IsUnique();
            user.HasIndex(u => u.Username).IsUnique();
            user.HasOne(u => u.Profile).WithOne(p => p.User).HasForeignKey<Profile>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
            user.HasOne(u => u.Benchmarks).WithOne(b => b.User).HasForeignKey<InitialBenchmarks>(b => b.UserId).OnDelete(DeleteBehavior.Cascade);
            user.HasOne(u => u.Plan).WithOne(p => p.User).HasForeignKey<WorkoutPlan>(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<Profile>(profile =>
        {
            profile.HasKey(p => p.UserId);
            profile.Property(p => p.EnergyEquation).HasConversion<string>().HasMaxLength(8);
            profile.Property(p => p.Language).HasMaxLength(8).HasConversion(
                language => language == Language.Ukrainian ? "uk" : "en",
                code => code == "uk" ? Language.Ukrainian : Language.English);
        });
        modelBuilder.Entity<InitialBenchmarks>().HasKey(b => b.UserId);
        modelBuilder.Entity<WorkoutPlan>(plan =>
        {
            plan.HasKey(p => p.UserId);
            plan.HasOne(p => p.SplitType).WithMany().OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<WeightLog>().HasIndex(w => new { w.UserId, w.Date }).IsUnique();
        modelBuilder.Entity<DailyNutrition>().HasIndex(n => new { n.UserId, n.Date }).IsUnique();
        modelBuilder.Entity<UserAchievement>(award =>
        {
            award.HasIndex(a => new { a.UserId, a.AchievementId }).IsUnique();
            award.HasOne(a => a.Achievement).WithMany().OnDelete(DeleteBehavior.Restrict);
        });
    }

    // The seeder matches reference rows on the unique keys: a code where the code relies on the row, otherwise the English name.
    // A row still in use cannot be deleted, so no athlete's workouts, records or awards go with it.
    private static void ConfigureReferenceData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SplitType>(split =>
        {
            split.HasIndex(s => s.Code).IsUnique();
            split.HasIndex(s => s.Name).IsUnique();
        });
        modelBuilder.Entity<SplitDay>(day =>
        {
            day.HasIndex(d => d.Code).IsUnique();
            day.HasIndex(d => new { d.SplitTypeId, d.Position }).IsUnique();
            day.HasOne(d => d.SplitType).WithMany(s => s.Days).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<SetType>(setType =>
        {
            setType.HasIndex(s => s.Code).IsUnique();
            setType.HasIndex(s => s.Name).IsUnique();
        });
        modelBuilder.Entity<MuscleGroup>().HasIndex(g => g.Name).IsUnique();
        modelBuilder.Entity<MuscleSubGroup>(subGroup =>
        {
            subGroup.HasIndex(s => new { s.MuscleGroupId, s.Name }).IsUnique();
            subGroup.HasOne(s => s.MuscleGroup).WithMany().OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<Exercise>(exercise =>
        {
            exercise.HasIndex(e => e.Name).IsUnique();
            exercise.Property(e => e.KeyLift).HasConversion<string>().HasMaxLength(20);
            exercise.HasIndex(e => e.KeyLift).IsUnique();
            exercise.HasOne(e => e.MuscleSubGroup).WithMany().OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<StrengthRank>().HasIndex(r => r.Name).IsUnique();
        modelBuilder.Entity<ResearchItem>().HasIndex(r => r.Title).IsUnique();
        modelBuilder.Entity<Achievement>().HasIndex(a => a.Code).IsUnique();
    }

    private static void ConfigureJournal(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WorkoutSession>(session =>
        {
            session.HasIndex(s => new { s.UserId, s.SessionDate });
            session.HasIndex(s => new { s.UserId, s.DraftId }).IsUnique();
            session.HasOne(s => s.SplitDay).WithMany().OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<PerformedExercise>(performed =>
        {
            performed.HasIndex(p => new { p.ExerciseId, p.WorkoutSessionId });
            performed.HasOne(p => p.Exercise).WithMany().OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<WorkoutSet>().HasOne(s => s.SetType).WithMany().OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<PersonalRecord>(record =>
        {
            record.HasIndex(r => new { r.UserId, r.ExerciseId }).IsUnique();
            record.HasOne(r => r.Exercise).WithMany().OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ExerciseProgress>(progress =>
        {
            progress.HasIndex(p => new { p.UserId, p.ExerciseId }).IsUnique();
            progress.HasOne(p => p.User).WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
            progress.HasOne(p => p.Exercise).WithMany().HasForeignKey(p => p.ExerciseId).OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureFriends(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Friendship>(friendship =>
        {
            friendship.Property(f => f.Status).HasConversion<string>().HasMaxLength(30);
            friendship.HasIndex(f => new { f.User1Id, f.User2Id }).IsUnique();
            friendship.HasOne(f => f.User1).WithMany().HasForeignKey(f => f.User1Id).OnDelete(DeleteBehavior.Cascade);
            friendship.HasOne(f => f.User2).WithMany().HasForeignKey(f => f.User2Id).OnDelete(DeleteBehavior.Cascade);
            friendship.HasOne<User>().WithMany().HasForeignKey(f => f.RequestedByUserId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<ActivityLike>(like =>
        {
            like.HasIndex(l => new { l.UserId, l.WorkoutSessionId }).IsUnique();
            like.HasOne(l => l.User).WithMany().HasForeignKey(l => l.UserId).OnDelete(DeleteBehavior.Cascade);
            like.HasOne(l => l.WorkoutSession).WithMany().HasForeignKey(l => l.WorkoutSessionId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<FriendComment>(comment =>
        {
            comment.HasOne(c => c.Author).WithMany().HasForeignKey(c => c.AuthorId).OnDelete(DeleteBehavior.Cascade);
            comment.HasOne(c => c.WorkoutSession).WithMany().HasForeignKey(c => c.WorkoutSessionId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
