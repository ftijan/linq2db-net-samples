using LinqToDB.Mapping;

namespace Sample.Linq2Db.Data;

[Table("ProjectTasks")]
public class ProjectTask
{
	[PrimaryKey, Identity]
	[Column("Id")]
	public int Id { get; set; }

	[Column("ProjectId"), NotNull]
	public int ProjectId { get; set; }

	[Column("Title"), NotNull]
	public string Title { get; set; } = string.Empty;

	[Column("IsCompleted"), NotNull]
	public bool IsCompleted { get; set; }

	[Column("DueDate")]
	public string? DueDate { get; set; }

	[Association(ThisKey = nameof(ProjectId), OtherKey = nameof(Project.Id), CanBeNull = false)]
	public Project Project { get; set; } = null!;

	[Association(ThisKey = nameof(Id), OtherKey = nameof(Subtask.ProjectTaskId))]
	public IEnumerable<Subtask> Subtasks { get; set; } = [];
}