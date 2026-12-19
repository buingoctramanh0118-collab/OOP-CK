using OOP_CK.Common;

namespace OOP_CK.Models.Vehicles;

/// <summary>
/// Lop truu tuong phuong tien van chuyen (da hinh CanCarry).
/// </summary>
public abstract class Vehicle
{
    public string Plate { get; }
    public double MaxLoadKg { get; }

    protected Vehicle(string plate, double maxLoadKg)
    {
        Plate = Validator.RequireNonEmpty(plate, "Biển số xe");
        MaxLoadKg = Validator.ValidatePositive(maxLoadKg, "Tải trọng tối đa");
    }

    public abstract bool CanCarry(Parcel parcel);
    public abstract string GetVehicleType();

    public override string ToString() => $"{GetVehicleType()} ({Plate}, tối đa {MaxLoadKg:0.##} kg)";
}
