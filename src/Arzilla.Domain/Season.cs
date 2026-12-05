namespace Arzilla.Domain;

public sealed class Season
{
    private Season(Guid id, int year, DateOnly start, DateOnly end, DateTimeOffset? closedAt)
    {
        BeachRules.Days(start, end);
        Id = id;
        Year = year;
        Start = start;
        End = end;
        ClosedAt = closedAt;
    }

    public Guid Id
    { get; }
    public int Year
    { get; }
    public DateOnly Start
    { get; }
    public DateOnly End
    { get; }
    public DateTimeOffset? ClosedAt { get; private set; }

    public static Season Restore(Guid id, int year, DateOnly start, DateOnly end, DateTimeOffset? closedAt)
        => new(id, year, start, end, closedAt);

    // The calendar alone never closes a season. Repeated explicit closure preserves its first instant.
    public bool Close(DateTimeOffset instant)
    {
        if (ClosedAt.HasValue)
            return false;
        ClosedAt = instant;
        return true;
    }
}
