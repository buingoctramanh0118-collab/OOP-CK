using OOP_CK.Common;
using OOP_CK.Models;

namespace OOP_CK.Patterns.Fee;

public class VipDiscount : FeeDecorator
{
    private readonly AppConfig _config;

    public VipDiscount(IFeeCalculator inner, AppConfig? config = null) : base(inner)
    {
        _config = config ?? AppConfig.Instance;
    }

    public override double Calculate(Order order)
    {
        double baseAmount = Inner.Calculate(order);
        if (!order.Sender.IsVip())
        {
            return baseAmount;
        }

        double discounted = baseAmount * (1.0 - _config.VipDiscount);
        return Math.Round(discounted, 0, MidpointRounding.AwayFromZero);
    }
}
