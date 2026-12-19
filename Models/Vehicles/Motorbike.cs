using OOP_CK.Common;

namespace OOP_CK.Models.Vehicles;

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
