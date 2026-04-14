using LifeOS.Domain.Common;
using LifeOS.Domain.Enums;

namespace LifeOS.Domain.Entities;

public class Habit : AuditableEntity
{
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = default!;
    public HabitFrequency Frequency { get; private set; }
    public int TargetCount { get; private set; }

    private Habit() { }

    public Habit(Guid userId, string name, HabitFrequency frequency, int targetCount)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId is required");

        SetName(name);

        if (targetCount <= 0)
            throw new ArgumentException("Target must be positive");

        UserId = userId;
        Frequency = frequency;
        TargetCount = targetCount;
    }

    public void Rename(string name)
    {
        SetName(name);
        SetUpdated();
    }

    public void UpdateTarget(int count)
    {
        if (count <= 0)
            throw new ArgumentException("Target must be positive");

        TargetCount = count;
        SetUpdated();
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Habit name is required");

        Name = name;
    }
}