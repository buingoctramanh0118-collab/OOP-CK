using OOP_CK.Enums;
using OOP_CK.Services;

namespace OOP_CK.Patterns.Observer;

public class BillingListener : IOrderObserver
{
    private readonly BillingService _billingService;

    public BillingListener(BillingService billingService)
    {
        _billingService = billingService ?? throw new ArgumentNullException(nameof(billingService));
    }

    public void OnStatusChanged(OrderStatusChanged e)
    {
        if (e.To != OrderStatus.DELIVERED)
        {
            return;
        }

        if (e.Order.CodAmount > 0)
        {
            _billingService.CollectCod(e.Order);
        }

        _billingService.IssueInvoice(e.Order.OrderId);
    }
}
