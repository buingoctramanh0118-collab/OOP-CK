using DeliveryManagement.App.Models;

namespace DeliveryManagement.App.Patterns.Strategy;
public interface IFeeCalculator
{
    decimal Calculate(Order order);
}
