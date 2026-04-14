namespace LifeOS.Domain.ValueObjects;

public class Duration : ValueObject
{
    public TimeSpan Value { get; }

    public double TotalHours => Value.TotalHours;

    private Duration(TimeSpan value)
    {
        if (value <= TimeSpan.Zero)
            throw new ArgumentException("Duration must be positive");

        if (value.TotalHours > 24)
            throw new ArgumentException("Duration cannot exceed 24 hours");

        Value = value;
    }

    public static Duration FromHours(double hours)
    {
        return new Duration(TimeSpan.FromHours(hours));
    }

    public static Duration FromMinutes(int minutes)
    {
        return new Duration(TimeSpan.FromMinutes(minutes));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}