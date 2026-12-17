using LinqToDB;
using Sample.Linq2Db.Data;

namespace Sample.Linq2Db;

internal static class Utils
{
	internal static async Task EnsureTablesExistAsync(AppDataConnection db)
	{
		// Create tables directly from your mapped classes if starting from an empty SQLite file
		await db.CreateTableAsync<Project>(tableOptions: TableOptions.CreateIfNotExists);
		await db.CreateTableAsync<ProjectTask>(tableOptions: TableOptions.CreateIfNotExists);
		await db.CreateTableAsync<Subtask>(tableOptions: TableOptions.CreateIfNotExists);
	}
}
