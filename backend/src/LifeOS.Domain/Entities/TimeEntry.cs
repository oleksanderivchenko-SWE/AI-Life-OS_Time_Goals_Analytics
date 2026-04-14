using LifeOS.Domain.Common;
using LifeOS.Domain.ValueObjects;

namespace LifeOS.Domain.Entities;

public class TimeEntry : AuditableEntity
{
    public Guid UserId { get; private set; }
    public string Title { get; private set; } = default!;
    public string? Description { get; private set; }
    public TimeRange TimeRange { get; private set; }
    public Guid CategoryId { get; private set; }
    public Guid? GoalId { get; private set; }

    private TimeEntry() { }

    public TimeEntry(
        Guid userId,
        string title,
        TimeRange timeRange,
        Guid categoryId,
        string? description = null,
        Guid? goalId = null)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId is required");

        SetTitle(title);

        UserId = userId;
        TimeRange = timeRange;
        CategoryId = categoryId;
        Description = description;
        GoalId = goalId;
    }

    public void UpdateTime(TimeRange newRange)
    {
        TimeRange = newRange;
        SetUpdated();
    }

    public void ChangeCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
            throw new ArgumentException("CategoryId is required");

        CategoryId = categoryId;
        SetUpdated();
    }

    public void AssignToGoal(Guid? goalId)
    {
        GoalId = goalId;
        SetUpdated();
    }

    public void Rename(string title)
    {
        SetTitle(title);
        SetUpdated();
    }

    public void UpdateDescription(string? description)
    {
        Description = description;
        SetUpdated();
    }

    private void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required");

        if (title.Length > 200)
            throw new ArgumentException("Title too long");

        Title = title;
    }
}