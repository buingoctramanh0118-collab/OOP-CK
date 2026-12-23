using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Models.Vehicles;
using static DeliveryManagement.App.Repositories.Csv.CsvFile;

namespace DeliveryManagement.App.Repositories.Csv;

public sealed class CsvCustomerRepository : CsvRepository<Customer>, ICustomerRepository
{
    public CsvCustomerRepository(string path) : base(path) => Load();

    protected override string GetId(Customer e) => e.Id;
    protected override string IdPrefix => "C";
    protected override string[] Header => new[] { "Id", "Name", "Phone", "Email", "Tier", "Street", "Ward", "District", "Province" };

    internal override string[] ToRow(Customer c) => new[]
    {
        c.Id, c.Name, c.Phone, c.Email, c.Tier.ToString(),
        c.Address.Street, c.Address.Ward, c.Address.District, c.Address.Province
    };

    internal override Customer FromRow(string[] r) =>
        new(r[0], r[1], r[2], r[3], ParseEnum<CustomerTier>(r[4]), new Address(r[5], r[6], r[7], r[8]));
}

public sealed class CsvShipperRepository : CsvRepository<Shipper>, IShipperRepository
{
    public CsvShipperRepository(string path) : base(path) => Load();

    protected override string GetId(Shipper e) => e.Id;
    protected override string IdPrefix => "S";
    protected override string[] Header => new[]
    {
        "Id", "Name", "Phone", "Email", "HireDate", "Status", "VehicleType", "Plate", "MaxLoadKg",
        "MaxActiveOrders", "ActiveCount", "CurrentLoadKg"
    };

    internal override string[] ToRow(Shipper s) => new[]
    {
        s.Id, s.Name, s.Phone, s.Email, Dt(s.HireDate), s.Status.ToString(), s.Vehicle.TypeName, s.Vehicle.Plate,
        Dec(s.Vehicle.MaxLoadKg), s.MaxActiveOrders.ToString(), s.ActiveCount.ToString(), Dec(s.CurrentLoadKg)
    };

    internal override Shipper FromRow(string[] r)
    {
        var maxKg = ParseDec(r[8]);
        Vehicle vehicle = r[6] switch
        {
            "Motorbike" => new Motorbike(r[7], maxKg),
            "Van" => new Van(r[7], maxKg),
            _ => throw new FormatException($"Loại xe không biết: {r[6]}")
        };
        return Shipper.Restore(r[0], r[1], r[2], r[3], ParseDt(r[4]), vehicle, ParseEnum<ShipperStatus>(r[5]),
            int.Parse(r[9]), int.Parse(r[10]), ParseDec(r[11]));
    }
}

public sealed class CsvOrderRepository : CsvRepository<Order>, IOrderRepository
{
    private readonly ICustomerRepository _customers;

    public CsvOrderRepository(string path, ICustomerRepository customers) : base(path)
    {
        _customers = customers;
        Load();
    }

    protected override string GetId(Order e) => e.Id;
    protected override string IdPrefix => "ORD";
    protected override string[] Header => new[]
    {
        "Id", "CustomerId", "ReceiverName", "ReceiverPhone",
        "PickStreet", "PickWard", "PickDistrict", "PickProvince",
        "DelStreet", "DelWard", "DelDistrict", "DelProvince",
        "WeightKg", "DeclaredValue", "ServiceType", "PaymentMethod", "CodAmount", "ShippingFee", "Status", "CreatedAt"
    };

    internal override string[] ToRow(Order o) => new[]
    {
        o.Id, o.Sender.Id, o.ReceiverName, o.ReceiverPhone,
        o.PickupAddress.Street, o.PickupAddress.Ward, o.PickupAddress.District, o.PickupAddress.Province,
        o.DeliveryAddress.Street, o.DeliveryAddress.Ward, o.DeliveryAddress.District, o.DeliveryAddress.Province,
        Dec(o.Parcel.WeightKg), Dec(o.Parcel.DeclaredValue), o.ServiceType.ToString(), o.PaymentMethod.ToString(),
        Dec(o.CodAmount), Dec(o.ShippingFee), o.Status.ToString(), Dt(o.CreatedAt)
    };

