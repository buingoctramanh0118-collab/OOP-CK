using OOP_CK.Common;
using OOP_CK.Models;

namespace OOP_CK.Patterns.Fee;

public class InsuranceSurcharge : FeeDecorator
{
    private readonly AppConfig _config;

    public InsuranceSurcharge(IFeeCalculator inner, AppConfig? config = null) : base(inner)
    {
        _config = config ?? AppConfig.Instance;
    }

    public override double Calculate(Order order)
    {
        double baseAmount = Inner.Calculate(order);
        if (!order.Parcel.NeedsInsurance())
        {
            return baseAmount;
        }

        double insurance = order.Parcel.DeclaredValue * _config.InsuranceRate;
        return Math.Round(baseAmount + insurance, 0, MidpointRounding.AwayFromZero);
    }
}
