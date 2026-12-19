using OOP_CK.Common;
using OOP_CK.Exceptions;

namespace OOP_CK.Models;

public class Parcel
{
    private double _weightKg;
    private double _declaredValue;

    public string Description { get; private set; }
    public double WeightKg => _weightKg;
    public int LengthCm { get; private set; }
    public int WidthCm { get; private set; }
    public int HeightCm { get; private set; }
    public double DeclaredValue => _declaredValue;

    public Parcel(string description, double weightKg, int lengthCm, int widthCm, int heightCm, double declaredValue)
    {
        Description = Validator.RequireNonEmpty(description, "Mô tả hàng hóa");
        SetWeightKg(weightKg);
        LengthCm = Validator.ValidatePositive(lengthCm, "Chiều dài (cm)");
        WidthCm = Validator.ValidatePositive(widthCm, "Chiều rộng (cm)");
        HeightCm = Validator.ValidatePositive(heightCm, "Chiều cao (cm)");
        SetDeclaredValue(declaredValue);
    }

    public void SetWeightKg(double weightKg)
    {
        double maxWeight = AppConfig.Instance.ParcelMaxWeightKg;
        if (double.IsNaN(weightKg) || weightKg <= 0 || weightKg > maxWeight)
        {
            throw new ValidationException($"Khối lượng kiện hàng phải nằm trong khoảng (0, {maxWeight}] kg (BR1).");
        }
        _weightKg = weightKg;
    }

    public void SetDeclaredValue(double declaredValue)
    {
        _declaredValue = Validator.ValidateNonNegative(declaredValue, "Giá trị khai báo");
    }

    public bool IsBulky()
    {
        int limit = AppConfig.Instance.ParcelBulkyMaxDimensionCm;
        int maxDimension = Math.Max(LengthCm, Math.Max(WidthCm, HeightCm));
        return maxDimension > limit;
    }

    public bool NeedsInsurance()
    {
        return _declaredValue > AppConfig.Instance.InsuranceThreshold;
    }

    public override string ToString()
        => $"{Description} ({WeightKg:0.##} kg, {LengthCm}x{WidthCm}x{HeightCm} cm, khai báo {DeclaredValue:N0}đ)";
}
