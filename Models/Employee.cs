namespace OOP_CK.Models;

public abstract class Employee : Person
{
    public DateTime HireDate { get; }
    public bool Active { get; private set; }

    protected Employee(string id, string fullName, string phone, string email, DateTime hireDate, bool active = true)
        : base(id, fullName, phone, email)
    {
        HireDate = hireDate;
        Active = active;
    }

    public void Deactivate() => Active = false;
    public void Activate() => Active = true;
}
