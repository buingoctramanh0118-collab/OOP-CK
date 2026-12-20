using OOP_CK.Common;
using OOP_CK.Enums;
using OOP_CK.Exceptions;
using OOP_CK.Models.Vehicles;

namespace OOP_CK.Models;

public class Shipper : Employee
{
    public Vehicle Vehicle { get; private set; }
    public ShipperStatus Status { get; private set; }
    public double CurrentLoadKg { get; private set; }
    public int ActiveTasks { get; private set; }

    public Shipper(
        string id,
        string fullName,
        string phone,
        string email,
        DateTime hireDate,
        Vehicle vehicle,
        ShipperStatus status = ShipperStatus.RANH,
        double currentLoadKg = 0,
        int activeTasks = 0,
        bool active = true)
        : base(id, fullName, phone, email, hireDate, active)
    {
        Vehicle = vehicle ?? throw new ArgumentNullException(nameof(vehicle));
        CurrentLoadKg = Validator.ValidateNonNegative(currentLoadKg, "Tải trọng hiện tại");

        if (activeTasks < 0)
        {
            throw new ValidationException("Số đơn đang giao không được âm.");
        }
        ActiveTasks = activeTasks;

        // Kiểm tra nhất quán trạng thái khởi tạo
        if (!Active && status != ShipperStatus.NGHI)
        {
            throw new BusinessRuleException("Nhân viên đã nghỉ việc thì trạng thái phải là NGHI.");
        }
        if (status == ShipperStatus.NGHI && (ActiveTasks > 0 || CurrentLoadKg > 0))
        {
            throw new BusinessRuleException("Shipper đang nghỉ không thể còn đơn hoặc tải đang giữ.");
        }
        if (status == ShipperStatus.RANH && ActiveTasks > 0)
        {
            throw new BusinessRuleException("Shipper có đơn đang giao thì không thể ở trạng thái RANH.");
        }
        if (status == ShipperStatus.DANG_GIAO && ActiveTasks == 0)
        {
            throw new BusinessRuleException("Shipper chưa có đơn nào thì không thể ở trạng thái DANG_GIAO.");
        }

        // Nếu không phải NGHI thì suy ra trạng thái chuẩn từ ActiveTasks
        Status = status == ShipperStatus.NGHI
            ? ShipperStatus.NGHI
            : (ActiveTasks > 0 ? ShipperStatus.DANG_GIAO : ShipperStatus.RANH);
    }

    public bool CanTake(Parcel parcel)
    {
        ArgumentNullException.ThrowIfNull(parcel);
        if (!Active || Status == ShipperStatus.NGHI)
        {
            return false;
        }

        int maxTasks = AppConfig.Instance.ShipperMaxActiveTasks;
        if (ActiveTasks >= maxTasks)
        {
            return false;
        }

        if (!Vehicle.CanCarry(parcel))
        {
            return false;
        }

        return CurrentLoadKg + parcel.WeightKg <= Vehicle.MaxLoadKg;
    }

    public void TakeLoad(double weightKg)
    {
        Validator.ValidatePositive(weightKg, "Khối lượng nhận thêm");
        if (!Active || Status == ShipperStatus.NGHI)
        {
            throw new BusinessRuleException($"Shipper {Id} đang nghỉ, không thể nhận đơn.");
        }
        if (ActiveTasks >= AppConfig.Instance.ShipperMaxActiveTasks)
        {
            throw new BusinessRuleException($"Shipper {Id} đã đạt tối đa {AppConfig.Instance.ShipperMaxActiveTasks} đơn đang giao (BR7).");
        }
        if (CurrentLoadKg + weightKg > Vehicle.MaxLoadKg)
        {
            throw new BusinessRuleException($"Shipper {Id} vượt quá tải trọng tối đa {Vehicle.MaxLoadKg:0.##} kg của xe (BR7).");
        }

        CurrentLoadKg = Math.Round(CurrentLoadKg + weightKg, 2);
        ActiveTasks++;
        Status = ShipperStatus.DANG_GIAO;
    }

    public void ReleaseLoad(double weightKg)
    {
        Validator.ValidatePositive(weightKg, "Khối lượng giải phóng");
        CurrentLoadKg = Math.Max(0, Math.Round(CurrentLoadKg - weightKg, 2));
        if (ActiveTasks > 0)
        {
            ActiveTasks--;
        }

        if (Status != ShipperStatus.NGHI)
        {
            Status = ActiveTasks == 0 ? ShipperStatus.RANH : ShipperStatus.DANG_GIAO;
        }
    }

    // Chuyển shipper sang trạng thái tạm nghỉ (NGHI)
    public void GoOffDuty()
    {
        if (!Active)
        {
            throw new BusinessRuleException($"Shipper {Id} đã nghỉ việc.");
        }
        if (ActiveTasks > 0 || CurrentLoadKg > 0)
        {
            throw new BusinessRuleException(
                $"Shipper {Id} còn {ActiveTasks} đơn / {CurrentLoadKg:0.##} kg, phải bàn giao xong mới được nghỉ.");
        }

        Status = ShipperStatus.NGHI;
    }

    // Cho shipper quay lại trạng thái sẵn sàng (RANH)
    public void GoAvailable()
    {
        if (!Active)
        {
            throw new BusinessRuleException($"Shipper {Id} đã nghỉ việc, không thể quay lại làm việc.");
        }

        Status = ActiveTasks > 0 ? ShipperStatus.DANG_GIAO : ShipperStatus.RANH;
    }

    public void ChangeVehicle(Vehicle newVehicle)
    {
        newVehicle ??= throw new ArgumentNullException(nameof(newVehicle));

        if (CurrentLoadKg > newVehicle.MaxLoadKg)
        {
            throw new BusinessRuleException(
                $"Không thể đổi sang xe {newVehicle.LicensePlate}: tải hiện tại {CurrentLoadKg:0.##} kg vượt quá mức tối đa {newVehicle.MaxLoadKg:0.##} kg.");
        }

        Vehicle = newVehicle;
    }

    public override string GetRole() => "SHIPPER";
}