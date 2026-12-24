using System.Text;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Patterns.Observer;
using DeliveryManagement.App.Repositories;
using DeliveryManagement.App.Repositories.Csv;
using DeliveryManagement.App.Repositories.InMemory;
using DeliveryManagement.App.Services;
using DeliveryManagement.App.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var useMemory = args.Contains("--memory");
var config = AppConfig.Load("appsettings.json");

ICustomerRepository customers;
IOrderRepository orders;
IShipperRepository shippers;
ITaskRepository tasks;
ITrackingRepository tracking;
IPaymentRepository payments;
IInvoiceRepository invoices;

if (useMemory)
{
    customers = new InMemoryCustomerRepository();
    orders = new InMemoryOrderRepository();
    shippers = new InMemoryShipperRepository();
    tasks = new InMemoryTaskRepository();
    tracking = new InMemoryTrackingRepository();
    payments = new InMemoryPaymentRepository();
    invoices = new InMemoryInvoiceRepository();
}
else
{
    var dir = config.DataDirectory;
    Directory.CreateDirectory(dir);
    customers = new CsvCustomerRepository(Path.Combine(dir, "customers.csv"));
    orders = new CsvOrderRepository(Path.Combine(dir, "orders.csv"), customers);
    shippers = new CsvShipperRepository(Path.Combine(dir, "shippers.csv"));
    tasks = new CsvTaskRepository(Path.Combine(dir, "tasks.csv"));
    tracking = new CsvTrackingRepository(Path.Combine(dir, "tracking.csv"));
    payments = new CsvPaymentRepository(Path.Combine(dir, "payments.csv"));
    invoices = new CsvInvoiceRepository(Path.Combine(dir, "invoices.csv"));
}

DataSeeder.SeedIfEmpty(customers, shippers, config);

var publisher = new OrderStatusPublisher();
var fees = new FeeService(config);
var orderService = new OrderService(orders, customers, fees, publisher, config);
var trackingService = new TrackingService(tracking, orders);
var billing = new BillingService(payments, invoices, orders, fees, config);
var dispatch = new DispatchService(orders, shippers, tasks, publisher);
var report = new ReportService(orders, tasks, config);
var delivery = new DeliveryService(tasks, orders, shippers, publisher, report, config);

publisher.Subscribe(new TrackingLogger(tracking));                
publisher.Subscribe(new BillingListener(billing));                 
publisher.Subscribe(new ShipperLoadListener(tasks, shippers));     

var io = new ConsoleIo(Console.In, Console.Out);
var customerUi = new CustomerConsole(orderService, trackingService, billing, io);
var dispatcherUi = new DispatcherConsole(dispatch, report, billing, io);
var shipperUi = new ShipperConsole(delivery, io);

io.Line("HỆ THỐNG QUẢN LÝ GIAO HÀNG" + (useMemory ? " (dữ liệu trong bộ nhớ)" : ""));
io.Line("Mã mẫu: khách C001 (thường), C002 (VIP); shipper S001 (xe máy), S002 (xe tải), S003 (đang nghỉ).");

while (true)
{
    var choice = io.Menu("MENU CHÍNH", "Khách hàng", "Điều phối viên", "Shipper");
    switch (choice)
    {
        case null or 0: return;
        case 1: customerUi.Run(); break;
        case 2: dispatcherUi.Run(); break;
        case 3: shipperUi.Run(); break;
        default: io.Line("Lựa chọn không hợp lệ."); break;
    }
}
