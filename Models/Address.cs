using OOP_CK.Common;

namespace OOP_CK.Models;
public sealed class Address : IEquatable<Address>
{
    public string Street { get; }
    public string Ward { get; }
    public string District { get; }
    public string Province { get; }

    public Address(string street, string ward, string district, string province)
    {
        Street = Validator.RequireNonEmpty(street, "Số nhà/Đường");
        Ward = Validator.RequireNonEmpty(ward, "Phường/Xã");
        District = Validator.RequireNonEmpty(district, "Quận/Huyện");
        Province = Validator.RequireNonEmpty(province, "Tỉnh/Thành phố");
    }

    public bool IsSameProvince(Address? other)
    {
        if (other is null)
        {
            return false;
        }
        return string.Equals(Province.Trim(), other.Province.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    public bool Equals(Address? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return string.Equals(Street, other.Street, StringComparison.OrdinalIgnoreCase)
            && string.Equals(Ward, other.Ward, StringComparison.OrdinalIgnoreCase)
            && string.Equals(District, other.District, StringComparison.OrdinalIgnoreCase)
            && string.Equals(Province, other.Province, StringComparison.OrdinalIgnoreCase);
    }

    public override bool Equals(object? obj) => Equals(obj as Address);

    public override int GetHashCode()
    {
        return HashCode.Combine(
            Street.ToUpperInvariant(),
            Ward.ToUpperInvariant(),
            District.ToUpperInvariant(),
            Province.ToUpperInvariant());
    }

    public override string ToString() => $"{Street}, {Ward}, {District}, {Province}";
}
