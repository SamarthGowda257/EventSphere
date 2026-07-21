namespace EventSphere.EventService.Domain.Entities;

/// <summary>
/// Category entity — classifies events (Music, Sports, etc.).
/// Categories are reference data; they are seeded and rarely change.
/// </summary>
public sealed class Category
{
    private Category() { }

    public Guid   Id    { get; private set; }
    public string Name  { get; private set; } = string.Empty;
    public string Icon  { get; private set; } = string.Empty;  // emoji or icon name
    public string Color { get; private set; } = string.Empty;  // hex color e.g. "#6366F1"

    public static Category Create(Guid id, string name, string icon, string color)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new Exceptions.DomainException("Category name cannot be empty.");

        return new Category { Id = id, Name = name.Trim(), Icon = icon.Trim(), Color = color.Trim() };
    }
}
