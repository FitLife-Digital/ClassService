using ClassService.Domain;

namespace ClassService.Tests;

public class FitnessClassTests
{
    private static TimeSlot CreateTimeSlot()
    {
        var start = new DateTime(2026, 12, 10, 17, 0, 0, DateTimeKind.Utc);
        return new TimeSlot(start, start.AddMinutes(45));
    }

    private static FitnessClass CreateClass(int capacity = 20, string name = "Spinning", string center = "Aarhus C")
        => new FitnessClass(name, null, center, "Sal 1", "Mette", CreateTimeSlot(), capacity);

    [Fact]
    public void Create_ValidClass_HasObjectIdAndCreatedAt()
    {
        var fitnessClass = CreateClass();

        Assert.Matches("^[a-f0-9]{24}$", fitnessClass.Id);
        Assert.NotEqual(default, fitnessClass.CreatedAt);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(200)]
    public void Create_CapacityAtLimits_IsAllowed(int capacity)
    {
        var fitnessClass = CreateClass(capacity: capacity);

        Assert.Equal(capacity, fitnessClass.Capacity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(201)]
    public void Create_CapacityOutsideLimits_ThrowsArgumentException(int capacity)
    {
        Assert.Throws<ArgumentException>(() => CreateClass(capacity: capacity));
    }

    [Fact]
    public void Create_EmptyName_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => CreateClass(name: ""));
    }

    [Fact]
    public void Create_NameOver100Characters_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => CreateClass(name: new string('a', 101)));
    }

    [Fact]
    public void Create_EmptyCenter_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => CreateClass(center: ""));
    }

    [Fact]
    public void Update_ValidValues_ChangesClass()
    {
        var fitnessClass = CreateClass();
        var newStart = new DateTime(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc);
        var newSlot = new TimeSlot(newStart, newStart.AddHours(1));

        fitnessClass.Update("Yoga", "Rolig yoga", "Aarhus N", "Sal 2", "Jonas", newSlot, 15);

        Assert.Equal("Yoga", fitnessClass.Name);
        Assert.Equal("Aarhus N", fitnessClass.Center);
        Assert.Equal(newSlot, fitnessClass.TimeSlot);
        Assert.Equal(15, fitnessClass.Capacity);
    }

    [Fact]
    public void Update_CapacityZero_ThrowsArgumentException()
    {
        var fitnessClass = CreateClass();

        Assert.Throws<ArgumentException>(() =>
            fitnessClass.Update("Spinning", null, "Aarhus C", null, null, CreateTimeSlot(), 0));
    }

    [Fact]
    public void HasStarted_NowAfterStart_ReturnsTrue()
    {
        var fitnessClass = CreateClass();
        var now = new DateTime(2026, 12, 10, 17, 10, 0, DateTimeKind.Utc);

        Assert.True(fitnessClass.HasStarted(now));
    }

    [Fact]
    public void HasStarted_NowBeforeStart_ReturnsFalse()
    {
        var fitnessClass = CreateClass();
        var now = new DateTime(2026, 12, 10, 16, 0, 0, DateTimeKind.Utc);

        Assert.False(fitnessClass.HasStarted(now));
    }
}