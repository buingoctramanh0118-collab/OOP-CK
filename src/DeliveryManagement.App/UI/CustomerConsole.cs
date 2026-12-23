using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Services;

namespace DeliveryManagement.App.UI;
public sealed class CustomerConsole
{
    private readonly OrderService _orders;
    private readonly TrackingService _tracking;
    private readonly BillingService _billing;
    private readonly ConsoleIo _io;

    public CustomerConsole(OrderService orders, TrackingService tracking, BillingService billing, ConsoleIo io)
    {
        _orders = orders;
        _tracking = tracking;
        _billing = billing;
        _io = io;
    }

    public void Run()
    {
        string? customerId = null;
        _io.Try(() => customerId = _orders.GetCustomer(_io.AskText("Nhập mã khách hàng (ví dụ C001)")).Id);
        if (customerId is null)
        {
            return;
        }

        while (true)
        {
            var choice = _io.Menu($"KHÁCH HÀNG {customerId}",
                "Tạo đơn hàng (A1)", "Xem báo giá (A2)", "Hủy đơn (A3)",
                "Theo dõi hành trình (A4)", "Thanh toán trả trước (A5)", "Xem hóa đơn (A5)", "Danh sách đơn của tôi");
            switch (choice)
            {
                case null or 0: return;
                case 1: _io.Try(() => Create(customerId)); break;
                case 2: _io.Try(() => _io.Line("Cước dự kiến: " + Fmt.Money(_orders.Quote(ReadRequest(customerId))))); break;
                case 3: _io.Try(() => Cancel(customerId)); break;
                case 4: _io.Try(() => Track(customerId)); break;
                case 5: _io.Try(() => Pay(customerId)); break;
                case 6: _io.Try(() => ShowInvoice(customerId)); break;
                case 7: _io.Try(() => List(customerId)); break;
                default: _io.Line("Lựa chọn không hợp lệ."); break;
            }
        }
    }

    private void Create(string customerId)
    {
        var order = _orders.CreateOrder(ReadRequest(customerId));
        _io.Line($"Đã tạo đơn {order.Id}. Cước: {Fmt.Money(order.ShippingFee)}. Trạng thái: {Fmt.Status(order.Status)}.");
    }

    private CreateOrderRequest ReadRequest(string customerId)
    {
        var name = _io.Retry(() => { var v = _io.AskText("Tên người nhận"); _orders.ValidateReceiverName(v); return v; });
        var phone = _io.Retry(() =>
        {
            var v = _io.AskText("SĐT người nhận (10 số, bắt đầu bằng 0)");
            _orders.ValidateReceiverPhone(v);
            return v;
        });
        _io.Line("-- Địa chỉ lấy hàng --");
        var pickup = _io.Retry(ReadAddress);
        _io.Line("-- Địa chỉ giao hàng --");
        var delivery = _io.Retry(ReadAddress);
        var weight = _io.Retry(() => { var v = _io.AskDecimal("Cân nặng (kg)"); _orders.ValidateWeight(v); return v; });
        var declared = _io.Retry(() =>
        {
            var v = _io.AskDecimal("Giá trị khai báo (đ)");
            _orders.ValidateDeclaredValue(v);
            return v;
        });
        var service = _io.Retry(() => _io.Menu("Dịch vụ", "Tiêu chuẩn", "Nhanh", "Trong ngày") switch
        {
            1 => ServiceType.Standard,
            2 => ServiceType.Express,
            3 => ServiceType.SameDay,
            _ => throw new ValidationException("Chưa chọn dịch vụ.")
        });
        var cod = _io.Retry(() =>
        {
            var v = _io.AskDecimal("Tiền thu hộ COD (đ, nhập 0 nếu trả trước)");
            _orders.ValidateCod(v);
            return v;
        });
        var method = cod > 0 ? PaymentMethod.Cod : PaymentMethod.Prepaid;
        return new CreateOrderRequest(customerId, name, phone, pickup, delivery, weight, declared, service, method, cod);
    }

    private AddressInput ReadAddress()
    {
        var a = new AddressInput(
            _io.AskText("Số nhà, đường"), _io.AskText("Phường/xã"), _io.AskText("Quận/huyện"), _io.AskText("Tỉnh/thành phố"));
        _orders.ValidateAddress(a);
        return a;
    }

    private void Cancel(string customerId)
    {
        var order = _orders.CancelOrder(_io.AskText("Mã đơn cần hủy"), customerId);
        _io.Line($"Đã hủy đơn {order.Id}.");
    }

    private void Track(string customerId)
    {
        foreach (var e in _tracking.GetTimeline(_io.AskText("Mã đơn"), customerId))
        {
            _io.Line($"{e.At:dd/MM/yyyy HH:mm}  {Fmt.Status(e.Status),-18} {e.Note}");
        }
    }

    private void Pay(string customerId)
    {
        var p = _billing.Pay(_io.AskText("Mã đơn cần thanh toán"), customerId);
        _io.Line($"Đã thanh toán {Fmt.Money(p.Amount)} (mã {p.Id}).");
    }

    private void ShowInvoice(string customerId)
    {
        var i = _billing.ViewInvoice(_io.AskText("Mã đơn"), customerId);
        _io.Line($"Hóa đơn {i.Id}{(i.IsReturnInvoice ? " (phí hoàn hàng)" : "")}: cước {Fmt.Money(i.Subtotal)}, " +
                 $"VAT {Fmt.Money(i.Vat)}, tổng {Fmt.Money(i.Total)}.");
    }

    private void List(string customerId)
    {
        foreach (var o in _orders.GetOrdersOf(customerId))
        {
            _io.Line($"{o.Id}  {Fmt.Status(o.Status),-16} {o.ReceiverName,-20} cước {Fmt.Money(o.ShippingFee)}");
        }
    }
}
