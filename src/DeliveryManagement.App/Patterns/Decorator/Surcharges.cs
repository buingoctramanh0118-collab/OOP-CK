using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Patterns.Strategy;

namespace DeliveryManagement.App.Patterns.Decorator;
public sealed class CodSurcharge : FeeDecorator
{
    private readonly AppConfig _c;
    public CodSurcharge(IFeeCalculator inner, AppConfig config) : base(inner) => _c = config;

    public override decimal Calculate(Order order) =>
        Inner.Calculate(order) + Math.Max(order.CodAmount * _c.CodRate, _c.CodMinFee);
}
public sealed class InsuranceSurcharge : FeeDecorator
{
    private readonly AppConfig _c;
    public InsuranceSurcharge(IFeeCalculator inner, AppConfig config) : base(inner) => _c = config;

    public override decimal Calculate(Order order) =>
        Inner.Calculate(order) + order.Parcel.DeclaredValue * _c.InsuranceRate;
}
public sealed class VipDiscount : FeeDecorator
{
    private readonly AppConfig _c;
    public VipDiscount(IFeeCalculator inner, AppConfig config) : base(inner) => _c = config;

    public override decimal Calculate(Order order) =>
        Inner.Calculate(order) * (1m - _c.VipDiscountRate);
}
