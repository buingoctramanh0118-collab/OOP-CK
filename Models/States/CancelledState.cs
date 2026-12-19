using OOP_CK.Enums;

namespace OOP_CK.Models.States;

public class CancelledState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.CANCELLED;
}
