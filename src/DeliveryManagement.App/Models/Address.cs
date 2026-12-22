using DeliveryManagement.App.Infrastructure;

namespace DeliveryManagement.App.Models;
public sealed record Address
{
    public string Street { get; }
    public string Ward { get; }
    public string District { get; }
    public string Province { get; }

    public Address(string street, string ward, string district, string province)
    {
        Street = Validator.ValidateRequired(street, "Số nhà, đường");
        Ward = Validator.ValidateRequired(ward, "Phường/xã");
        District = Validator.ValidateRequired(district, "Quận/huyện");
        Province = Validator.ValidateRequired(province, "Tỉnh/thành phố");
    }

    public bool IsSameProvince(Address other) =>
        string.Equals(Province, other.Province, StringComparison.OrdinalIgnoreCase);

    public override string ToString() => $"{Street}, {Ward}, {District}, {Province}";
}
