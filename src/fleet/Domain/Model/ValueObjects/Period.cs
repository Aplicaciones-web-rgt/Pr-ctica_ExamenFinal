namespace DefaultNamespace;

public record Period
{
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }

    public Period() { }

    public Period(DateOnly startDate, DateOnly endDate)
    {
        if (endDate < startDate)
            throw new ArgumentException("EndDate cannot be earlier than StartDate.");

        StartDate = startDate;
        EndDate = endDate;
    }

    public bool Contains(DateOnly date) => date >= StartDate && date <= EndDate;
}