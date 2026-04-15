using LifeOS.Domain.Common;
using LifeOS.Domain.Enums;

namespace LifeOS.Domain.Entities;

public class AIInsight : AuditableEntity
{
    public Guid UserId { get; private set; }
    public string Message { get; private set; } = default!;
    public InsightType Type { get; private set; }
    public bool IsRead { get; private set; }

    private AIInsight() { }

    public AIInsight(Guid userId, string message, InsightType type)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId is required");

        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Message is required");

        UserId = userId;
        Message = message;
        Type = type;
    }

    public void MarkAsRead()
    {
        IsRead = true;
        SetUpdated();
    }
}