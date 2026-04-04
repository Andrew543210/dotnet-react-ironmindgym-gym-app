using IronMindGym.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace IronMindGym.Tests.Data;

public sealed class MigrationTests : IDisposable
{
    private readonly string connectionString = TestDatabase.CreateEmpty();

    [Fact]
    public void EveryMigrationCanBeRevertedAndAppliedAgain()
    {
        using var db = new IronMindDbContext(new DbContextOptionsBuilder<IronMindDbContext>().UseNpgsql(connectionString).Options);
        var migrator = db.GetService<IMigrator>();
        migrator.Migrate();

        migrator.Migrate(Migration.InitialDatabase);
        Assert.Empty(db.Database.GetAppliedMigrations());

        migrator.Migrate();
        Assert.Empty(db.Database.GetPendingMigrations());
    }

    public void Dispose() => TestDatabase.Drop(connectionString);
}
