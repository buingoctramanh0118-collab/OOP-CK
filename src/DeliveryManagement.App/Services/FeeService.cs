using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Patterns.Decorator;
using DeliveryManagement.App.Patterns.Strategy;

namespace DeliveryManagement.App.Services;
public sealed class FeeService
{
    private readonly AppConfig _config;

    public FeeService(AppConfig config) => _config = config;
    public decimal CalculateFee(Order order) =>
        Math.Round(BuildCalculator(order).Calculate(order), 0, MidpointRounding.AwayFromZero);
    public IFeeCalculator BuildCalculator(Order order)
    {
        IFeeCalculator calc = order.ServiceType switch
        {
            ServiceType.Standard => new StandardFee(_config),
            ServiceType.Express => new ExpressFee(_config),
            ServiceType.SameDay => new SameDayFee(_config),
            _ => throw new BusinessRuleException($"Dịch vụ '{order.ServiceType}' không được hỗ trợ.")
        };

        if (order.IsCod)
        {
            calc = new CodSurcharge(calc, _config);                      // BR3
        }

        if (order.Parcel.NeedsInsurance(_config.InsuranceThreshold))
        {
            calc = new InsuranceSurcharge(calc, _config);                // BR4
        }

        if (order.Sender.IsVip())
        {
            calc = new VipDiscount(calc, _config);                       // BR11
        }

        return calc;
    }
    public decimal ReturnFee(Order order) =>
        Math.Round(order.ShippingFee * _config.ReturnFeeRate, 0, MidpointRounding.AwayFromZero);
}
