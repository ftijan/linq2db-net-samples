using LinqToDB.Mapping;

namespace Sample.Linq2Db.Data;

[Table("Subtasks")]
public class Subtask
{
	[PrimaryKey, Identity]
	[Column("Id")]
	public int Id { get; set; }

	[Column("ProjectTaskId"), NotNull]
	public int ProjectTaskId { get; set; }

	[Column("Title"), NotNull]
	public string Title { get; set; } = string.Empty;

	[Column("IsDone"), NotNull]
	public bool IsDone { get; set; }

	[Column("SortOrder"), NotNull]
	public int SortOrder { get; set; }

	[Association(ThisKey = nameof(ProjectTaskId), OtherKey = nameof(ProjectTask.Id), CanBeNull = false)]
	public ProjectTask ProjectTask { get; set; } = null!;
}