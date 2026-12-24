using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Models.Vehicles;
using Xunit;

namespace DeliveryManagement.Tests;

public class ParcelTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(50.1)]
    [InlineData(100)]
    public void BR1_InvalidWeight_Throws(double kg) =>
        Assert.Throws<ValidationException>(() => new Parcel((decimal)kg, 0));

    [Theory]
    [InlineData(0.1)]
    [InlineData(50)]
    public void BR1_ValidWeight_Ok(double kg) => Assert.Equal((decimal)kg, new Parcel((decimal)kg, 0).WeightKg);

    [Fact]
    public void NegativeDeclaredValue_Throws() => Assert.Throws<ValidationException>(() => new Parcel(1, -1));

    [Fact]
    public void BR4_NeedsInsurance_OnlyAboveFiveMillion()
    {
        Assert.False(new Parcel(1, 5_000_000m).NeedsInsurance());
        Assert.True(new Parcel(1, 5_000_001m).NeedsInsurance());
    }

    [Fact]
    public void IsBulky_Above30Kg()
    {
        Assert.False(new Parcel(30, 0).IsBulky());
        Assert.True(new Parcel(30.5m, 0).IsBulky());
    }
}

public class ValidatorTests
{
    [Theory]
    [InlineData("0901234567")]
    [InlineData(" 0901234567 ")]
    public void BR12_ValidPhone(string phone) => Assert.Equal("0901234567", Validator.ValidatePhone(phone));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("901234567")]       // thiếu số 0
    [InlineData("090123456")]       // 9 số
    [InlineData("09012345678")]     // 11 số
    [InlineData("1901234567")]      // không bắt đầu bằng 0
    [InlineData("09012a4567")]      // có chữ
    public void BR12_InvalidPhone_Throws(string? phone) =>
        Assert.Throws<ValidationException>(() => Validator.ValidatePhone(phone));

    [Fact]
    public void BR12_EmptyAddressField_Throws() =>
        Assert.Throws<ValidationException>(() => new Address("", "P", "Q", "T"));

    [Fact]
    public void Address_IsValueObject_And_SameProvince()
    {
        var a = new Address("1", "P", "Q", "Hà Nội");
        var b = new Address("1", "P", "Q", "Hà Nội");
        Assert.Equal(a, b);
        Assert.True(a.IsSameProvince(new Address("9", "X", "Y", "hà nội")));
        Assert.False(a.IsSameProvince(TestApp.HcmAddress));
    }
}

public class ShipperTests
{
    private static Shipper Bike(int max = 15) =>
        new("S9", "Test", "0900000000", "", DateTime.Today, new Motorbike("B1"), ShipperStatus.Active, max);

    [Fact]
    public void BR7_Motorbike_Rejects_Over30Kg()
    {
        var s = Bike();
        Assert.True(s.CanTake(new Parcel(30, 0)));
        Assert.False(s.CanTake(new Parcel(30.5m, 0)));
        Assert.Throws<BusinessRuleException>(() => s.EnsureCanTake(new Parcel(31, 0)));
    }

    [Fact]
    public void BR7_Van_Takes500Kg_NotMore()
    {
        var van = new Shipper("S8", "Van", "0900000001", "", DateTime.Today, new Van("V1"));
        Assert.True(van.CanTake(new Parcel(50, 0)));
        van.TakeLoad(new Parcel(50, 0));
        Assert.Equal(1, van.ActiveCount);
        Assert.Equal(50m, van.CurrentLoadKg);
    }

    [Fact]
    public void BR7_TotalLoad_IsCumulative()
    {
        var s = Bike();
        s.TakeLoad(new Parcel(20, 0));
        Assert.False(s.CanTake(new Parcel(11, 0)));   // > 30
        Assert.True(s.CanTake(new Parcel(10, 0)));
    }

    [Fact]
    public void BR7_Max15Orders()
    {
        var s = Bike(15);
        for (var i = 0; i < 15; i++) s.TakeLoad(new Parcel(0.1m, 0));
        Assert.False(s.CanTake(new Parcel(0.1m, 0)));
        Assert.Throws<BusinessRuleException>(() => s.TakeLoad(new Parcel(0.1m, 0)));
    }

    [Fact]
    public void ReleaseLoad_FreesCapacity()
    {
        var s = Bike();
        var p = new Parcel(25, 0);
        s.TakeLoad(p);
        s.ReleaseLoad(p);
        Assert.Equal(0, s.ActiveCount);
        Assert.Equal(0m, s.CurrentLoadKg);
        Assert.True(s.CanTake(new Parcel(30, 0)));
    }

    [Fact]
    public void OffDuty_CannotTake()
    {
        var s = new Shipper("S7", "Nghỉ", "0900000002", "", DateTime.Today, new Motorbike("B2"), ShipperStatus.OffDuty);
        Assert.False(s.CanTake(new Parcel(1, 0)));
    }

    [Fact]
    public void Polymorphism_VehicleCanCarry()
    {
        Vehicle[] vs = { new Motorbike("A"), new Van("B") };
        Assert.False(vs[0].CanCarry(100));
        Assert.True(vs[1].CanCarry(100));
    }
}

public class DeliveryTaskTests
{
    [Fact]
    public void BR8_FailureWithoutReason_Throws()
    {
        var t = new DeliveryTask("T1", "O1", "S1", DateTime.Now);
        Assert.Throws<ValidationException>(() => t.AddAttempt(false, FailureReason.None, DateTime.Now));
    }

    [Fact]
    public void BR8_MaxThreeAttempts()
    {
        var t = new DeliveryTask("T1", "O1", "S1", DateTime.Now);
        for (var i = 0; i < 3; i++) t.AddAttempt(false, FailureReason.CustomerAbsent, DateTime.Now);
        Assert.Equal(3, t.AttemptCount);
        Assert.Throws<BusinessRuleException>(() => t.AddAttempt(false, FailureReason.CustomerAbsent, DateTime.Now));
    }

    [Fact]
    public void Attempts_AreNumberedFromOne()
    {
        var t = new DeliveryTask("T1", "O1", "S1", DateTime.Now);
        t.AddAttempt(false, FailureReason.WrongAddress, DateTime.Now);
        t.AddAttempt(true, FailureReason.None, DateTime.Now);
        Assert.Equal(new[] { 1, 2 }, t.Attempts.Select(a => a.AttemptNo).ToArray());
    }
}

public class PaymentTests
{
    [Fact]
    public void Lifecycle_Pending_Collected_Settled()
    {
        var p = new Payment("P1", "O1", 100, PaymentMethod.Cod);
        Assert.Throws<BusinessRuleException>(() => p.MarkSettled(DateTime.Now));   // chưa thu
        p.MarkCollected(DateTime.Now);
        Assert.Throws<BusinessRuleException>(() => p.MarkCollected(DateTime.Now));
        p.MarkSettled(DateTime.Now);
        Assert.Equal(PaymentStatus.Settled, p.Status);
    }
}
