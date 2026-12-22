namespace DeliveryManagement.App.Models;

public sealed class Dispatcher : Employee
{
    public Dispatcher(string id, string name, string phone, string email, DateTime hireDate)
        : base(id, name, phone, email, hireDate)
    {
    }
}
