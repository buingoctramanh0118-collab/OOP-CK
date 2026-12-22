using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;

namespace DeliveryManagement.App.Patterns.State;

public abstract class BaseOrderState : IOrderState
{
    public abstract OrderStatus Status { get; }

    public virtual void Assign(Order order) => throw Reject("phân công");
    public virtual void Cancel(Order order) => throw Reject("hủy");
    public virtual void PickUp(Order order) => throw Reject("lấy hàng");
    public virtual void StartTransit(Order order) => throw Reject("bắt đầu vận chuyển");
    public virtual void OutForDelivery(Order order) => throw Reject("đi giao");
    public virtual void Complete(Order order) => throw Reject("xác nhận giao thành công");
    public virtual void Fail(Order order) => throw Reject("báo giao thất bại");
    public virtual void Redeliver(Order order) => throw Reject("giao lại");
    public virtual void StartReturn(Order order) => throw Reject("chuyển hoàn hàng");
    public virtual void FinishReturn(Order order) => throw Reject("hoàn tất hoàn hàng");

    private BusinessRuleException Reject(string action) =>
        new($"Không thể {action} khi đơn đang ở trạng thái {Status}.");
}
