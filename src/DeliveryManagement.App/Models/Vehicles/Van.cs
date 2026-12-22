namespace DeliveryManagement.App.Models.Vehicles;

/// <summary>Xe tải nhỏ: tải lớn (mặc định 500 kg).</summary>
public sealed class Van : Vehicle
{
    private readonly decimal _maxLoadKg;

    public Van(string plate, decimal maxLoadKg = 500m) : base(plate)
    {
        _maxLoadKg = maxLoadKg;
    }

    public override decimal MaxLoadKg => _maxLoadKg;
    public override string TypeName => "Van";
}
