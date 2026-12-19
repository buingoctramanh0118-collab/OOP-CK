using OOP_CK.Models;

namespace OOP_CK.Patterns.Fee;

public abstract class FeeDecorator : IFeeCalculator
{
    protected readonly IFeeCalculator Inner;

    protected FeeDecorator(IFeeCalculator inner)
    {
        Inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    public abstract double Calculate(Order order);
}
