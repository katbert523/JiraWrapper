namespace JiraWrapper;

public class Issue : Entity
{
    public string Name { get; set; }
    public int GroupId { get; set; }
    public IssueGroup Group { get; set; }
    public string JiraLink { get; set; }
    public string Executors { get; set; }
    public string Status { get; set; }
    public string ControlPoint { get; set; }
    public string Comment { get; set; }
}

public class IssueGroup : Entity
{
    public string Name { get; set; }
    public ICollection<Issue> Issues { get; set; }
}