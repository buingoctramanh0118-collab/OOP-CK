namespace DeliveryManagement.App.Models.Vehicles;

/// <summary>Xe máy: tải thấp (mặc định 30 kg).</summary>
public sealed class Motorbike : Vehicle
{
    private readonly decimal _maxLoadKg;

    public Motorbike(string plate, decimal maxLoadKg = 30m) : base(plate)
    {
        _maxLoadKg = maxLoadKg;
    }

    public override decimal MaxLoadKg => _maxLoadKg;
    public override string TypeName => "Motorbike";
}
