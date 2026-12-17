using LinqToDB;
using LinqToDB.Async;
using Sample.Linq2Db.Data;

namespace Sample.Linq2Db;

internal static class Samples
{
	internal static async Task RunDbSamplesAsync(AppDataConnection db)
	{
		// Insert parent and retrieve generated Id
		var projectId = await db.InsertWithInt32IdentityAsync(new Project
		{
			Name = "Sample App v1",
			Description = "Offline-first task tracker"
		});

		var taskId = await db.InsertWithInt32IdentityAsync(new ProjectTask
		{
			ProjectId = projectId,
			Title = "Implement local sync"
		});

		await db.InsertAsync(new Subtask
		{
			ProjectTaskId = taskId,
			Title = "Write SQLite schema",
			IsDone = true,
			SortOrder = 1
		});

		// Query across all 3 levels using navigation associations
		var insertedProjectData = await(
			from p in db.Projects
			from t in p.Tasks
			from s in t.Subtasks.DefaultIfEmpty()
			where p.Id == projectId
			orderby t.Id, s != null ? s.SortOrder : 0
			select new
			{
				p.Name,
				TaskTitle = t.Title,
				SubtaskTitle = s != null ? s.Title : null,
				IsDone = s != null && s.IsDone
			}
		).ToListAsync();


		// If running the code multiple times, should have a few joinable items already
		var allProjectsData = await (
			from p in db.Projects
			from t in p.Tasks
			from s in t.Subtasks.DefaultIfEmpty()			
			orderby t.Id, s != null ? s.SortOrder : 0
			select new
			{
				p.Name,
				TaskTitle = t.Title,
				SubtaskTitle = s != null ? s.Title : null,
				IsDone = s != null && s.IsDone
			}
		).ToListAsync();
	}
}
