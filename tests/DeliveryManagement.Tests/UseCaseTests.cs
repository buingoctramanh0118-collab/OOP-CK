using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Services;
using Xunit;

namespace DeliveryManagement.Tests;

public class A1_CreateOrderTests
{
    private readonly TestApp _app = new();

    [Fact]
    public void Success_SavesCreatedOrder_WithFee_AndOneTrackingEvent()
    {
        var o = _app.Create();
        Assert.Equal(OrderStatus.Created, o.Status);
        Assert.True(o.ShippingFee > 0);
        Assert.Equal("ORD0001", o.Id);
        Assert.Same(o, _app.Orders.GetById(o.Id));
        var timeline = _app.TrackingService.GetTimeline(o.Id);
        Assert.Single(timeline);
        Assert.Equal(OrderStatus.Created, timeline[0].Status);
    }

    [Fact]
    public void Ids_AreSequential()
    {
        Assert.Equal("ORD0001", _app.Create().Id);
        Assert.Equal("ORD0002", _app.Create().Id);
    }

    [Fact]
    public void InvalidPhone_Throws_AndSavesNothing()
    {
        var r = TestApp.Request() with { ReceiverPhone = "123" };
        Assert.Throws<ValidationException>(() => _app.OrderService.CreateOrder(r));
        Assert.Empty(_app.Orders.GetAll());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(50.5)]
    public void InvalidWeight_Throws(double kg) =>
        Assert.Throws<ValidationException>(() => _app.OrderService.CreateOrder(TestApp.Request(weight: (decimal)kg)));

    [Fact]
    public void EmptyAddress_Throws() =>
        Assert.Throws<ValidationException>(() => _app.OrderService.CreateOrder(
            TestApp.Request() with { Delivery = new AddressInput("", "P", "Q", "T") }));

    [Fact]
    public void UnknownCustomer_Throws() =>
        Assert.Throws<EntityNotFoundException>(() => _app.OrderService.CreateOrder(TestApp.Request("C999")));
}

public class A3_CancelTests
{
    private readonly TestApp _app = new();

    [Fact]
    public void Cancel_Created_Ok_AndLogsEvent()
    {
        var o = _app.Create();
        _app.OrderService.CancelOrder(o.Id, "C001");
        Assert.Equal(OrderStatus.Cancelled, o.Status);
        Assert.Equal(2, _app.TrackingService.GetTimeline(o.Id).Count);
    }

    [Fact]
    public void Cancel_Assigned_ReleasesShipperLoad_AndClosesTask()
    {
        var (o, t) = _app.CreateAssigned(TestApp.Request(weight: 10));
        var shipper = _app.Shippers.GetById("S002")!;
        Assert.Equal(1, shipper.ActiveCount);

        _app.OrderService.CancelOrder(o.Id);

        Assert.Equal(0, shipper.ActiveCount);
        Assert.Equal(0m, shipper.CurrentLoadKg);
        Assert.False(_app.Tasks.GetById(t.Id)!.IsActive);
    }

    [Fact]
    public void Cancel_AfterPickup_Throws()
    {
        var (o, t) = _app.CreateAssigned();
        _app.Delivery.PickUp(t.Id);
        Assert.Throws<BusinessRuleException>(() => _app.OrderService.CancelOrder(o.Id));
    }

    [Fact]
    public void Cancel_UnknownOrder_Throws() =>
        Assert.Throws<EntityNotFoundException>(() => _app.OrderService.CancelOrder("ORD9999"));

    [Fact]
    public void Cancel_OtherCustomersOrder_Throws()
    {
        var o = _app.Create();
        Assert.Throws<EntityNotFoundException>(() => _app.OrderService.CancelOrder(o.Id, "C002"));
        Assert.Equal(OrderStatus.Created, o.Status);
    }
}

public class A4_TrackingTests
{
    [Fact]
    public void Timeline_ShowsEveryStepInOrder()
    {
        var app = new TestApp();
        var (o, t) = app.CreateAssigned();
        app.Time.Advance(TimeSpan.FromMinutes(5));
        app.GoOut(t);
        app.Time.Advance(TimeSpan.FromMinutes(5));
        app.Delivery.CompleteDelivery(t.Id);

        var statuses = app.TrackingService.GetTimeline(o.Id).Select(e => e.Status).ToArray();
        Assert.Equal(new[]
        {
            OrderStatus.Created, OrderStatus.Assigned, OrderStatus.PickedUp, OrderStatus.InTransit,
            OrderStatus.OutForDelivery, OrderStatus.Delivered
        }, statuses);
    }

