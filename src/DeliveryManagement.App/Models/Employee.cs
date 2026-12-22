namespace DeliveryManagement.App.Models;

/// <summary>Nhân viên công ty (shipper, điều phối viên): có thêm ngày vào làm. Trừu tượng vì luôn là một vai trò cụ thể.</summary>
public abstract class Employee : Person
{
    public DateTime HireDate { get; }

    protected Employee(string id, string name, string phone, string email, DateTime hireDate)
        : base(id, name, phone, email)
    {
        HireDate = hireDate;
    }
}
