namespace DeliveryManagement.App.Models;

/// <summary>Điều phối viên: người duy nhất được phân công đơn và xem thống kê (tách khỏi Shipper vì quyền khác nhau).</summary>
public sealed class Dispatcher : Employee
{
    public Dispatcher(string id, string name, string phone, string email, DateTime hireDate)
        : base(id, name, phone, email, hireDate)
    {
    }
}
