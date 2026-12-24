using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Patterns.State;
using Xunit;

namespace DeliveryManagement.Tests;

public class StateTests
{
    private static Order NewOrder()
    {
        var c = new Customer("C9", "Khách", "0900000009", "", CustomerTier.Regular, TestApp.HcmAddress);
        return new Order("O1", c, "Nhận", "0911111111", TestApp.HcmAddress, TestApp.HcmAddress,
            new Parcel(1, 0), ServiceType.Standard, PaymentMethod.Prepaid, 0, DateTime.Now);
    }

    [Fact]
    public void HappyPath_Created_To_Delivered()
    {
        var o = NewOrder();
        Assert.Equal(OrderStatus.Created, o.Status);
        o.Assign(); Assert.Equal(OrderStatus.Assigned, o.Status);
        o.PickUp(); Assert.Equal(OrderStatus.PickedUp, o.Status);
        o.StartTransit(); Assert.Equal(OrderStatus.InTransit, o.Status);
        o.OutForDelivery(); Assert.Equal(OrderStatus.OutForDelivery, o.Status);
        o.Complete(); Assert.Equal(OrderStatus.Delivered, o.Status);
    }

    [Fact]
    public void BR6_CannotSkipStates()
    {
        var o = NewOrder();
        Assert.Throws<BusinessRuleException>(() => o.PickUp());     // chưa phân công
        Assert.Throws<BusinessRuleException>(() => o.Complete());   // chưa lấy hàng mà đã "giao xong"
        o.Assign();
        Assert.Throws<BusinessRuleException>(() => o.Complete());
        o.PickUp();
        Assert.Throws<BusinessRuleException>(() => o.Complete());   // PickedUp chưa được giao thẳng
    }

    [Fact]
    public void Complete_AllowedFromInTransit_And_OutForDelivery()
    {
        var a = NewOrder(); a.Assign(); a.PickUp(); a.StartTransit(); a.Complete();
        Assert.Equal(OrderStatus.Delivered, a.Status);
        var b = NewOrder(); b.Assign(); b.PickUp(); b.StartTransit(); b.OutForDelivery(); b.Complete();
        Assert.Equal(OrderStatus.Delivered, b.Status);
    }

    [Fact]
    public void BR5_Cancel_OnlyFromCreatedOrAssigned()
    {
        var a = NewOrder(); a.Cancel();
        Assert.Equal(OrderStatus.Cancelled, a.Status);

        var b = NewOrder(); b.Assign(); b.Cancel();
        Assert.Equal(OrderStatus.Cancelled, b.Status);

        var c = NewOrder(); c.Assign(); c.PickUp();
        Assert.Throws<BusinessRuleException>(() => c.Cancel());
    }

    [Fact]
    public void FailedPath_Redeliver_Or_Return()
    {
        var o = NewOrder(); o.Assign(); o.PickUp(); o.StartTransit(); o.OutForDelivery();
        o.Fail(); Assert.Equal(OrderStatus.FailedAttempt, o.Status);
        o.Redeliver(); Assert.Equal(OrderStatus.OutForDelivery, o.Status);
        o.Fail(); o.StartReturn(); Assert.Equal(OrderStatus.Returning, o.Status);
        o.FinishReturn(); Assert.Equal(OrderStatus.Returned, o.Status);
    }

    [Theory]
    [InlineData(OrderStatus.Delivered)]
    [InlineData(OrderStatus.Returned)]
    [InlineData(OrderStatus.Cancelled)]
    public void TerminalStates_RejectEverything(OrderStatus terminal)
    {
        var s = OrderStateFactory.For(terminal);
        var o = NewOrder();
        Assert.Throws<BusinessRuleException>(() => s.Assign(o));
        Assert.Throws<BusinessRuleException>(() => s.Cancel(o));
        Assert.Throws<BusinessRuleException>(() => s.PickUp(o));
        Assert.Throws<BusinessRuleException>(() => s.Complete(o));
        Assert.Throws<BusinessRuleException>(() => s.Fail(o));
    }

    [Fact]
    public void EveryStatus_HasAStateClass()
    {
        foreach (var st in Enum.GetValues<OrderStatus>())
        {
            Assert.Equal(st, OrderStateFactory.For(st).Status);
        }
    }

    [Fact]
    public void SetShippingFee_OnlyWhileCreated()
    {
        var o = NewOrder();
        o.SetShippingFee(1000);
        o.Assign();
        Assert.Throws<BusinessRuleException>(() => o.SetShippingFee(2000));
    }

    [Fact]
    public void Order_CodRules()
    {
        var c = new Customer("C9", "Khách", "0900000009", "", CustomerTier.Regular, TestApp.HcmAddress);
        Assert.Throws<ValidationException>(() => new Order("O", c, "N", "0911111111", TestApp.HcmAddress,
            TestApp.HcmAddress, new Parcel(1, 0), ServiceType.Standard, PaymentMethod.Cod, 0, DateTime.Now));
        Assert.Throws<ValidationException>(() => new Order("O", c, "N", "0911111111", TestApp.HcmAddress,
            TestApp.HcmAddress, new Parcel(1, 0), ServiceType.Standard, PaymentMethod.Prepaid, 5, DateTime.Now));
        Assert.Throws<ValidationException>(() => new Order("O", c, "N", "12345", TestApp.HcmAddress,
            TestApp.HcmAddress, new Parcel(1, 0), ServiceType.Standard, PaymentMethod.Prepaid, 0, DateTime.Now));
    }
}
