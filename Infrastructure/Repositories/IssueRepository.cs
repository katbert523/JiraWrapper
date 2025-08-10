
using JiraWrapper.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Reflection.Metadata;

namespace JiraWrapper.Infrastructure.Repositories;

public class IssueRepository : IIssueRepository
{
    public IssueRepository(DatabaseContext context)
    {
        _context = context;
    }

    public async Task Add(Issue issue)
    {
        if (issue == null) throw new ArgumentNullException(nameof(issue));

        _context.Issues.Add(issue);

        await _context.SaveChangesAsync();
    }

    public async Task<List<Issue>> GetAll()
    {
        var issues = await _context.Issues.ToListAsync();

        return issues;
    }

    public async Task<Issue> GetById(int id)
    {
        var issue = await _context.Issues.FindAsync(id);

        return issue;
    }

    public async Task Remove(int issueId)
    {
        var draft = await GetById(issueId);

        if (draft == null) throw new Exception($"Сущность {nameof(Issue)} с ключом {issueId} не найдена");

        _context.Issues.Remove(draft);

        await _context.SaveChangesAsync();
    }

    public async Task Update(Issue updatedIssue)
    {
        var existingIssue = await _context.Issues.FindAsync(updatedIssue.Id);

        if (existingIssue == null)
        {
            throw new ArgumentException("Issue not found");
        }

        _context.Entry(existingIssue).CurrentValues.SetValues(updatedIssue);

        await _context.SaveChangesAsync();
    }

    private readonly DatabaseContext _context;
}

