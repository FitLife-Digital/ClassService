using ClassService.Domain;

namespace ClassService.Tests;

public class FitnessClassTests
{
    private static TimeSlot CreateTimeSlot()
    {
        var start = new DateTime(2026, 12, 10, 18, 0, 0);
        return new TimeSlot(start, start.AddHours(1));
    }

    [Fact]
    public void Create_ValidClass_HasIdAndStatusScheduled()
    {
        var fitnessClass = new FitnessClass("Spinning", "Mads", CreateTimeSlot(), 20);

        Assert.NotEqual(Guid.Empty, fitnessClass.Id);
        Assert.Equal(ClassStatus.Scheduled, fitnessClass.Status);
    }

    [Fact]
    public void Create_CapacityZero_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new FitnessClass("Spinning", "Mads", CreateTimeSlot(), 0));
    }

    [Fact]
    public void Create_NegativeCapacity_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new FitnessClass("Spinning", "Mads", CreateTimeSlot(), -5));
    }

    [Fact]
    public void Create_EmptyName_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new FitnessClass("", "Mads", CreateTimeSlot(), 20));
    }

        [Fact]
    public void Cancel_ScheduledClass_StatusIsCancelled()
    {
        var fitnessClass = new FitnessClass("Spinning", "Mads", CreateTimeSlot(), 20);

        fitnessClass.Cancel();

        Assert.Equal(ClassStatus.Cancelled, fitnessClass.Status);
    }

    [Fact]
    public void Cancel_AlreadyCancelled_ThrowsInvalidOperationException()
    {
        var fitnessClass = new FitnessClass("Spinning", "Mads", CreateTimeSlot(), 20);
        fitnessClass.Cancel();

        Assert.Throws<InvalidOperationException>(() => fitnessClass.Cancel());
    }

    [Fact]
    public void ChangeCapacity_ValidValue_CapacityIsChanged()
    {
        var fitnessClass = new FitnessClass("Spinning", "Mads", CreateTimeSlot(), 20);

        fitnessClass.ChangeCapacity(25);

        Assert.Equal(25, fitnessClass.Capacity);
    }

    [Fact]
    public void ChangeCapacity_Zero_ThrowsArgumentException()
    {
        var fitnessClass = new FitnessClass("Spinning", "Mads", CreateTimeSlot(), 20);

        Assert.Throws<ArgumentException>(() => fitnessClass.ChangeCapacity(0));
    }

    [Fact]
    public void Reschedule_ScheduledClass_TimeSlotIsChanged()
    {
        var fitnessClass = new FitnessClass("Spinning", "Mads", CreateTimeSlot(), 20);
        var newStart = new DateTime(2026, 12, 11, 10, 0, 0);
        var newSlot = new TimeSlot(newStart, newStart.AddHours(1));

        fitnessClass.Reschedule(newSlot);

        Assert.Equal(newSlot, fitnessClass.TimeSlot);
    }

    [Fact]
    public void Reschedule_CancelledClass_ThrowsInvalidOperationException()
    {
        var fitnessClass = new FitnessClass("Spinning", "Mads", CreateTimeSlot(), 20);
        fitnessClass.Cancel();
        var newStart = new DateTime(2026, 12, 11, 10, 0, 0);
        var newSlot = new TimeSlot(newStart, newStart.AddHours(1));

        Assert.Throws<InvalidOperationException>(() => fitnessClass.Reschedule(newSlot));
    }
}