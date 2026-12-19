using System.Globalization;
using OOP_CK.Exceptions;

namespace OOP_CK.Common;

public sealed class AppConfig
{
    private static readonly Lazy<AppConfig> _instance = new(() => LoadDefault());
    private readonly Dictionary<string, string> _values = new(StringComparer.OrdinalIgnoreCase);

    public static AppConfig Instance => _instance.Value;

    public string BaseDirectory { get; private set; } = Directory.GetCurrentDirectory();
    public string DataDirectory { get; private set; } = "Data";

    public double StandardBaseFee { get; private set; } = 15000;
    public double ExpressBaseFee { get; private set; } = 25000;
    public double SameDayBaseFee { get; private set; } = 40000;
    public double ExtraPerHalfKg { get; private set; } = 2500;
    public double InterProvinceFactor { get; private set; } = 1.5;

    public double CodRate { get; private set; } = 0.01;
    public double CodMin { get; private set; } = 5000;
    public double InsuranceThreshold { get; private set; } = 5000000;
    public double InsuranceRate { get; private set; } = 0.005;
    public double VipDiscount { get; private set; } = 0.10;

    public double VatRate { get; private set; } = 0.08;
    public double ReturnFeeRate { get; private set; } = 0.50;
    public double ShipperCommissionRate { get; private set; } = 0.70;

    public int ShipperMaxActiveTasks { get; private set; } = 15;
    public double MotorbikeMaxLoadKg { get; private set; } = 30;
    public double VanMaxLoadKg { get; private set; } = 500;
    public double ParcelMaxWeightKg { get; private set; } = 50;
    public int ParcelBulkyMaxDimensionCm { get; private set; } = 60;
    public int DeliveryMaxAttempts { get; private set; } = 3;

    public AppConfig() { }

    public static AppConfig LoadFrom(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new DataAccessException($"Không tìm thấy file cấu hình: {filePath}");
        }

        try
        {
            var config = new AppConfig();
            string fullPath = Path.GetFullPath(filePath);
            string? configDir = Path.GetDirectoryName(fullPath);
            string? projectRoot = configDir != null ? Path.GetDirectoryName(configDir) : null;
            config.BaseDirectory = projectRoot ?? Directory.GetCurrentDirectory();

            foreach (string rawLine in File.ReadAllLines(fullPath))
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
                {
                    continue;
                }

                int eqIndex = line.IndexOf('=');
                if (eqIndex <= 0)
                {
                    continue;
                }

                string key = line[..eqIndex].Trim();
                string value = line[(eqIndex + 1)..].Trim();
                config._values[key] = value;
            }

            config.ApplyValues();
            return config;
        }
        catch (DataAccessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new DataAccessException($"Lỗi đọc file cấu hình '{filePath}': {ex.Message}", ex);
        }
    }

    public string GetDataFolderPath()
    {
        if (Path.IsPathRooted(DataDirectory))
        {
            return DataDirectory;
        }

        return Path.Combine(BaseDirectory, DataDirectory);
    }

    private static AppConfig LoadDefault()
    {
        string[] candidates =
        [
            Path.Combine("Config", "app.properties"),
            Path.Combine("OOP-CK", "Config", "app.properties"),
            Path.Combine(AppContext.BaseDirectory, "Config", "app.properties")
        ];

        foreach (string candidate in candidates)
        {
            if (File.Exists(candidate))
            {
                return LoadFrom(candidate);
            }
        }

        // Fallback mac dinh neu chay trong moi truong test khong co file config
        return new AppConfig();
    }

    private void ApplyValues()
    {
        if (_values.TryGetValue("data.dir", out string? dataDir) && !string.IsNullOrWhiteSpace(dataDir))
        {
            DataDirectory = dataDir;
        }

        StandardBaseFee = GetDouble("fee.standard.base", StandardBaseFee);
        ExpressBaseFee = GetDouble("fee.express.base", ExpressBaseFee);
        SameDayBaseFee = GetDouble("fee.sameday.base", SameDayBaseFee);
        ExtraPerHalfKg = GetDouble("fee.extra.per.half.kg", ExtraPerHalfKg);
        InterProvinceFactor = GetDouble("fee.interprovince.factor", InterProvinceFactor);

        CodRate = GetDouble("cod.rate", CodRate);
        CodMin = GetDouble("cod.min", CodMin);
        InsuranceThreshold = GetDouble("insurance.threshold", InsuranceThreshold);
        InsuranceRate = GetDouble("insurance.rate", InsuranceRate);
        VipDiscount = GetDouble("vip.discount", VipDiscount);

        VatRate = GetDouble("vat.rate", VatRate);
        ReturnFeeRate = GetDouble("return.fee.rate", ReturnFeeRate);
        ShipperCommissionRate = GetDouble("shipper.commission.rate", ShipperCommissionRate);

        ShipperMaxActiveTasks = GetInt("shipper.max.active.tasks", ShipperMaxActiveTasks);
        MotorbikeMaxLoadKg = GetDouble("motorbike.max.load.kg", MotorbikeMaxLoadKg);
        VanMaxLoadKg = GetDouble("van.max.load.kg", VanMaxLoadKg);
        ParcelMaxWeightKg = GetDouble("parcel.max.weight.kg", ParcelMaxWeightKg);
        ParcelBulkyMaxDimensionCm = GetInt("parcel.bulky.max.dimension.cm", ParcelBulkyMaxDimensionCm);
        DeliveryMaxAttempts = GetInt("delivery.max.attempts", DeliveryMaxAttempts);
    }

    private double GetDouble(string key, double fallback)
    {
        if (_values.TryGetValue(key, out string? raw) &&
            double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double val))
        {
            return val;
        }
        return fallback;
    }

    private int GetInt(string key, int fallback)
    {
        if (_values.TryGetValue(key, out string? raw) &&
            int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int val))
        {
            return val;
        }
        return fallback;
    }
}
