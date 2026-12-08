namespace ClassService.Domain;

public enum ClassStatus
{
    Scheduled,
    Cancelled
}

public class FitnessClass
{
    public Guid Id { get; }
    public string Name { get; private set; }
    public string Trainer { get; private set; }
    public TimeSlot TimeSlot { get; private set; }
    public int Capacity { get; private set; }
    public ClassStatus Status { get; private set; }

    public FitnessClass(string name, string trainer, TimeSlot timeSlot, int capacity)
    {
        if (capacity <= 0)
        throw new ArgumentException("Capacity must be greater than zero.", nameof(capacity));
        if (string.IsNullOrWhiteSpace(name))
        throw new ArgumentException("Name is required.", nameof(name));
        Id = Guid.NewGuid();
        Name = name;
        Trainer = trainer;
        TimeSlot = timeSlot;
        Capacity = capacity;
        Status = ClassStatus.Scheduled;
    }

     public void Cancel()
    {
         if (Status == ClassStatus.Cancelled)
            throw new InvalidOperationException("Class is already cancelled.");

        Status = ClassStatus.Cancelled;
    }

    public void ChangeCapacity(int newCapacity)
    {
       if (newCapacity <= 0)
            throw new ArgumentException("Capacity must be greater than zero.", nameof(newCapacity));

        Capacity = newCapacity;
    }

    public void Reschedule(TimeSlot newTimeSlot)
    {
         if (Status == ClassStatus.Cancelled)
            throw new InvalidOperationException("A cancelled class cannot be rescheduled.");

        TimeSlot = newTimeSlot;
    }
}