    internal override Order FromRow(string[] r)
    {
        var sender = _customers.GetById(r[1]) ?? throw new FormatException($"Không có khách hàng {r[1]}");
        var parcel = new Parcel(ParseDec(r[12]), ParseDec(r[13]), decimal.MaxValue);
        return Order.Restore(r[0], sender, r[2], r[3],
            new Address(r[4], r[5], r[6], r[7]), new Address(r[8], r[9], r[10], r[11]), parcel,
            ParseEnum<ServiceType>(r[14]), ParseEnum<PaymentMethod>(r[15]), ParseDec(r[16]), ParseDec(r[17]),
            ParseEnum<OrderStatus>(r[18]), ParseDt(r[19]));
    }
}

public sealed class CsvTaskRepository : CsvRepository<DeliveryTask>, ITaskRepository
{
    public CsvTaskRepository(string path) : base(path) => Load();

    protected override string GetId(DeliveryTask e) => e.Id;
    protected override string IdPrefix => "TSK";
    protected override string[] Header => new[] { "Id", "OrderId", "ShipperId", "AssignedAt", "ClosedAt", "Commission", "Attempts" };

    internal override string[] ToRow(DeliveryTask t) => new[]
    {
        t.Id, t.OrderId, t.ShipperId, Dt(t.AssignedAt), Dt(t.ClosedAt), Dec(t.Commission),
        string.Join(";", t.Attempts.Select(a => $"{a.AttemptNo}|{(a.Success ? 1 : 0)}|{a.Reason}|{Dt(a.At)}"))
    };

    internal override DeliveryTask FromRow(string[] r)
    {
        var attempts = r[6].Length == 0
            ? new List<DeliveryAttempt>()
            : r[6].Split(';').Select(x =>
            {
                var p = x.Split('|');
                return new DeliveryAttempt(int.Parse(p[0]), p[1] == "1", ParseEnum<FailureReason>(p[2]), ParseDt(p[3]));
            }).ToList();
        return DeliveryTask.Restore(r[0], r[1], r[2], ParseDt(r[3]), ParseDtOrNull(r[4]), ParseDec(r[5]), attempts);
    }
}

public sealed class CsvTrackingRepository : CsvRepository<TrackingEvent>, ITrackingRepository
{
    public CsvTrackingRepository(string path) : base(path) => Load();

    protected override string GetId(TrackingEvent e) => e.Id;
    protected override string IdPrefix => "TRK";
    protected override string[] Header => new[] { "Id", "OrderId", "Status", "At", "Note" };

    internal override string[] ToRow(TrackingEvent t) => new[] { t.Id, t.OrderId, t.Status.ToString(), Dt(t.At), t.Note };

    internal override TrackingEvent FromRow(string[] r) =>
        new(r[0], r[1], ParseEnum<OrderStatus>(r[2]), ParseDt(r[3]), r[4]);
}

public sealed class CsvPaymentRepository : CsvRepository<Payment>, IPaymentRepository
{
    public CsvPaymentRepository(string path) : base(path) => Load();

    protected override string GetId(Payment e) => e.Id;
    protected override string IdPrefix => "PAY";
    protected override string[] Header => new[] { "Id", "OrderId", "Amount", "Method", "Status", "CollectedAt", "SettledAt" };

    internal override string[] ToRow(Payment p) => new[]
    {
        p.Id, p.OrderId, Dec(p.Amount), p.Method.ToString(), p.Status.ToString(), Dt(p.CollectedAt), Dt(p.SettledAt)
    };

    internal override Payment FromRow(string[] r) =>
        Payment.Restore(r[0], r[1], ParseDec(r[2]), ParseEnum<PaymentMethod>(r[3]), ParseEnum<PaymentStatus>(r[4]),
            ParseDtOrNull(r[5]), ParseDtOrNull(r[6]));
}

public sealed class CsvInvoiceRepository : CsvRepository<Invoice>, IInvoiceRepository
{
    public CsvInvoiceRepository(string path) : base(path) => Load();

    protected override string GetId(Invoice e) => e.Id;
    protected override string IdPrefix => "INV";
    protected override string[] Header => new[] { "Id", "OrderId", "Subtotal", "Vat", "IssuedAt", "IsReturnInvoice" };

    internal override string[] ToRow(Invoice i) => new[]
    {
        i.Id, i.OrderId, Dec(i.Subtotal), Dec(i.Vat), Dt(i.IssuedAt), i.IsReturnInvoice ? "1" : "0"
    };

    internal override Invoice FromRow(string[] r) =>
        new(r[0], r[1], ParseDec(r[2]), ParseDec(r[3]), ParseDt(r[4]), r[5] == "1");
}
