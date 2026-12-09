using MongoDB.Bson;

namespace ClassService.Domain;

public class FitnessClass
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public string Center { get; private set; }
    public string? Room { get; private set; }
    public string? TrainerName { get; private set; }
    public TimeSlot TimeSlot { get; private set; }
    public int Capacity { get; private set; }
    public DateTime CreatedAt { get; private set; }

        // Bruges kun af MongoDB, når et hold læses fra databasen
    private FitnessClass()
    {
        Id = string.Empty;
        Name = string.Empty;
        Center = string.Empty;
        TimeSlot = null!;
    }

    public FitnessClass(string name, string? description, string center, string? room,
        string? trainerName, TimeSlot timeSlot, int capacity)
    {
        Validate(name, center, capacity);

        Id = ObjectId.GenerateNewId().ToString();
        Name = name;
        Description = description;
        Center = center;
        Room = room;
        TrainerName = trainerName;
        TimeSlot = timeSlot;
        Capacity = capacity;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string name, string? description, string center, string? room,
        string? trainerName, TimeSlot timeSlot, int capacity)
    {
        Validate(name, center, capacity);

        Name = name;
        Description = description;
        Center = center;
        Room = room;
        TrainerName = trainerName;
        TimeSlot = timeSlot;
        Capacity = capacity;
    }

    public bool HasStarted(DateTime now) => TimeSlot.Start <= now;

    private static void Validate(string name, string center, int capacity)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
            throw new ArgumentException("Name is required and can be at most 100 characters.", nameof(name));
        if (string.IsNullOrWhiteSpace(center))
            throw new ArgumentException("Center is required.", nameof(center));
        if (capacity < 1 || capacity > 200)
            throw new ArgumentException("Capacity must be between 1 and 200.", nameof(capacity));
    }
}