using LifeOS.Domain.Common;
using LifeOS.Domain.Enums;

namespace LifeOS.Domain.Entities;

public class User : AuditableEntity
{
    public string Email { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public string TimeZone { get; private set; } = "UTC";

    private readonly List<Category> _categories = new();
    public IReadOnlyCollection<Category> Categories => _categories.AsReadOnly();

    private User() { }

    public User(string email, string name, string timeZone = "UTC")
    {
        SetEmail(email);
        SetName(name);
        SetTimeZone(timeZone);
    }

    public Category CreateCategory(string name, CategoryType type)
    {
        var category = new Category(Id, name, type);
        _categories.Add(category);
        return category;
    }

    public void Rename(string name)
    {
        SetName(name);
        SetUpdated();
    }

    public void ChangeTimeZone(string timeZone)
    {
        if (string.IsNullOrWhiteSpace(timeZone))
            throw new ArgumentException("Timezone is required");

        TimeZone = timeZone;
        SetUpdated();
    }
    private void SetEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required");

        if (!email.Contains("@"))
            throw new ArgumentException("Invalid email");

        Email = email;
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required");

        Name = name;
    }

    private void SetTimeZone(string timeZone)
    {
        if (string.IsNullOrWhiteSpace(timeZone))
            throw new ArgumentException("Timezone is required");

        TimeZone = timeZone;
    }
}