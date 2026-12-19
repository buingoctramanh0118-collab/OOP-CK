using OOP_CK.Common;
using OOP_CK.Models;

namespace OOP_CK.Patterns.Fee;

public class CodSurcharge : FeeDecorator
{
    private readonly AppConfig _config;

    public CodSurcharge(IFeeCalculator inner, AppConfig? config = null) : base(inner)
    {
        _config = config ?? AppConfig.Instance;
    }

    public override double Calculate(Order order)
    {
        double baseAmount = Inner.Calculate(order);
        if (order.CodAmount <= 0)
        {
            return baseAmount;
        }

        double surcharge = Math.Max(order.CodAmount * _config.CodRate, _config.CodMin);
        return Math.Round(baseAmount + surcharge, 0, MidpointRounding.AwayFromZero);
    }
}
