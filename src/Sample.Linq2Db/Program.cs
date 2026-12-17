using LinqToDB;

using Sample.Linq2Db.Data;

namespace Sample.Linq2Db;

internal class Program
{
	static async Task Main(string[] args)
	{
		var connectionString = "Data Source=./app.db";

		var options = new DataOptions()
			.UseConnectionString(ProviderName.SQLiteMS, connectionString)
			.UseAfterConnectionOpened(conn =>
			{
				using var cmd = conn.CreateCommand();
				cmd.CommandText = "PRAGMA foreign_keys = ON;";
				cmd.ExecuteNonQuery();
			});

		await using var db = new AppDataConnection(options);

		await Utils.EnsureTablesExistAsync(db);

		await Samples.RunDbSamplesAsync(db);		
	}
}
