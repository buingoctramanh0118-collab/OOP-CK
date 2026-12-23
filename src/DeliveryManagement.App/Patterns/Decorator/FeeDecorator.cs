using DeliveryManagement.App.Models;
using DeliveryManagement.App.Patterns.Strategy;

namespace DeliveryManagement.App.Patterns.Decorator;
public abstract class FeeDecorator : IFeeCalculator
{
    protected IFeeCalculator Inner { get; }

    protected FeeDecorator(IFeeCalculator inner) => Inner = inner;

    public abstract decimal Calculate(Order order);
}
