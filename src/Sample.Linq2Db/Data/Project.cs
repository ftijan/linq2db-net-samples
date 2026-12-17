using LinqToDB.Mapping;

namespace Sample.Linq2Db.Data;

[Table("Projects")]
public class Project
{
	[PrimaryKey, Identity]
	[Column("Id")]
	public int Id { get; set; }

	[Column("Name"), NotNull]
	public string Name { get; set; } = string.Empty;

	[Column("Description")]
	public string? Description { get; set; }

	[Column("CreatedAt"), NotNull]
	public string CreatedAt { get; set; } = DateTime.UtcNow.ToString("O");

	[Association(ThisKey = nameof(Id), OtherKey = nameof(ProjectTask.ProjectId))]
	public IEnumerable<ProjectTask> Tasks { get; set; } = [];
}
