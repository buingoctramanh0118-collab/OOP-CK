using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Services;

namespace DeliveryManagement.App.Patterns.Observer;
public sealed class BillingListener : IOrderObserver
{
    private readonly BillingService _billing;

    public BillingListener(BillingService billing) => _billing = billing;

    public void OnStatusChanged(OrderStatusChangedEvent e)
    {
        if (e.To == OrderStatus.Delivered)
        {
            if (e.Order.IsCod)
            {
                _billing.CollectCod(e.Order.Id);
            }

            _billing.IssueInvoice(e.Order.Id);
        }
        else if (e.To == OrderStatus.Returned)
        {
            _billing.IssueInvoice(e.Order.Id);
        }
    }
}
