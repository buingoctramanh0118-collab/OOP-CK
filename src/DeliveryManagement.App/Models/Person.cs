using DeliveryManagement.App.Infrastructure;

namespace DeliveryManagement.App.Models;

/// <summary>
/// Người dùng hệ thống có mã, tên, SĐT, email. Là lớp trừu tượng vì không có "người chung chung" nào được tạo ra.
/// </summary>
public abstract class Person
{
    public string Id { get; }
    public string Name { get; }
    public string Phone { get; }
    public string Email { get; }

    protected Person(string id, string name, string phone, string email)
    {
        Id = Validator.ValidateRequired(id, "Mã");
        Name = Validator.ValidateRequired(name, "Tên");
        Phone = Validator.ValidatePhone(phone);          // BR12
        Email = (email ?? string.Empty).Trim();
    }

    public override string ToString() => $"{Id} - {Name}";
}
