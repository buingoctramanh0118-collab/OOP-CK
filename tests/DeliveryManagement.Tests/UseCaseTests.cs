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

public class B1_DispatchTests
{
    private readonly TestApp _app = new();

    [Fact]
    public void Assign_Success()
    {
        var o = _app.Create(TestApp.Request(weight: 10));
        var t = _app.Dispatch.Assign(o.Id, "S002");
        Assert.Equal(OrderStatus.Assigned, o.Status);
        Assert.Equal("S002", t.ShipperId);
        var s = _app.Shippers.GetById("S002")!;
        Assert.Equal(1, s.ActiveCount);
        Assert.Equal(10m, s.CurrentLoadKg);
    }

    [Fact]
    public void Assign_HeavyParcel_ToMotorbike_Throws_AndChangesNothing()
    {
        var o = _app.Create(TestApp.Request(weight: 31));
        Assert.Throws<BusinessRuleException>(() => _app.Dispatch.Assign(o.Id, "S001"));
        Assert.Equal(OrderStatus.Created, o.Status);
        Assert.Equal(0, _app.Shippers.GetById("S001")!.ActiveCount);
        Assert.Empty(_app.Tasks.GetAll());
    }

    [Fact]
    public void Assign_16thOrder_Throws()
    {
        for (var i = 0; i < 15; i++)
        {
            _app.Dispatch.Assign(_app.Create(TestApp.Request(weight: 1)).Id, "S002");
        }

        var extra = _app.Create(TestApp.Request(weight: 1));
        Assert.Throws<BusinessRuleException>(() => _app.Dispatch.Assign(extra.Id, "S002"));
        Assert.Equal(OrderStatus.Created, extra.Status);
    }

    [Fact]
    public void Assign_OffDutyShipper_Throws()
    {
        var o = _app.Create();
        Assert.Throws<BusinessRuleException>(() => _app.Dispatch.Assign(o.Id, "S003"));
    }

    [Fact]
    public void Assign_UnknownOrderOrShipper_Throws()
    {
        var o = _app.Create();
        Assert.Throws<EntityNotFoundException>(() => _app.Dispatch.Assign("nope", "S001"));
        Assert.Throws<EntityNotFoundException>(() => _app.Dispatch.Assign(o.Id, "S404"));
    }

    [Fact]
    public void Assign_AlreadyAssigned_Throws_AndKeepsShipperLoad()
    {
        var (o, _) = _app.CreateAssigned();
        Assert.Throws<BusinessRuleException>(() => _app.Dispatch.Assign(o.Id, "S002"));
        Assert.Equal(1, _app.Shippers.GetById("S002")!.ActiveCount);
    }

    [Fact]
    public void PendingOrders_OnlyCreated()
    {
        var a = _app.Create();
        var b = _app.Create();
        _app.Dispatch.Assign(a.Id, "S002");
        Assert.Equal(new[] { b.Id }, _app.Dispatch.GetPendingOrders().Select(o => o.Id).ToArray());
    }
}

public class B2_B3_B4_DeliveryTests
{
    private readonly TestApp _app = new();

    [Fact]
    public void PickUp_Success_AndWrongShipperRejected()
    {
        var (o, t) = _app.CreateAssigned();
        Assert.Throws<EntityNotFoundException>(() => _app.Delivery.PickUp(t.Id, "S001"));
        _app.Delivery.PickUp(t.Id, "S002");
        Assert.Equal(OrderStatus.PickedUp, o.Status);
    }

    [Fact]
    public void PickUp_UnknownTask_Throws() =>
        Assert.Throws<EntityNotFoundException>(() => _app.Delivery.PickUp("TSK404"));

    [Fact]
    public void Complete_WithoutPickup_Throws_BR6()
    {
        var (o, t) = _app.CreateAssigned();
        Assert.Throws<BusinessRuleException>(() => _app.Delivery.CompleteDelivery(t.Id));
        Assert.Equal(OrderStatus.Assigned, o.Status);
    }

