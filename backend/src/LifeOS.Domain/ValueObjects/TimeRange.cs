namespace LifeOS.Domain.ValueObjects;

public class TimeRange : ValueObject
{
    public DateTime Start { get; }
    public DateTime End { get; }

    public TimeSpan Duration => End - Start;

    public TimeRange(DateTime start, DateTime end)
    {
        if (start == default)
            throw new ArgumentException("Start time is required");

        if (end == default)
            throw new ArgumentException("End time is required");

        if (end <= start)
            throw new ArgumentException("End must be greater than Start");

        if ((end - start).TotalHours > 24)
            throw new ArgumentException("Time entry cannot exceed 24 hours");

        Start = start;
        End = end;
    }

    public bool Overlaps(TimeRange other)
    {
        return Start < other.End && End > other.Start;
    }

    public bool Contains(DateTime moment)
    {
        return moment >= Start && moment <= End;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Start;
        yield return End;
    }
}