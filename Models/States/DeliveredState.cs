using OOP_CK.Enums;

namespace OOP_CK.Models.States;

public class DeliveredState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.DELIVERED;
}
