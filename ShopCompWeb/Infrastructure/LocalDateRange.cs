namespace ShopCompWeb.Infrastructure;

public static class LocalDateRange
{
    public static (DateTime FromUtc, DateTime ToUtcExclusive) ToUtcHalfOpenRange(DateOnly from, DateOnly to)
    {
        if (to < from)
        {
            (from, to) = (to, from);
        }

        var tz = TimeZoneInfo.Local;
        var startLocal = DateTime.SpecifyKind(from.ToDateTime(TimeOnly.MinValue), DateTimeKind.Unspecified);
        var endExclusiveLocal = DateTime.SpecifyKind(to.AddDays(1).ToDateTime(TimeOnly.MinValue), DateTimeKind.Unspecified);
        var fromUtc = TimeZoneInfo.ConvertTimeToUtc(startLocal, tz);
        var toUtcExclusive = TimeZoneInfo.ConvertTimeToUtc(endExclusiveLocal, tz);
        return (fromUtc, toUtcExclusive);
    }
}
