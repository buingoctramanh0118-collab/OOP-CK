using System.Globalization;
using OOP_CK.Enums;
using OOP_CK.Exceptions;
using OOP_CK.Models;
using OOP_CK.Models.Vehicles;

namespace OOP_CK.Repositories.Csv;

public class CsvShipperRepository : CsvRepositoryBase<Shipper, string>, IShipperRepository
{
    private const string Header = "ShipperId,FullName,Phone,Email,HireDate,Active,VehicleType,Plate,MaxLoadKg,Status,CurrentLoadKg,ActiveTasks";

    public CsvShipperRepository(string dataDir)
        : base(Path.Combine(dataDir, "shippers.csv"), Header, s => s.Id)
    {
        LoadFromFile();
    }

    public IReadOnlyList<Shipper> FindByStatus(ShipperStatus status)
        => Store.Values.Where(s => s.Status == status).ToList().AsReadOnly();

    protected override Shipper ParseRow(string[] cols, int lineNumber)
    {
        if (cols.Length < 12)
        {
            throw new DataAccessException($"Dòng {lineNumber} trong shippers.csv thiếu cột.");
        }

        DateTime hireDate = ParseDateTime(cols[4], lineNumber, "HireDate");
        bool active = bool.Parse(cols[5]);
        string vehicleType = cols[6].Trim().ToUpperInvariant();
        string plate = cols[7];
        double maxLoadKg = ParseDouble(cols[8], lineNumber, "MaxLoadKg");

        Vehicle vehicle = vehicleType switch
        {
            "VAN" => new Van(plate, maxLoadKg),
            "MOTORBIKE" => new Motorbike(plate, maxLoadKg),
            _ => throw new DataAccessException($"Dòng {lineNumber}: loại xe không hợp lệ '{cols[6]}'.")
        };

        var status = ParseEnum<ShipperStatus>(cols[9], lineNumber, "Status");
        double currentLoadKg = ParseDouble(cols[10], lineNumber, "CurrentLoadKg");
        int activeTasks = ParseInt(cols[11], lineNumber, "ActiveTasks");

        return new Shipper(cols[0], cols[1], cols[2], cols[3], hireDate, vehicle, status, currentLoadKg, activeTasks, active);
    }

    protected override string[] FormatRow(Shipper entity)
    {
        string vehicleType = entity.Vehicle is Van ? "VAN" : "MOTORBIKE";
        return
        [
            entity.Id,
            entity.FullName,
            entity.Phone,
            entity.Email,
            entity.HireDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            entity.Active.ToString(CultureInfo.InvariantCulture),
            vehicleType,
            entity.Vehicle.Plate,
            entity.Vehicle.MaxLoadKg.ToString(CultureInfo.InvariantCulture),
            entity.Status.ToString(),
            entity.CurrentLoadKg.ToString(CultureInfo.InvariantCulture),
            entity.ActiveTasks.ToString(CultureInfo.InvariantCulture)
        ];
    }
}
