namespace OOP_CK.Patterns.Observer;

public class OrderStatusPublisher
{
    private readonly List<IOrderObserver> _observers = [];

    public void Subscribe(IOrderObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Unsubscribe(IOrderObserver observer)
    {
        if (observer is not null)
        {
            _observers.Remove(observer);
        }
    }

    public void Publish(OrderStatusChanged e)
    {
        ArgumentNullException.ThrowIfNull(e);
        foreach (IOrderObserver observer in _observers.ToList())
        {
            observer.OnStatusChanged(e);
        }
    }
}
