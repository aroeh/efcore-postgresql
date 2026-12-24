using Demo.Restuarants.Infrastructure.PostgreSQL.Entities;
using Demo.Restuarants.Shared.Models;

namespace Demo.Restuarants.Infrastructure.PostgreSQL.Extensions;

internal static class BusinessHourEntityExtensions
{
    internal static RestuarantBusinessHourBO ToRestuarantBusinessHourBO(this BusinessHourEntity entity)
    {
        return new RestuarantBusinessHourBO(
            entity.Id,
            entity.RestuarantId,
            Enum.Parse<DayOfWeek>(entity.DayOfWeek),
            TimeOnly.Parse(entity.OpenTime),
            TimeOnly.Parse(entity.CloseTime)
        );
    }

    internal static BusinessHourEntity ToBusinessHourEntity(this RestuarantBusinessHourBO bo)
    {
        return new BusinessHourEntity()
        {
            Id = bo.Id,
            RestuarantId = bo.RestuarantId,
            DayOfWeek = bo.DayOfWeek.ToString(),
            OpenTime = bo.OpenTime.ToString(),
            CloseTime = bo.CloseTime.ToString()
        };
    }
}
