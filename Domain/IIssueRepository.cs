namespace JiraWrapper;
public interface IIssueRepository
{
    Task Add(Issue issue);

    Task Remove(int issueId);

    Task<Issue> GetById(int id);

    Task<List<Issue>> GetAll();

    Task Update(Issue issue);
}
