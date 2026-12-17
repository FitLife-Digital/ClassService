using ClassService.Domain;

namespace ClassService.Tests;

[TestClass]
public class TimeSlotTests
{
    [TestMethod]
    public void Create_EndBeforeStart_ThrowsArgumentException()
    {
        var start = new DateTime(2026, 12, 10, 18, 0, 0);
        var end = start.AddHours(-1);

        Assert.ThrowsExactly<ArgumentException>(() => new TimeSlot(start, end));
    }


    [TestMethod]
    public void Create_EndEqualsStart_ThrowsArgumentException()
    {
        var start = new DateTime(2026, 12, 10, 18, 0, 0);
        var end = start;

        Assert.ThrowsExactly<ArgumentException>(() => new TimeSlot(start, end));
    }

    [TestMethod]
    public void Create_ValidTimes_SetsStartAndEnd()
    {
        var start = new DateTime(2026, 12, 10, 18, 0, 0);
        var end = start.AddHours(1);

        var slot = new TimeSlot(start, end);

        Assert.AreEqual(start, slot.Start);
        Assert.AreEqual(end, slot.End);
    }

    [TestMethod]
    public void Equals_SameStartAndEnd_AreEqual()
    {
        var start = new DateTime(2026, 12, 10, 18, 0, 0);
        var end = start.AddHours(1);


        var slot1 = new TimeSlot(start, end);
        var slot2 = new TimeSlot(start, end);
        
        Assert.AreEqual(slot1, slot2);
    }

}