    [Fact]
    public void Complete_Success_Commission70Percent_ReleasesLoad_ClosesTask()
    {
        var (o, t) = _app.CreateAssigned(TestApp.Request(weight: 3));   // cước 20.000
        _app.GoOut(t);
        _app.Delivery.CompleteDelivery(t.Id);

        Assert.Equal(OrderStatus.Delivered, o.Status);
        var task = _app.Tasks.GetById(t.Id)!;
        Assert.Equal(14_000m, task.Commission);             // BR10: 70% × 20.000
        Assert.False(task.IsActive);
        var s = _app.Shippers.GetById("S002")!;
        Assert.Equal(0, s.ActiveCount);
        Assert.Equal(0m, s.CurrentLoadKg);
        Assert.Throws<BusinessRuleException>(() => _app.Delivery.CompleteDelivery(t.Id));   // nhiệm vụ đã đóng
    }

    [Fact]
    public void Failure_Once_GoesToFailedAttempt_ThenRedeliverAndSucceed()
    {
        var (o, t) = _app.CreateAssigned();
        _app.GoOut(t);
        _app.Delivery.ReportFailure(t.Id, FailureReason.CustomerAbsent);
        Assert.Equal(OrderStatus.FailedAttempt, o.Status);
        Assert.Equal(1, _app.Tasks.GetById(t.Id)!.AttemptCount);

        _app.Delivery.Redeliver(t.Id);
        _app.Delivery.CompleteDelivery(t.Id);
        Assert.Equal(OrderStatus.Delivered, o.Status);
        Assert.Equal(2, _app.Tasks.GetById(t.Id)!.AttemptCount);
    }

    [Fact]
    public void Failure_WithoutReason_Throws()
    {
        var (_, t) = _app.CreateAssigned();
        _app.GoOut(t);
        Assert.Throws<ValidationException>(() => _app.Delivery.ReportFailure(t.Id, FailureReason.None));
    }

    [Fact]
    public void Failure_BeforeDelivering_Throws_AndRecordsNoAttempt()
    {
        var (_, t) = _app.CreateAssigned();
        Assert.Throws<BusinessRuleException>(() => _app.Delivery.ReportFailure(t.Id, FailureReason.WrongAddress));
        Assert.Equal(0, _app.Tasks.GetById(t.Id)!.AttemptCount);
    }

    [Fact]
    public void ThreeFailures_ReturnOrder_WithHalfFeeInvoice_AndFourthReportRejected()
    {
        var (o, t) = _app.CreateAssigned(TestApp.Request(weight: 1, cod: 300_000m));
        _app.GoOut(t);
        _app.Delivery.ReportFailure(t.Id, FailureReason.CustomerAbsent);
        _app.Delivery.Redeliver(t.Id);
        _app.Delivery.ReportFailure(t.Id, FailureReason.PhoneUnreachable);
        _app.Delivery.Redeliver(t.Id);
        _app.Delivery.ReportFailure(t.Id, FailureReason.CustomerRefused);

        Assert.Equal(OrderStatus.Returned, o.Status);
        Assert.Equal(3, _app.Tasks.GetById(t.Id)!.AttemptCount);

        var statuses = _app.TrackingService.GetTimeline(o.Id).Select(e => e.Status).ToList();
        Assert.Contains(OrderStatus.Returning, statuses);
        Assert.Equal(OrderStatus.Returned, statuses[^1]);

        var inv = _app.Invoices.GetByOrderId(o.Id)!;                 // BR9
        Assert.True(inv.IsReturnInvoice);
        Assert.Equal(_app.Fees.ReturnFee(o), inv.Subtotal);
        Assert.Equal(Math.Round(o.ShippingFee / 2, 0, MidpointRounding.AwayFromZero), inv.Subtotal);
        Assert.Empty(_app.Billing.GetPayments(o.Id));                // hàng hoàn thì không thu COD

        Assert.Equal(0, _app.Shippers.GetById("S002")!.ActiveCount);
        Assert.Throws<BusinessRuleException>(() => _app.Delivery.ReportFailure(t.Id, FailureReason.Other));   // BR8
    }

