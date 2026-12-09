using ClassService.Domain;
using ClassService.Dtos;
using ClassService.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClassService.Controllers;

[ApiController]
[Authorize]
[Route("api/classes")]
public class ClassesController : ControllerBase
{
    private readonly IFitnessClassRepository _repository;

    public ClassesController(IFitnessClassRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<List<FitnessClassResponse>>> GetAll(
        [FromQuery] string? center, [FromQuery] DateTimeOffset? from, [FromQuery] DateTimeOffset? to)
    {
        var fromUtc = (from ?? DateTimeOffset.UtcNow).UtcDateTime;
        var classes = await _repository.GetAllAsync(center, fromUtc, to?.UtcDateTime);
        return Ok(classes.Select(ToResponse).ToList());
    }

    [HttpGet("{classId}")]
    public async Task<ActionResult<FitnessClassResponse>> GetById(string classId)
    {
        var fitnessClass = await _repository.GetByIdAsync(classId);
        if (fitnessClass is null)
            return ClassNotFound(classId);

        return Ok(ToResponse(fitnessClass));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<FitnessClassResponse>> Create(CreateClassRequest request)
    {
        try
        {
            var fitnessClass = new FitnessClass(request.Name, request.Description, request.Center,
                request.Room, request.TrainerName, ToTimeSlot(request.TimeSlot), request.Capacity);

            await _repository.AddAsync(fitnessClass);
            return CreatedAtAction(nameof(GetById), new { classId = fitnessClass.Id }, ToResponse(fitnessClass));
        }
        catch (ArgumentException ex)
        {
            return ValidationError(ex.Message);
        }
    }

    [HttpPut("{classId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<FitnessClassResponse>> Update(string classId, CreateClassRequest request)
    {
        var fitnessClass = await _repository.GetByIdAsync(classId);
        if (fitnessClass is null)
            return ClassNotFound(classId);

        try
        {
            fitnessClass.Update(request.Name, request.Description, request.Center,
                request.Room, request.TrainerName, ToTimeSlot(request.TimeSlot), request.Capacity);
        }
        catch (ArgumentException ex)
        {
            return ValidationError(ex.Message);
        }

        await _repository.UpdateAsync(fitnessClass);
        return Ok(ToResponse(fitnessClass));
    }

    [HttpDelete("{classId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string classId)
    {
        var deleted = await _repository.DeleteAsync(classId);
        if (!deleted)
            return ClassNotFound(classId);

        return NoContent();
    }

    private static TimeSlot ToTimeSlot(TimeSlotDto dto)
        => new TimeSlot(dto.Start.UtcDateTime, dto.End.UtcDateTime);

    private static FitnessClassResponse ToResponse(FitnessClass c) => new(
        c.Id, c.Name, c.Description, c.Center, c.Room, c.TrainerName,
        new TimeSlotDto(new DateTimeOffset(c.TimeSlot.Start, TimeSpan.Zero),
                        new DateTimeOffset(c.TimeSlot.End, TimeSpan.Zero)),
        c.Capacity, c.HasStarted(DateTime.UtcNow), c.CreatedAt);

    private ObjectResult ClassNotFound(string classId)
    {
        var problem = new ProblemDetails
        {
            Type = "https://fitlife.dk/errors/class-not-found",
            Title = "Holdet findes ikke",
            Status = StatusCodes.Status404NotFound,
            Detail = $"Der findes intet hold med id {classId}."
        };
        problem.Extensions["code"] = "CLASS_NOT_FOUND";
        return NotFound(problem);
    }

    private ObjectResult ValidationError(string message)
    {
        var problem = new ProblemDetails
        {
            Title = "Ugyldig request",
            Status = StatusCodes.Status400BadRequest,
            Detail = message
        };
        return BadRequest(problem);
    }
}