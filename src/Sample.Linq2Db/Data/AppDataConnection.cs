using LinqToDB;
using LinqToDB.Data;

namespace Sample.Linq2Db.Data;

public class AppDataConnection(DataOptions options) : DataConnection(options)
{
	public ITable<Project> Projects => this.GetTable<Project>();
	public ITable<ProjectTask> Tasks => this.GetTable<ProjectTask>();
	public ITable<Subtask> Subtasks => this.GetTable<Subtask>();
}