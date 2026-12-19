using OOP_CK.Common;

namespace OOP_CK.Models.Vehicles;

/// <summary>
/// Xe may: tai toi da 30kg va khong cho kien hang cong kenh (> 60cm).
/// </summary>
public class Motorbike : Vehicle
{
    public Motorbike(string plate)
        : base(plate, AppConfig.Instance.MotorbikeMaxLoadKg) { }

    public Motorbike(string plate, double maxLoadKg)
        : base(plate, maxLoadKg) { }

    public override bool CanCarry(Parcel parcel)
    {
        ArgumentNullException.ThrowIfNull(parcel);
        return parcel.WeightKg <= MaxLoadKg && !parcel.IsBulky();
    }

    public override string GetVehicleType() => "Xe máy";
}
