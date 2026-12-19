using OOP_CK.Common;
using OOP_CK.Models;

namespace OOP_CK.Patterns.Fee;

public interface IFeeCalculator
{
    double Calculate(Order order);
}

public abstract class BaseServiceFee : IFeeCalculator
{
    protected AppConfig Config { get; }
    protected abstract double BaseFeeForFirstKg { get; }

    protected BaseServiceFee(AppConfig? config = null)
    {
        Config = config ?? AppConfig.Instance;
    }

    public double Calculate(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        double extraKg = Math.Max(0, order.Parcel.WeightKg - 1.0);
        int halfKgSteps = (int)Math.Ceiling(extraKg / 0.5);
        double fee = BaseFeeForFirstKg + halfKgSteps * Config.ExtraPerHalfKg;

        if (order.IsInterProvince())
        {
            fee *= Config.InterProvinceFactor;
        }

        return Math.Round(fee, 0, MidpointRounding.AwayFromZero);
    }
}
