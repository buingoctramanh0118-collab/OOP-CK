using OOP_CK.Enums;
using OOP_CK.Exceptions;

namespace OOP_CK.Models.States;

/// <summary>
/// Lop co so mac dinh nem BusinessRuleException cho moi hanh dong khong hop le (BR6).
/// </summary>
public abstract class BaseOrderState : IOrderState
{
    public abstract OrderStatus Status { get; }

    protected BusinessRuleException IllegalAction(string action)
        => new($"Không thể {action} khi đơn đang ở trạng thái {Status}.");

    public virtual void Assign(Order order) => throw IllegalAction("phân công shipper");
    public virtual void PickUp(Order order) => throw IllegalAction("lấy hàng");
    public virtual void StartDelivery(Order order) => throw IllegalAction("bắt đầu giao hàng");
    public virtual void Complete(Order order) => throw IllegalAction("hoàn tất giao hàng");
    public virtual void Fail(Order order) => throw IllegalAction("báo giao thất bại");
    public virtual void ReturnToSender(Order order) => throw IllegalAction("hoàn hàng về người gửi");
    public virtual void Cancel(Order order) => throw IllegalAction("hủy đơn");
}
