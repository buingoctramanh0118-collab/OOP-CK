using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Models.Vehicles;
using DeliveryManagement.App.Patterns.Observer;
using DeliveryManagement.App.Repositories;
using DeliveryManagement.App.Repositories.Csv;
using DeliveryManagement.App.Repositories.InMemory;
using DeliveryManagement.App.Services;

namespace DeliveryManagement.Tests;

public sealed class FakeTime : TimeProvider
{
    private DateTimeOffset _now = new(2026, 12, 20, 9, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => _now;
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    public void Advance(TimeSpan t) => _now += t;
    public void Set(DateTime d) => _now = new DateTimeOffset(DateTime.SpecifyKind(d, DateTimeKind.Utc));
}

public sealed class TestApp
{
    public AppConfig Config { get; } = new();
    public FakeTime Time { get; } = new();

    public ICustomerRepository Customers { get; }
    public IOrderRepository Orders { get; }
    public IShipperRepository Shippers { get; }
    public ITaskRepository Tasks { get; }
    public ITrackingRepository Tracking { get; }
    public IPaymentRepository Payments { get; }
    public IInvoiceRepository Invoices { get; }

    public OrderStatusPublisher Publisher { get; }
    public FeeService Fees { get; }
    public OrderService OrderService { get; }
    public TrackingService TrackingService { get; }
    public BillingService Billing { get; }
    public DispatchService Dispatch { get; }
    public ReportService Report { get; }
    public DeliveryService Delivery { get; }

    public static readonly Address HcmAddress = new("12 Lê Lợi", "Bến Nghé", "Quận 1", "Hồ Chí Minh");
    public static readonly Address HaNoiAddress = new("1 Hàng Bài", "Hàng Bài", "Hoàn Kiếm", "Hà Nội");

    public TestApp(string? csvDir = null)
    {
        if (csvDir is null)
        {
            Customers = new InMemoryCustomerRepository();
            Orders = new InMemoryOrderRepository();
            Shippers = new InMemoryShipperRepository();
            Tasks = new InMemoryTaskRepository();
            Tracking = new InMemoryTrackingRepository();
            Payments = new InMemoryPaymentRepository();
            Invoices = new InMemoryInvoiceRepository();
        }
        else
        {
            Customers = new CsvCustomerRepository(Path.Combine(csvDir, "customers.csv"));
            Orders = new CsvOrderRepository(Path.Combine(csvDir, "orders.csv"), Customers);
            Shippers = new CsvShipperRepository(Path.Combine(csvDir, "shippers.csv"));
            Tasks = new CsvTaskRepository(Path.Combine(csvDir, "tasks.csv"));
            Tracking = new CsvTrackingRepository(Path.Combine(csvDir, "tracking.csv"));
            Payments = new CsvPaymentRepository(Path.Combine(csvDir, "payments.csv"));
            Invoices = new CsvInvoiceRepository(Path.Combine(csvDir, "invoices.csv"));
        }

        DataSeeder.SeedIfEmpty(Customers, Shippers, Config);

        Publisher = new OrderStatusPublisher(Time);
        Fees = new FeeService(Config);
        OrderService = new OrderService(Orders, Customers, Fees, Publisher, Config, Time);
        TrackingService = new TrackingService(Tracking, Orders);
        Billing = new BillingService(Payments, Invoices, Orders, Fees, Config, Time);
        Dispatch = new DispatchService(Orders, Shippers, Tasks, Publisher, Time);
        Report = new ReportService(Orders, Tasks, Config);
        Delivery = new DeliveryService(Tasks, Orders, Shippers, Publisher, Report, Config, Time);

        Publisher.Subscribe(new TrackingLogger(Tracking));
        Publisher.Subscribe(new BillingListener(Billing));
        Publisher.Subscribe(new ShipperLoadListener(Tasks, Shippers));
    }

    public static AddressInput HcmInput => new("12 Lê Lợi", "Bến Nghé", "Quận 1", "Hồ Chí Minh");
    public static AddressInput HaNoiInput => new("1 Hàng Bài", "Hàng Bài", "Hoàn Kiếm", "Hà Nội");

    public static CreateOrderRequest Request(string customer = "C001", decimal weight = 3m, decimal declared = 100_000m,
        ServiceType service = ServiceType.Standard, decimal cod = 0m, bool interProvince = false) =>
        new(customer, "Nguyễn Người Nhận", "0987654321", HcmInput, interProvince ? HaNoiInput : HcmInput,
            weight, declared, service, cod > 0 ? PaymentMethod.Cod : PaymentMethod.Prepaid, cod);

    public Order Create(CreateOrderRequest? r = null) => OrderService.CreateOrder(r ?? Request());

    public (Order order, DeliveryTask task) CreateAssigned(CreateOrderRequest? r = null, string shipper = "S002")
    {
        var o = Create(r);
        var t = Dispatch.Assign(o.Id, shipper);
        return (o, t);
    }
    public void GoOut(DeliveryTask t)
    {
        Delivery.PickUp(t.Id);
        Delivery.StartTransit(t.Id);
        Delivery.StartOutForDelivery(t.Id);
    }
}
