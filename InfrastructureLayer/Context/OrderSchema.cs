using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Context;

internal static class OrderSchema
{
    public static async Task UpgradeOrderTracking(this ApplicationDbContext database)
    {
        await using var transaction = await database.Database.BeginTransactionAsync();
        var exists = await database.Database.SqlQueryRaw<int>(
            """SELECT COUNT(*) AS "Value" FROM pragma_table_info('Orders') WHERE name = 'TrackingCode'""")
            .SingleAsync();
        if (exists == 0)
        {
            await database.Database.ExecuteSqlRawAsync("""
                ALTER TABLE Orders ADD COLUMN TrackingCode TEXT NOT NULL DEFAULT '';
                UPDATE Orders SET TrackingCode = 'ML-' || hex(randomblob(8));
                CREATE UNIQUE INDEX IX_Orders_TrackingCode ON Orders (TrackingCode);
                """);
        }
        await transaction.CommitAsync();
    }
}
