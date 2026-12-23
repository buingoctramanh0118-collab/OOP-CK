using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;

namespace DeliveryManagement.App.Patterns.Strategy;
public abstract class WeightBasedFee : IFeeCalculator
{
    private readonly AppConfig _config;

    protected WeightBasedFee(AppConfig config) => _config = config;

    protected abstract decimal BasePrice { get; }

    public decimal Calculate(Order order)
    {
        var region = order.IsSameProvince() ? 1m : _config.InterProvinceMultiplier;
        return (BasePrice + WeightSurcharge(order.Parcel.WeightKg)) * region;
    }

    private decimal WeightSurcharge(decimal kg)
    {
        foreach (var tier in _config.WeightTiers)
        {
            if (kg <= tier.UpToKg)
            {
                return tier.Surcharge;
            }
        }

        return _config.WeightTiers.Count == 0 ? 0m : _config.WeightTiers[^1].Surcharge;
    }
}

public sealed class StandardFee : WeightBasedFee
{
    private readonly AppConfig _c;
    public StandardFee(AppConfig config) : base(config) => _c = config;
    protected override decimal BasePrice => _c.StandardBasePrice;
}

public sealed class ExpressFee : WeightBasedFee
{
    private readonly AppConfig _c;
    public ExpressFee(AppConfig config) : base(config) => _c = config;
    protected override decimal BasePrice => _c.ExpressBasePrice;
}

public sealed class SameDayFee : WeightBasedFee
{
    private readonly AppConfig _c;
    public SameDayFee(AppConfig config) : base(config) => _c = config;
    protected override decimal BasePrice => _c.SameDayBasePrice;
}
