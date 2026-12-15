using ClassService.Domain;

namespace ClassService.Tests;
[TestClass]
public class FitnessClassTests
{
    private static TimeSlot CreateTimeSlot()
    {
        var start = new DateTime(2026, 12, 10, 17, 0, 0, DateTimeKind.Utc);
        return new TimeSlot(start, start.AddMinutes(45));
    }

    private static FitnessClass CreateClass(int capacity = 20, string name = "Spinning", string center = "Aarhus C")
        => new FitnessClass(name, null, center, "Sal 1", "Mette", CreateTimeSlot(), capacity);

    [TestMethod]
    public void Create_ValidClass_HasObjectIdAndCreatedAt()
    {
        var fitnessClass = CreateClass();

        Assert.AreEqual(24, fitnessClass.Id.Length);
        Assert.AreNotEqual(default, fitnessClass.CreatedAt);
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(200)]
    public void Create_CapacityAtLimits_IsAllowed(int capacity)
    {
        var fitnessClass = CreateClass(capacity: capacity);

        Assert.AreEqual(capacity, fitnessClass.Capacity);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-5)]
    [DataRow(201)]
    public void Create_CapacityOutsideLimits_ThrowsArgumentException(int capacity)
    {
        Assert.ThrowsExactly<ArgumentException>(() => CreateClass(capacity: capacity));
    }

    [TestMethod]
    public void Create_EmptyName_ThrowsArgumentException()
    {
        Assert.ThrowsExactly<ArgumentException>(() => CreateClass(name: ""));
    }

    [TestMethod]
    public void Create_NameOver100Characters_ThrowsArgumentException()
    {
        Assert.ThrowsExactly<ArgumentException>(() => CreateClass(name: new string('a', 101)));
    }

    [TestMethod]
    public void Create_EmptyCenter_ThrowsArgumentException()
    {
        Assert.ThrowsExactly<ArgumentException>(() => CreateClass(center: ""));
    }

    [TestMethod]
    public void Update_ValidValues_ChangesClass()
    {
        var fitnessClass = CreateClass();
        var newStart = new DateTime(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc);
        var newSlot = new TimeSlot(newStart, newStart.AddHours(1));

        fitnessClass.Update("Yoga", "Rolig yoga", "Aarhus N", "Sal 2", "Jonas", newSlot, 15);

        Assert.AreEqual("Yoga", fitnessClass.Name);
        Assert.AreEqual("Aarhus N", fitnessClass.Center);
        Assert.AreEqual(newSlot, fitnessClass.TimeSlot);
        Assert.AreEqual(15, fitnessClass.Capacity);
    }

    [TestMethod]
    public void Update_CapacityZero_ThrowsArgumentException()
    {
        var fitnessClass = CreateClass();

        Assert.ThrowsExactly<ArgumentException>(() =>
            fitnessClass.Update("Spinning", null, "Aarhus C", null, null, CreateTimeSlot(), 0));
    }

    [TestMethod]
    public void HasStarted_NowAfterStart_ReturnsTrue()
    {
        var fitnessClass = CreateClass();
        var now = new DateTime(2026, 12, 10, 17, 10, 0, DateTimeKind.Utc);

        Assert.IsTrue(fitnessClass.HasStarted(now));
    }

    [TestMethod]
    public void HasStarted_NowBeforeStart_ReturnsFalse()
    {
        var fitnessClass = CreateClass();
        var now = new DateTime(2026, 12, 10, 16, 0, 0, DateTimeKind.Utc);

        Assert.IsFalse(fitnessClass.HasStarted(now));
    }
}