    [Fact]
    public void UnknownOrder_Throws() =>
        Assert.Throws<EntityNotFoundException>(() => new TestApp().TrackingService.GetTimeline("nope"));
}

public class A5_BillingTests
{
    private readonly TestApp _app = new();

    [Fact]
    public void Prepaid_Pay_CreatesCollectedPayment_WithVat()
    {
        var o = _app.Create(TestApp.Request(weight: 1));   // cước 15.000
        var p = _app.Billing.Pay(o.Id);
        Assert.Equal(PaymentStatus.Collected, p.Status);
        Assert.Equal(16_500m, p.Amount);                    // + VAT 10%
        Assert.Throws<BusinessRuleException>(() => _app.Billing.Pay(o.Id));   // không trả hai lần
    }

    [Fact]
    public void Cod_Order_CannotPrepay()
    {
        var o = _app.Create(TestApp.Request(cod: 500_000m));
        Assert.Throws<BusinessRuleException>(() => _app.Billing.Pay(o.Id));
    }

    [Fact]
    public void Cod_Delivered_CollectsCod_AndIssuesInvoice_ThenSettle()
    {
        var (o, t) = _app.CreateAssigned(TestApp.Request(weight: 1, cod: 500_000m));
        _app.GoOut(t);
        _app.Delivery.CompleteDelivery(t.Id);

        var payments = _app.Billing.GetPayments(o.Id);
        Assert.Single(payments);
        Assert.Equal(500_000m, payments[0].Amount);
        Assert.Equal(PaymentStatus.Collected, payments[0].Status);

        var inv = _app.Invoices.GetByOrderId(o.Id)!;
        Assert.Equal(o.ShippingFee, inv.Subtotal);
        Assert.Equal(inv.Subtotal + inv.Vat, inv.Total);
        Assert.False(inv.IsReturnInvoice);

        Assert.Single(_app.Billing.GetPendingSettlements());
        var settled = _app.Billing.Settle(payments[0].Id);
        Assert.Equal(PaymentStatus.Settled, settled.Status);
        Assert.Empty(_app.Billing.GetPendingSettlements());
        Assert.Throws<BusinessRuleException>(() => _app.Billing.Settle(payments[0].Id));
    }

    [Fact]
    public void Invoice_IsIdempotent_AndOnlyAfterDeliveryOrReturn()
    {
        var (o, t) = _app.CreateAssigned();
        Assert.Throws<BusinessRuleException>(() => _app.Billing.IssueInvoice(o.Id));
        _app.GoOut(t);
        _app.Delivery.CompleteDelivery(t.Id);
        Assert.Same(_app.Billing.IssueInvoice(o.Id), _app.Billing.IssueInvoice(o.Id));
        Assert.Single(_app.Invoices.GetAll());
    }

    [Fact]
    public void Settle_NotCollected_Throws()
    {
        var p = new Payment("PAY9", "O", 10, PaymentMethod.Cod);
        _app.Payments.Save(p);
        Assert.Throws<BusinessRuleException>(() => _app.Billing.Settle("PAY9"));
        Assert.Throws<EntityNotFoundException>(() => _app.Billing.Settle("PAY404"));
    }
}

public class OwnershipTests
{
    private readonly TestApp _app = new();

    [Fact]
    public void Tracking_OtherCustomersOrder_LooksLikeNotFound()
    {
        var o = _app.Create();   // của C001
        Assert.Single(_app.TrackingService.GetTimeline(o.Id, "C001"));
        Assert.Throws<EntityNotFoundException>(() => _app.TrackingService.GetTimeline(o.Id, "C002"));
    }

    [Fact]
    public void Pay_OtherCustomersOrder_Rejected_AndNothingSaved()
    {
        var o = _app.Create();
        Assert.Throws<EntityNotFoundException>(() => _app.Billing.Pay(o.Id, "C002"));
        Assert.Empty(_app.Payments.GetAll());
        Assert.NotNull(_app.Billing.Pay(o.Id, "C001"));
    }

    [Fact]
    public void Invoice_OtherCustomersOrder_Rejected()
    {
        var (o, t) = _app.CreateAssigned();
        _app.GoOut(t);
        _app.Delivery.CompleteDelivery(t.Id);
        Assert.Throws<EntityNotFoundException>(() => _app.Billing.ViewInvoice(o.Id, "C002"));
        Assert.Equal(o.Id, _app.Billing.ViewInvoice(o.Id, "C001").OrderId);
    }
}