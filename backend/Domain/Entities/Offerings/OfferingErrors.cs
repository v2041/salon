using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Entities.Offerings;

public static class OfferingErrors
{
    public static readonly Error EmptyTitle = new("Название услуги не должно быть пустым.", ErrorType.Validation);
    public static readonly Error EmptyDescription = new("Описание услуги не должно быть пустым.", ErrorType.Validation);

    public static readonly Error LongTitle =
        new($"Название услуги не может быть длиннее {Offering.MAX_TITLE_LENGTH} символов", ErrorType.Validation);

    public static readonly Error SmallDuration =
        new($"Минимальная длительность услуги - {Offering.MIN_DURATION_MINUTES} минут.", ErrorType.Validation);
}