using LifeOS.Domain.Common;

namespace LifeOS.Domain.Entities;

public class Goal : AuditableEntity
{
    public Guid UserId { get; private set; }
    public string Title { get; private set; } = default!;
    public string? Description { get; private set; }
    public double TargetHoursPerWeek { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }

    private readonly List<TimeEntry> _timeEntries = new();
    public IReadOnlyCollection<TimeEntry> TimeEntries => _timeEntries.AsReadOnly();

    private Goal() { }

    public Goal(
        Guid userId,
        string title,
        double targetHoursPerWeek,
        DateTime startDate,
        DateTime? endDate = null,
        string? description = null)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId is required");

        SetTitle(title);

        if (targetHoursPerWeek <= 0)
            throw new ArgumentException("Target hours must be greater than 0");

        UserId = userId;
        TargetHoursPerWeek = targetHoursPerWeek;
        StartDate = startDate;
        EndDate = endDate;
        Description = description;
    }

    public void UpdateTarget(double hours)
    {
        if (hours <= 0)
            throw new ArgumentException("Target hours must be positive");

        TargetHoursPerWeek = hours;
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

    public void SetEndDate(DateTime? endDate)
    {
        if (endDate < StartDate)
            throw new ArgumentException("EndDate cannot be before StartDate");

        EndDate = endDate;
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