namespace DeliveryManagement.App.Models.Vehicles;

/// <summary>
/// Xe của shipper. Trừu tượng vì mỗi loại xe có tải trọng khác nhau (đa hình): nơi dùng chỉ hỏi
/// <see cref="CanCarry"/>, không cần biết là xe gì (OCP, LSP).
/// </summary>
public abstract class Vehicle
{
    public string Plate { get; }

    protected Vehicle(string plate)
    {
        Plate = string.IsNullOrWhiteSpace(plate) ? throw new ArgumentException("Biển số không được rỗng.", nameof(plate)) : plate.Trim();
    }

    /// <summary>Tải tối đa (kg).</summary>
    public abstract decimal MaxLoadKg { get; }

    /// <summary>Tên loại xe (dùng khi hiển thị và lưu file).</summary>
    public abstract string TypeName { get; }

    /// <summary>BR7: xe chở được tổng khối lượng <paramref name="totalKg"/> không?</summary>
    public virtual bool CanCarry(decimal totalKg) => totalKg > 0 && totalKg <= MaxLoadKg;
}
