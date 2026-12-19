using OOP_CK.Common;

namespace OOP_CK.Models;

public abstract class Person
{
    public string Id { get; }
    public string FullName { get; private set; }
    public string Phone { get; private set; }
    public string Email { get; private set; }

    protected Person(string id, string fullName, string phone, string email)
    {
        Id = Validator.RequireNonEmpty(id, "Mã định danh");
        FullName = Validator.RequireNonEmpty(fullName, "Họ tên");
        Phone = Validator.ValidatePhone(phone, "Số điện thoại");
        Email = Validator.ValidateEmail(email);
    }

    public void UpdateContact(string fullName, string phone, string email)
    {
        FullName = Validator.RequireNonEmpty(fullName, "Họ tên");
        Phone = Validator.ValidatePhone(phone, "Số điện thoại");
        Email = Validator.ValidateEmail(email);
    }

    public abstract string GetRole();

    public override string ToString() => $"[{Id}] {FullName} ({GetRole()}) - {Phone}";
}
