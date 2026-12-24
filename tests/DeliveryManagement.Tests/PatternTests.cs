using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Patterns.Decorator;
using DeliveryManagement.App.Patterns.Observer;
using DeliveryManagement.App.Patterns.Strategy;
using DeliveryManagement.App.Services;
using Xunit;

namespace DeliveryManagement.Tests;

public class FeeTests
{
    private readonly TestApp _app = new();

    private Order Make(CreateOrderRequest r) => _app.Create(r);

    [Fact]
    public void BR2_Standard_SameProvince_1Kg() =>
        Assert.Equal(15_000m, Make(TestApp.Request(weight: 1)).ShippingFee);

    [Fact]
    public void BR2_Standard_InterProvince_Multiplies1_5() =>
        // (15.000 + 5.000 bậc 2-5kg) × 1,5
        Assert.Equal(30_000m, Make(TestApp.Request(weight: 3, interProvince: true)).ShippingFee);

    [Theory]
    [InlineData(ServiceType.Standard, 20_000)]
    [InlineData(ServiceType.Express, 30_000)]
    [InlineData(ServiceType.SameDay, 45_000)]
    public void BR2_Strategy_PerService(ServiceType service, int expected) =>
        Assert.Equal((decimal)expected, Make(TestApp.Request(weight: 3, service: service)).ShippingFee);

    [Theory]
    [InlineData(2, 15_000)]
    [InlineData(2.1, 20_000)]
    [InlineData(5, 20_000)]
    [InlineData(10, 27_000)]
    [InlineData(20, 40_000)]
    [InlineData(50, 65_000)]
    public void BR2_WeightTiers(double kg, int expected) =>
        Assert.Equal((decimal)expected, Make(TestApp.Request(weight: (decimal)kg)).ShippingFee);

    [Fact]
    public void BR3_Cod_OnePercent_Min5000()
    {
        // 15.000 nền + 1% của 1.000.000 = 10.000
        Assert.Equal(25_000m, Make(TestApp.Request(weight: 1, cod: 1_000_000m)).ShippingFee);
        // 1% của 100.000 = 1.000 < tối thiểu 5.000
        Assert.Equal(20_000m, Make(TestApp.Request(weight: 1, cod: 100_000m)).ShippingFee);
    }

    [Fact]
    public void BR4_Insurance_Above5Million_HalfPercent()
    {
        Assert.Equal(15_000m, Make(TestApp.Request(weight: 1, declared: 5_000_000m)).ShippingFee);
        // 6.000.000 × 0,5% = 30.000
        Assert.Equal(45_000m, Make(TestApp.Request(weight: 1, declared: 6_000_000m)).ShippingFee);
    }

    [Fact]
    public void BR11_Vip_Discount10Percent_OnTotal_OutermostDecorator()
    {
        var r = TestApp.Request("C002", weight: 3, declared: 6_000_000m, cod: 1_000_000m, interProvince: true);
        Assert.Equal(63_000m, Make(r).ShippingFee);
    }

    [Fact]
    public void Decorator_Order_VipOutermost()
    {
        var order = _app.Create(TestApp.Request("C002", declared: 6_000_000m, cod: 1_000_000m));
        var calc = _app.Fees.BuildCalculator(order);
        Assert.IsType<VipDiscount>(calc);
    }

    [Fact]
    public void Quote_DoesNotSave()
    {
        var fee = _app.OrderService.Quote(TestApp.Request());
        Assert.True(fee > 0);
        Assert.Empty(_app.Orders.GetAll());
    }

    [Fact]
    public void UnsupportedService_Throws() =>
        Assert.Throws<BusinessRuleException>(() => _app.OrderService.Quote(TestApp.Request(service: (ServiceType)99)));

    [Fact]
    public void BR9_ReturnFee_IsHalfOfShippingFee()
    {
        var order = Make(TestApp.Request(weight: 1));   // cước 15.000
        Assert.Equal(7_500m, _app.Fees.ReturnFee(order));
    }

    [Fact]
    public void OCP_NewSurcharge_NeedsOnlyNewClass()
    {
        // Thêm phụ phí hàng dễ vỡ chỉ cần một lớp mới, không sửa lớp cũ.
        var order = _app.Create(TestApp.Request(weight: 1));
        var calc = new FragileSurcharge(new StandardFee(_app.Config));
        Assert.Equal(25_000m, calc.Calculate(order));
    }

    private sealed class FragileSurcharge : FeeDecorator
    {
        public FragileSurcharge(IFeeCalculator inner) : base(inner) { }
        public override decimal Calculate(Order order) => Inner.Calculate(order) + 10_000m;
    }
}

public class ObserverTests
{
    private sealed class Spy : IOrderObserver
    {
        public List<OrderStatusChangedEvent> Events { get; } = new();
        public void OnStatusChanged(OrderStatusChangedEvent e) => Events.Add(e);
    }

    [Fact]
    public void Publish_NotifiesAllSubscribers()
    {
        var app = new TestApp();
        var a = new Spy();
        var b = new Spy();
        app.Publisher.Subscribe(a);
        app.Publisher.Subscribe(b);
        app.Create();
        Assert.Single(a.Events);
        Assert.Single(b.Events);
        Assert.Equal(OrderStatus.Created, a.Events[0].To);
        Assert.Null(a.Events[0].From);
    }

    [Fact]
    public void Unsubscribe_StopsNotifications()
    {
        var app = new TestApp();
        var a = new Spy();
        app.Publisher.Subscribe(a);
        app.Publisher.Unsubscribe(a);
        app.Create();
        Assert.Empty(a.Events);
    }
}
