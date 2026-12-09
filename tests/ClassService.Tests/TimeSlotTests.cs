using ClassService.Domain;

namespace ClassService.Tests;

public class TimeSlotTests
{
    [Fact]
    public void Create_EndBeforeStart_ThrowsArgumentException()
    {
        var start = new DateTime(2026, 12, 10, 18, 0, 0);
        var end = start.AddHours(-1);

        Assert.Throws<ArgumentException>(() => new TimeSlot(start, end));
    }


    [Fact]
    public void Create_EndEqualsStart_ThrowsArgumentException()
    {
        var start = new DateTime(2026, 12, 10, 18, 0, 0);
        var end = start;

        Assert.Throws<ArgumentException>(() => new TimeSlot(start, end));
    }

    [Fact]
    public void Create_ValidTimes_SetsStartAndEnd()
    {
        var start = new DateTime(2026, 12, 10, 18, 0, 0);
        var end = start.AddHours(1);

        var slot = new TimeSlot(start, end);

        Assert.Equal(start, slot.Start);
        Assert.Equal(end, slot.End);
    }

    [Fact]
    public void Equals_SameStartAndEnd_AreEqual()
    {
        var start = new DateTime(2026, 12, 10, 18, 0, 0);
        var end = start.AddHours(1);


        var slot1 = new TimeSlot(start, end);
        var slot2 = new TimeSlot(start, end);
        
        Assert.Equal(slot1, slot2);
    }

}