using OOP_CK.Common;

namespace OOP_CK.Models;

public class Dispatcher : Employee
{
    public string Zone { get; private set; }

    public Dispatcher(string id, string fullName, string phone, string email, DateTime hireDate, string zone, bool active = true)
        : base(id, fullName, phone, email, hireDate, active)
    {
        Zone = Validator.RequireNonEmpty(zone, "Khu vực phụ trách");
    }

    public override string GetRole() => "DIEU_PHOI";
}
