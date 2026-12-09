namespace ClassService.Domain;

public record TimeSlot
{
    public DateTime Start {get; }
    public DateTime End {get;}

    public TimeSlot(DateTime start, DateTime end)
    {
    if (end <= start)
        throw new ArgumentException("End must be after start.", nameof(end));

    Start = start;
    End = end;
    }
}