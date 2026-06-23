namespace Logistics.Domain.ValueObjects;

public sealed record DateRange
{
    private DateRange()
    {
    }

    public DateRange(DateTimeOffset start, DateTimeOffset end)
    {
        if (end <= start)
        {
            throw new ArgumentException("Date range end must be greater than start.");
        }

        Start = start;
        End = end;
    }

    public DateTimeOffset Start { get; private set; }

    public DateTimeOffset End { get; private set; }

    public bool Overlaps(DateRange other)
    {
        return Start < other.End && other.Start < End;
    }
}
