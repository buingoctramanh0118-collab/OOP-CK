using OOP_CK.Enums;

namespace OOP_CK.Models;

public class Customer : Person
{
    private readonly List<Address> _addresses = [];

    public CustomerTier Tier { get; private set; }
    public IReadOnlyList<Address> Addresses => _addresses.AsReadOnly();

    public Customer(string id, string fullName, string phone, string email, CustomerTier tier = CustomerTier.THUONG)
        : base(id, fullName, phone, email)
    {
        Tier = tier;
    }

    public bool IsVip() => Tier == CustomerTier.VIP;

    public void SetTier(CustomerTier tier)
    {
        Tier = tier;
    }

    public void AddAddress(Address address)
    {
        ArgumentNullException.ThrowIfNull(address);
        if (!_addresses.Contains(address))
        {
            _addresses.Add(address);
        }
    }

    public override string GetRole() => "KHACH";
}
