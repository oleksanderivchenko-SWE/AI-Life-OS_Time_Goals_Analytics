using LifeOS.Domain.Common;

namespace LifeOS.Domain.Entities;

public class ProductivityScore : AuditableEntity
{
    public Guid UserId { get; private set; }
    public double Score { get; private set; }
    public DateTime Date { get; private set; }

    private ProductivityScore() { }

    public ProductivityScore(Guid userId, double score, DateTime date)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId is required");

        if (score < 0 || score > 100)
            throw new ArgumentException("Score must be between 0 and 100");

        UserId = userId;
        Score = score;
        Date = date;
    }

    public void UpdateScore(double score)
    {
        if (score < 0 || score > 100)
            throw new ArgumentException("Score must be between 0 and 100");

        Score = score;
        SetUpdated();
    }
}