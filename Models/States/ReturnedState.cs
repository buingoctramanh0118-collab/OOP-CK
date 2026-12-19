using OOP_CK.Enums;

namespace OOP_CK.Models.States;

public class ReturnedState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.RETURNED;
}
