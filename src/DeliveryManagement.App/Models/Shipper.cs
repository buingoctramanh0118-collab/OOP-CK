using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models.Vehicles;

namespace DeliveryManagement.App.Models;

/// <summary>
/// Người nhận và giao đơn. Có xe, trạng thái và tải đang mang để kiểm BR7:
/// nhận thêm đơn khi tổng tải ≤ tải tối đa của xe và số đơn đang giao ≤ 15.
/// Shipper "có" Vehicle (kết tập: xe vẫn tồn tại khi shipper nghỉ).
/// </summary>
public sealed class Shipper : Employee
{
    public const int DefaultMaxActiveOrders = 15;

    public Vehicle Vehicle { get; }
    public ShipperStatus Status { get; }
    public int MaxActiveOrders { get; }
    public int ActiveCount { get; private set; }
    public decimal CurrentLoadKg { get; private set; }

    public Shipper(string id, string name, string phone, string email, DateTime hireDate,
        Vehicle vehicle, ShipperStatus status = ShipperStatus.Active, int maxActiveOrders = DefaultMaxActiveOrders)
        : base(id, name, phone, email, hireDate)
    {
        Vehicle = vehicle ?? throw new ArgumentNullException(nameof(vehicle));
        Status = status;
        MaxActiveOrders = maxActiveOrders;
    }

    /// <summary>BR7 (truy vấn): shipper nhận thêm kiện này được không?</summary>
    public bool CanTake(Parcel parcel) => GetRejectReason(parcel) is null;

    /// <summary>BR7: như <see cref="CanTake"/> nhưng vi phạm thì ném <see cref="BusinessRuleException"/> nêu rõ lý do.</summary>
    public void EnsureCanTake(Parcel parcel)
    {
        var reason = GetRejectReason(parcel);
        if (reason is not null)
        {
            throw new BusinessRuleException(reason);
        }
    }

    private string? GetRejectReason(Parcel parcel)
    {
        if (Status != ShipperStatus.Active)
        {
            return $"Shipper {Name} đang nghỉ, không nhận được đơn.";
        }

        if (ActiveCount >= MaxActiveOrders)
        {
            return $"Shipper {Name} đã đủ {MaxActiveOrders} đơn đang giao (BR7).";
        }

        if (!Vehicle.CanCarry(CurrentLoadKg + parcel.WeightKg))
        {
            return $"{Vehicle.TypeName} {Vehicle.Plate} chở tối đa {Vehicle.MaxLoadKg} kg; " +
                   $"đang mang {CurrentLoadKg} kg, thêm {parcel.WeightKg} kg là quá tải (BR7). Hãy đổi shipper hoặc xe.";
        }

        return null;
    }

    /// <summary>Nhận một kiện: tăng số đơn và tải. Phải gọi <see cref="EnsureCanTake"/> trước.</summary>
    public void TakeLoad(Parcel parcel)
    {
        EnsureCanTake(parcel);
        ActiveCount++;
        CurrentLoadKg += parcel.WeightKg;
    }

    /// <summary>Giải phóng một kiện (đã giao, đã hoàn hoặc bị hủy).</summary>
    public void ReleaseLoad(Parcel parcel)
    {
        ActiveCount = Math.Max(0, ActiveCount - 1);
        CurrentLoadKg = Math.Max(0m, CurrentLoadKg - parcel.WeightKg);
    }

    internal static Shipper Restore(string id, string name, string phone, string email, DateTime hireDate,
        Vehicle vehicle, ShipperStatus status, int maxActiveOrders, int activeCount, decimal currentLoadKg)
    {
        return new Shipper(id, name, phone, email, hireDate, vehicle, status, maxActiveOrders)
        {
            ActiveCount = activeCount,
            CurrentLoadKg = currentLoadKg
        };
    }
}
