using LifeOS.Domain.Common;
using LifeOS.Domain.Enums;

namespace LifeOS.Domain.Entities;

public class Category : AuditableEntity
{
    public Guid UserId { get; private set; }

    public string Name { get; private set; } = default!;
    public CategoryType Type { get; private set; }

    private Category() { } // EF

    public Category(Guid userId, string name, CategoryType type)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId is required");

        SetName(name);

        UserId = userId;
        Type = type;
    }

    public void Rename(string name)
    {
        SetName(name);
        SetUpdated();
    }

    public void ChangeType(CategoryType type)
    {
        Type = type;
        SetUpdated();
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name is required");

        if (name.Length > 100)
            throw new ArgumentException("Category name too long");

        Name = name;
    }
}