    [Fact]
    public void ActiveTasks_ListsOnlyOpenTasksOfShipper()
    {
        var (_, t1) = _app.CreateAssigned(shipper: "S002");
        var (_, t2) = _app.CreateAssigned(shipper: "S001");
        var list = _app.Delivery.GetActiveTasks("S002");
        Assert.Single(list);
        Assert.Equal(t1.Id, list[0].TaskId);
        Assert.NotEqual(t1.Id, t2.Id);
    }

    [Fact]
    public void GetShipper_Unknown_Throws() =>
        Assert.Throws<EntityNotFoundException>(() => _app.Delivery.GetShipper("S404"));
}

public class B5_ReportTests
{
    private readonly TestApp _app = new();

    [Fact]
    public void Summary_CountsByStatus_TotalFee_SuccessRate()
    {
        // 1 đơn giao xong, 1 đơn bị hoàn, 1 đơn hủy, 1 đơn mới
        var (_, t1) = _app.CreateAssigned(TestApp.Request(weight: 1));
        _app.GoOut(t1); _app.Delivery.CompleteDelivery(t1.Id);

        var (_, t2) = _app.CreateAssigned(TestApp.Request(weight: 1));
        _app.GoOut(t2);
        _app.Delivery.ReportFailure(t2.Id, FailureReason.Other); _app.Delivery.Redeliver(t2.Id);
        _app.Delivery.ReportFailure(t2.Id, FailureReason.Other); _app.Delivery.Redeliver(t2.Id);
        _app.Delivery.ReportFailure(t2.Id, FailureReason.Other);

        var cancelled = _app.Create(TestApp.Request(weight: 1));
        _app.OrderService.CancelOrder(cancelled.Id);
        _app.Create(TestApp.Request(weight: 1));

        var today = _app.Time.GetLocalNow().DateTime;
        var s = _app.Report.Summary(today, today);

        Assert.Equal(4, s.TotalOrders);
        Assert.Equal(1, s.CountByStatus[OrderStatus.Delivered]);
        Assert.Equal(1, s.CountByStatus[OrderStatus.Returned]);
        Assert.Equal(1, s.CountByStatus[OrderStatus.Cancelled]);
        Assert.Equal(1, s.CountByStatus[OrderStatus.Created]);
        Assert.Equal(45_000m, s.TotalFee);          // 3 đơn × 15.000, trừ đơn hủy
        Assert.Equal(0.5m, s.SuccessRate);          // 1 / (1 + 1)
    }

    [Fact]
    public void ShipperIncome_SumsCommission_InRange()
    {
        var (_, t) = _app.CreateAssigned(TestApp.Request(weight: 1));   // cước 15.000 → 10.500
        _app.GoOut(t); _app.Delivery.CompleteDelivery(t.Id);
        var today = _app.Time.GetLocalNow().DateTime;
        Assert.Equal(10_500m, _app.Report.ShipperIncome("S002", today, today));
        Assert.Equal(0m, _app.Report.ShipperIncome("S001", today, today));
        Assert.Equal(0m, _app.Report.ShipperIncome("S002", today.AddDays(1), today.AddDays(2)));
    }

    [Fact]
    public void Summary_FiltersByDate()
    {
        _app.Create();
        _app.Time.Advance(TimeSpan.FromDays(10));
        _app.Create();
        var d = _app.Time.GetLocalNow().DateTime;
        Assert.Equal(1, _app.Report.Summary(d, d).TotalOrders);
        Assert.Equal(2, _app.Report.Summary(d.AddDays(-30), d).TotalOrders);
    }

    [Fact]
    public void InvalidRange_Throws()
    {
        var d = DateTime.Today;
        Assert.Throws<ValidationException>(() => _app.Report.Summary(d.AddDays(1), d));
    }

    [Fact]
    public void SuccessRate_NoFinishedOrders_IsZero()
    {
        _app.Create();
        var d = _app.Time.GetLocalNow().DateTime;
        Assert.Equal(0m, _app.Report.SuccessRate(d, d));
    }

    [Fact]
    public void Commission_OnlyForDelivered()
    {
        var o = _app.Create();
        Assert.Throws<BusinessRuleException>(() => _app.Report.Commission(o));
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
