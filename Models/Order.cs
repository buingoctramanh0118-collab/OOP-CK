using OOP_CK.Common;
using OOP_CK.Enums;
using OOP_CK.Models.States;

namespace OOP_CK.Models;

public class Order
{
    private IOrderState _state;

    public string OrderId { get; }
    public Customer Sender { get; }
    public string ReceiverName { get; private set; }
    public string ReceiverPhone { get; private set; }
    public Address PickupAddress { get; }
    public Address DeliveryAddress { get; }
    public Parcel Parcel { get; }
    public ServiceType ServiceType { get; }
    public PaymentMethod PaymentMethod { get; }
    public double CodAmount { get; }
    public double ShippingFee { get; private set; }
    public DateTime CreatedAt { get; }

    public OrderStatus Status => _state.Status;

    public Order(
        string orderId,
        Customer sender,
        string receiverName,
        string receiverPhone,
        Address pickupAddress,
        Address deliveryAddress,
        Parcel parcel,
        ServiceType serviceType,
        PaymentMethod paymentMethod,
        double codAmount,
        double shippingFee = 0,
        OrderStatus initialStatus = OrderStatus.CREATED,
        DateTime? createdAt = null)
    {
        OrderId = Validator.RequireNonEmpty(orderId, "Mã đơn hàng");
        Sender = sender ?? throw new ArgumentNullException(nameof(sender));
        ReceiverName = Validator.RequireNonEmpty(receiverName, "Tên người nhận");
        ReceiverPhone = Validator.ValidatePhone(receiverPhone, "SĐT người nhận");
        PickupAddress = pickupAddress ?? throw new ArgumentNullException(nameof(pickupAddress));
        DeliveryAddress = deliveryAddress ?? throw new ArgumentNullException(nameof(deliveryAddress));
        Parcel = parcel ?? throw new ArgumentNullException(nameof(parcel));
        ServiceType = serviceType;
        PaymentMethod = paymentMethod;
        CodAmount = Validator.ValidateNonNegative(codAmount, "Tiền thu hộ COD");
        ShippingFee = Validator.ValidateNonNegative(shippingFee, "Cước vận chuyển");
        _state = OrderStateFactory.Of(initialStatus);
        CreatedAt = createdAt ?? DateTime.Now;
    }

    public void SetShippingFee(double fee)
    {
        ShippingFee = Validator.ValidateNonNegative(fee, "Cước vận chuyển");
    }

    public bool IsInterProvince() => !PickupAddress.IsSameProvince(DeliveryAddress);

    internal void SetState(IOrderState newState)
    {
        _state = newState ?? throw new ArgumentNullException(nameof(newState));
    }

    public void Assign() => _state.Assign(this);
    public void PickUp() => _state.PickUp(this);
    public void StartDelivery() => _state.StartDelivery(this);
    public void Complete() => _state.Complete(this);
    public void Fail() => _state.Fail(this);
    public void ReturnToSender() => _state.ReturnToSender(this);
    public void Cancel() => _state.Cancel(this);

    public override string ToString()
        => $"[{OrderId}] {Sender.FullName} -> {ReceiverName} ({Status}) | {Parcel.WeightKg:0.##}kg | Cước: {ShippingFee:N0}đ | COD: {CodAmount:N0}đ";
}
