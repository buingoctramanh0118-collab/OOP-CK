namespace DeliveryManagement.App.Enums;

/// <summary>
/// Các trạng thái trong vòng đời đơn hàng (máy trạng thái, BR5 và BR6).
/// Chuỗi hợp lệ: Created → Assigned → PickedUp → InTransit → OutForDelivery → Delivered;
/// nhánh lỗi: OutForDelivery → FailedAttempt → (giao lại | Returning → Returned);
/// Created/Assigned → Cancelled.
/// </summary>
public enum OrderStatus
{
    Created = 0,
    Assigned = 1,
    PickedUp = 2,
    InTransit = 3,
    OutForDelivery = 4,
    Delivered = 5,
    FailedAttempt = 6,
    Returning = 7,
    Returned = 8,
    Cancelled = 9
}
