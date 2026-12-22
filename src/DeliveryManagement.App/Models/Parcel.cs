using DeliveryManagement.App.Infrastructure;

namespace DeliveryManagement.App.Models;
public sealed class Parcel
{
    public const decimal DefaultMaxWeightKg = 50m;
    public const decimal DefaultInsuranceThreshold = 5_000_000m;
    public const decimal DefaultBulkyThresholdKg = 30m;

    public decimal WeightKg { get; }
    public decimal DeclaredValue { get; }

    public Parcel(decimal weightKg, decimal declaredValue, decimal maxWeightKg = DefaultMaxWeightKg)
    {
        if (weightKg <= 0 || weightKg > maxWeightKg)
        {
            throw new ValidationException($"Khối lượng kiện phải lớn hơn 0 và không quá {maxWeightKg} kg (nhập: {weightKg}).");
        }

        if (declaredValue < 0)
        {
            throw new ValidationException("Giá trị khai báo không được âm.");
        }

        WeightKg = weightKg;
        DeclaredValue = declaredValue;
    }

    public bool NeedsInsurance(decimal threshold = DefaultInsuranceThreshold) => DeclaredValue > threshold;
    public bool IsBulky(decimal thresholdKg = DefaultBulkyThresholdKg) => WeightKg > thresholdKg;
}
