namespace OOP_CK.Patterns.Observer;

public class CustomerNotifier : IOrderObserver
{
    private readonly List<string> _sentMessages = [];
    private readonly Action<string>? _sink;

    public IReadOnlyList<string> SentMessages => _sentMessages.AsReadOnly();

    public CustomerNotifier(Action<string>? sink = null)
    {
        _sink = sink;
    }

    public void OnStatusChanged(OrderStatusChanged e)
    {
        string sms = $"[SMS -> {e.Order.Sender.Phone}] Đơn {e.Order.OrderId}: {e.From} -> {e.To}. {e.Note}";
        _sentMessages.Add(sms);
        _sink?.Invoke(sms);
    }
}
