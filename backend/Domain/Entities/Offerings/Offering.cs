using Domain.Abstractions;
using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Domain.Entities.Offerings;

public class Offering
{
    public const int MAX_TITLE_LENGTH = 50;
    public const int MIN_DURATION_MINUTES = 10;

    private Offering()
    {
    }

    private Offering(
        Guid id,
        Money price,
        string title,
        string description,
        TimeSpan duration,
        bool isActive,
        Category category
    )
    {
        Id = id;
        Price = price;
        Title = title;
        Description = description;
        Duration = duration;
        IsActive = isActive;
        Category = category;
    }

    public Guid Id { get; }
    public Money Price { get; private set; } = default!;
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public TimeSpan Duration { get; private set; }
    public bool IsActive { get; private set; }
    public Category Category { get; private set; }

    public static Result<Offering> Create(Money price, string title, string description, TimeSpan duration, Category category)
    {
        if (duration <= TimeSpan.FromMinutes(MIN_DURATION_MINUTES))
            return OfferingErrors.SmallDuration;
        if (string.IsNullOrWhiteSpace(title))
            return OfferingErrors.EmptyTitle;
        if (string.IsNullOrWhiteSpace(description))
            return OfferingErrors.EmptyDescription;
        if (title.Length > MAX_TITLE_LENGTH)
            return OfferingErrors.LongTitle;
        return new Offering(Guid.NewGuid(), price, title, description, duration, true, category);
    }

    public Result ChangeTitle(string newTitle)
    {
        if (string.IsNullOrWhiteSpace(newTitle))
            return OfferingErrors.EmptyTitle;
        if (newTitle.Length > MAX_TITLE_LENGTH)
            return OfferingErrors.LongTitle;
        Title = newTitle;
        return Result.Success;
    }

    public Result ChangeDuration(TimeSpan newDuration)
    {
        if (newDuration < TimeSpan.FromMinutes(MIN_DURATION_MINUTES))
            return OfferingErrors.SmallDuration;
        Duration = newDuration;
        return Result.Success;
    }

    public Result ChangeDescription(string newDescription)
    {
        if (string.IsNullOrWhiteSpace(newDescription))
            return OfferingErrors.EmptyDescription;
        Description = newDescription;
        return Result.Success;
    }

    public void ChangePrice(Money newPrice) => Price = newPrice;
    public void ChangeCategory(Category newCategory) => Category = newCategory;
    public void Remove() => IsActive = false;
    public void Restore() => IsActive = true;
}
