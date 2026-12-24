namespace Demo.Restuarants.Shared.Models;

public record RestuarantBusinessHourBO
(
    string Id,
    string RestuarantId,
    DayOfWeek DayOfWeek,
    TimeOnly OpenTime,
    TimeOnly CloseTime
);
