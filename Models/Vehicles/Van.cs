using OOP_CK.Common;

namespace OOP_CK.Models.Vehicles;

/// <summary>
/// Xe tai nho: tai toi da 500kg, cho duoc hang cong kenh.
/// </summary>
public class Van : Vehicle
{
    public Van(string plate)
        : base(plate, AppConfig.Instance.VanMaxLoadKg) { }

    public Van(string plate, double maxLoadKg)
        : base(plate, maxLoadKg) { }

    public override bool CanCarry(Parcel parcel)
    {
        ArgumentNullException.ThrowIfNull(parcel);
        return parcel.WeightKg <= MaxLoadKg;
    }

    public override string GetVehicleType() => "Xe tải nhỏ";
}
