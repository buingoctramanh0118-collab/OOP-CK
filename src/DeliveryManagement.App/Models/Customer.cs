using DeliveryManagement.App.Enums;

namespace DeliveryManagement.App.Models;

public sealed class Customer : Person
{
    public CustomerTier Tier { get; }
    public Address Address { get; }

    public Customer(string id, string name, string phone, string email, CustomerTier tier, Address address)
        : base(id, name, phone, email)
    {
        Tier = tier;
        Address = address ?? throw new ArgumentNullException(nameof(address));
    }

    public bool IsVip() => Tier == CustomerTier.Vip;
}
