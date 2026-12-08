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
}