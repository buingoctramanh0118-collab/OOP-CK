namespace DeliveryManagement.App.Models;

public abstract class Employee : Person
{
    public DateTime HireDate { get; }

    protected Employee(string id, string name, string phone, string email, DateTime hireDate)
        : base(id, name, phone, email)
    {
        HireDate = hireDate;
    }
}
