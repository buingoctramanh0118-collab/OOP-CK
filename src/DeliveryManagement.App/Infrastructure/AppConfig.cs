using System.Text.Json;

namespace DeliveryManagement.App.Infrastructure;

/// <summary>Một bậc khối lượng: kiện nặng tới <see cref="UpToKg"/> kg thì cộng <see cref="Surcharge"/>.</summary>
public sealed class WeightTier
{
    public decimal UpToKg { get; set; }
    public decimal Surcharge { get; set; }
}

/// <summary>
/// Các ngưỡng và tỷ lệ nghiệp vụ do nhóm tự đặt. Nằm trong file appsettings.json
/// để đổi số mà không phải sửa code. Giá trị mặc định ở đây dùng khi file không có.
/// </summary>
public sealed class AppConfig
{
    public string DataDirectory { get; set; } = "Data";

    // BR1
    public decimal MaxParcelKg { get; set; } = 50m;
    public decimal BulkyThresholdKg { get; set; } = 30m;

    // BR2
    public decimal StandardBasePrice { get; set; } = 15_000m;
    public decimal ExpressBasePrice { get; set; } = 25_000m;
    public decimal SameDayBasePrice { get; set; } = 40_000m;
    public decimal InterProvinceMultiplier { get; set; } = 1.5m;

    public List<WeightTier> WeightTiers { get; set; } = new()
    {
        new WeightTier { UpToKg = 2, Surcharge = 0 },
        new WeightTier { UpToKg = 5, Surcharge = 5_000 },
        new WeightTier { UpToKg = 10, Surcharge = 12_000 },
        new WeightTier { UpToKg = 20, Surcharge = 25_000 },
        new WeightTier { UpToKg = 50, Surcharge = 50_000 }
    };

    // BR3, BR4, BR11
    public decimal CodRate { get; set; } = 0.01m;
    public decimal CodMinFee { get; set; } = 5_000m;
    public decimal InsuranceThreshold { get; set; } = 5_000_000m;
    public decimal InsuranceRate { get; set; } = 0.005m;
    public decimal VipDiscountRate { get; set; } = 0.10m;

    // BR9, BR10, hóa đơn
    public decimal ReturnFeeRate { get; set; } = 0.5m;
    public decimal CommissionRate { get; set; } = 0.7m;
    public decimal VatRate { get; set; } = 0.10m;

    // BR7, BR8
    public int MaxActiveOrdersPerShipper { get; set; } = 15;
    public decimal MotorbikeMaxKg { get; set; } = 30m;
    public decimal VanMaxKg { get; set; } = 500m;
    public int MaxDeliveryAttempts { get; set; } = 3;

    /// <summary>Đọc cấu hình từ file JSON; file không có thì dùng mặc định.</summary>
    public static AppConfig Load(string path)
    {
        if (!File.Exists(path))
        {
            return new AppConfig();
        }

        try
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            };
            var cfg = JsonSerializer.Deserialize<AppConfig>(File.ReadAllText(path), options) ?? new AppConfig();
            cfg.WeightTiers = cfg.WeightTiers.OrderBy(t => t.UpToKg).ToList();
            return cfg;
        }
        catch (JsonException ex)
        {
            throw new DataAccessException($"File cấu hình '{path}' không đọc được: {ex.Message}", ex);
        }
    }
}
