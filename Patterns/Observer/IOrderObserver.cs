namespace OOP_CK.Patterns.Observer;

public interface IOrderObserver
{
    void OnStatusChanged(OrderStatusChanged e);
}
