using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Repositories.Csv;
using Xunit;

namespace DeliveryManagement.Tests;

public class CsvTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "dm_test_" + Guid.NewGuid().ToString("N"));

    public CsvTests() => Directory.CreateDirectory(_dir);

    public void Dispose()
    {
        try { Directory.Delete(_dir, true); } catch (IOException) { }
    }

    [Fact]
    public void FullFlow_PersistsAndReloads_AllEntities()
    {
        var first = new TestApp(_dir);
        var (o, t) = first.CreateAssigned(TestApp.Request(weight: 2, cod: 400_000m, interProvince: true));
        first.GoOut(t);
        first.Delivery.ReportFailure(t.Id, FailureReason.CustomerAbsent);
        first.Delivery.Redeliver(t.Id);
        first.Delivery.CompleteDelivery(t.Id);

        var second = new TestApp(_dir);
        var o2 = second.Orders.GetById(o.Id)!;
        Assert.Equal(OrderStatus.Delivered, o2.Status);
        Assert.Equal(o.ShippingFee, o2.ShippingFee);
        Assert.Equal(o.CodAmount, o2.CodAmount);
        Assert.Equal(o.DeliveryAddress, o2.DeliveryAddress);
        Assert.Equal("C001", o2.Sender.Id);

        var t2 = second.Tasks.GetById(t.Id)!;
        Assert.Equal(2, t2.AttemptCount);
        Assert.Equal(FailureReason.CustomerAbsent, t2.Attempts[0].Reason);
        Assert.True(t2.Attempts[1].Success);
        Assert.False(t2.IsActive);
        Assert.Equal(t.Commission, t2.Commission);

        Assert.Equal(first.TrackingService.GetTimeline(o.Id).Count, second.TrackingService.GetTimeline(o.Id).Count);
        Assert.Single(second.Payments.GetAll());
        Assert.Single(second.Invoices.GetAll());

        var s = second.Shippers.GetById("S002")!;
        Assert.Equal(0, s.ActiveCount);
        Assert.Equal("Van", s.Vehicle.TypeName);

        Assert.Equal("ORD0002", second.Orders.NextId());
    }

    [Fact]
    public void Csv_EscapesCommasQuotesAndNewlines()
    {
        var app = new TestApp(_dir);
        var r = TestApp.Request() with { ReceiverName = "Nguyễn, \"Văn\" A" };
        var o = app.Create(r);
        var again = new TestApp(_dir).Orders.GetById(o.Id)!;
        Assert.Equal("Nguyễn, \"Văn\" A", again.ReceiverName);
    }

    [Fact]
    public void CorruptFile_ThrowsDataAccessException()
    {
        File.WriteAllText(Path.Combine(_dir, "customers.csv"), "Id,Name\nC1,only-two-columns\n");
        Assert.Throws<DataAccessException>(() => new CsvCustomerRepository(Path.Combine(_dir, "customers.csv")));
    }

    [Fact]
    public void MissingFile_MeansEmptyRepository()
    {
        var repo = new CsvCustomerRepository(Path.Combine(_dir, "nothing.csv"));
        Assert.Empty(repo.GetAll());
    }
}

public class ConfigTests
{
    [Fact]
    public void Load_MissingFile_GivesDefaults()
    {
        var c = AppConfig.Load("does-not-exist.json");
        Assert.Equal(50m, c.MaxParcelKg);
        Assert.Equal(15, c.MaxActiveOrdersPerShipper);
        Assert.Equal(3, c.MaxDeliveryAttempts);
    }

    [Fact]
    public void Load_File_OverridesValues_ThroughServices()
    {
        var path = Path.Combine(Path.GetTempPath(), "cfg_" + Guid.NewGuid().ToString("N") + ".json");
        File.WriteAllText(path, "{ \"StandardBasePrice\": 20000, \"MaxParcelKg\": 10 }");
        try
        {
            var c = AppConfig.Load(path);
            Assert.Equal(20_000m, c.StandardBasePrice);
            Assert.Equal(10m, c.MaxParcelKg);
            Assert.Equal(1.5m, c.InterProvinceMultiplier);   // giá trị không khai báo giữ mặc định
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void Load_BadJson_Throws()
    {
        var path = Path.Combine(Path.GetTempPath(), "cfg_" + Guid.NewGuid().ToString("N") + ".json");
        File.WriteAllText(path, "{ not json");
        try { Assert.Throws<DataAccessException>(() => AppConfig.Load(path)); }
        finally { File.Delete(path); }
    }
}
