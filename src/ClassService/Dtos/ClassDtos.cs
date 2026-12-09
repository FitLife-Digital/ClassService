namespace ClassService.Dtos;

public record TimeSlotDto(DateTimeOffset Start, DateTimeOffset End);

public record CreateClassRequest(
    string Name,
    string? Description,
    string Center,
    string? Room,
    string? TrainerName,
    TimeSlotDto TimeSlot,
    int Capacity);

public record FitnessClassResponse(
    string Id,
    string Name,
    string? Description,
    string Center,
    string? Room,
    string? TrainerName,
    TimeSlotDto TimeSlot,
    int Capacity,
    bool HasStarted,
    DateTime CreatedAt);