namespace DeliveryManagement.App.Enums;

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
