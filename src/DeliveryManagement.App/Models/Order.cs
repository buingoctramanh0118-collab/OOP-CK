using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Patterns.State;

namespace DeliveryManagement.App.Models;
public sealed class Order
{
    private IOrderState _state = OrderStateFactory.For(OrderStatus.Created);

    public string Id { get; }
    public Customer Sender { get; }
    public string ReceiverName { get; }
    public string ReceiverPhone { get; }
    public Address PickupAddress { get; }
    public Address DeliveryAddress { get; }
    public Parcel Parcel { get; }
    public ServiceType ServiceType { get; }
    public PaymentMethod PaymentMethod { get; }
    public decimal CodAmount { get; }
    public decimal ShippingFee { get; private set; }
    public DateTime CreatedAt { get; }

    public OrderStatus Status => _state.Status;
    public bool IsCod => PaymentMethod == PaymentMethod.Cod;

    public Order(string id, Customer sender, string receiverName, string receiverPhone,
        Address pickupAddress, Address deliveryAddress, Parcel parcel,
        ServiceType serviceType, PaymentMethod paymentMethod, decimal codAmount, DateTime createdAt)
    {
        Id = Validator.ValidateRequired(id, "Mã đơn");
        Sender = sender ?? throw new ArgumentNullException(nameof(sender));
        ReceiverName = Validator.ValidateRequired(receiverName, "Tên người nhận");
        ReceiverPhone = Validator.ValidatePhone(receiverPhone, "SĐT người nhận");   // BR12
        PickupAddress = pickupAddress ?? throw new ValidationException("Địa chỉ lấy hàng không được để trống.");
        DeliveryAddress = deliveryAddress ?? throw new ValidationException("Địa chỉ giao hàng không được để trống.");
        Parcel = parcel ?? throw new ArgumentNullException(nameof(parcel));
        ServiceType = serviceType;
        PaymentMethod = paymentMethod;
        CreatedAt = createdAt;

        if (codAmount < 0)
        {
            throw new ValidationException("Tiền thu hộ (COD) không được âm.");
        }

        if (paymentMethod == PaymentMethod.Cod && codAmount <= 0)
        {
            throw new ValidationException("Đơn COD phải có số tiền thu hộ lớn hơn 0.");
        }

        if (paymentMethod == PaymentMethod.Prepaid && codAmount != 0)
        {
            throw new ValidationException("Đơn trả trước không có tiền thu hộ (COD phải bằng 0).");
        }

        CodAmount = codAmount;
    }

    public bool IsSameProvince() => PickupAddress.IsSameProvince(DeliveryAddress);

    public void SetShippingFee(decimal fee)
    {
        if (fee < 0)
        {
            throw new ValidationException("Cước không được âm.");
        }

        if (Status != OrderStatus.Created)
        {
            throw new BusinessRuleException("Chỉ gán cước khi đơn đang ở trạng thái Created.");
        }

        ShippingFee = fee;
    }

    // ---- Các hành động: giao hết cho trạng thái hiện tại (State) ----
    public void Assign() => _state.Assign(this);
    public void Cancel() => _state.Cancel(this);
    public void PickUp() => _state.PickUp(this);
    public void StartTransit() => _state.StartTransit(this);
    public void OutForDelivery() => _state.OutForDelivery(this);
    public void Complete() => _state.Complete(this);
    public void Fail() => _state.Fail(this);
    public void Redeliver() => _state.Redeliver(this);
    public void StartReturn() => _state.StartReturn(this);
    public void FinishReturn() => _state.FinishReturn(this);

    /// <summary>Chỉ các lớp trạng thái (cùng assembly) được đổi trạng thái.</summary>
    internal void TransitionTo(OrderStatus next) => _state = OrderStateFactory.For(next);

    /// <summary>Dựng lại đơn từ nơi lưu trữ (không đi qua kiểm tra chuyển trạng thái).</summary>
    internal static Order Restore(string id, Customer sender, string receiverName, string receiverPhone,
        Address pickup, Address delivery, Parcel parcel, ServiceType serviceType, PaymentMethod method,
        decimal codAmount, decimal shippingFee, OrderStatus status, DateTime createdAt)
    {
        var order = new Order(id, sender, receiverName, receiverPhone, pickup, delivery, parcel,
            serviceType, method, codAmount, createdAt)
        {
            ShippingFee = shippingFee
        };
        order.TransitionTo(status);
        return order;
    }
}
