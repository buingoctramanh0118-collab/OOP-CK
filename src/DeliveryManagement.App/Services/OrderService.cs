using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Repositories;

namespace DeliveryManagement.App.Services;

/// <summary>A1 Tạo đơn, A3 Hủy đơn (và báo giá cho A2). Không in ra màn hình: trả kết quả hoặc ném ngoại lệ.</summary>
public sealed class OrderService
{
    private readonly IOrderRepository _orders;
    private readonly ICustomerRepository _customers;
    private readonly FeeService _fees;
    private readonly OrderStatusPublisher _publisher;
    private readonly AppConfig _config;
    private readonly TimeProvider _time;

    public OrderService(IOrderRepository orders, ICustomerRepository customers, FeeService fees,
        OrderStatusPublisher publisher, AppConfig config, TimeProvider? time = null)
    {
        _orders = orders;
        _customers = customers;
        _fees = fees;
        _publisher = publisher;
        _config = config;
        _time = time ?? TimeProvider.System;
    }

    /// <summary>"Đăng nhập" của khách: tìm khách theo mã.</summary>
    public Customer GetCustomer(string customerId) =>
        _customers.GetById(customerId) ?? throw new EntityNotFoundException("khách hàng", customerId);

    public Order GetOrder(string orderId) =>
        _orders.GetById(orderId) ?? throw new EntityNotFoundException("đơn hàng", orderId);

    public IReadOnlyList<Order> GetOrdersOf(string customerId) =>
        _orders.GetAll().Where(o => o.Sender.Id == customerId).OrderBy(o => o.CreatedAt).ToList();

    // ---- Kiểm tra từng ô khi nhập (để Boundary hỏi lại đúng ô sai; quy tắc vẫn nằm ở Service/Entity) ----
    public void ValidateReceiverName(string name) => Validator.ValidateRequired(name, "Tên người nhận");

    public void ValidateReceiverPhone(string phone) => Validator.ValidatePhone(phone, "SĐT người nhận");   // BR12

    public void ValidateAddress(AddressInput a) => _ = new Address(a.Street, a.Ward, a.District, a.Province);   // BR12

    /// <summary>BR1: cân nặng trong (0, MaxParcelKg].</summary>
    public void ValidateWeight(decimal weightKg) => _ = new Parcel(weightKg, 0, _config.MaxParcelKg);

    public void ValidateDeclaredValue(decimal declaredValue) => _ = new Parcel(1, declaredValue, _config.MaxParcelKg);

    public void ValidateCod(decimal cod)
    {
        if (cod < 0)
        {
            throw new ValidationException("Tiền thu hộ (COD) không được âm.");
        }
    }

    /// <summary>A2: báo giá, không lưu gì.</summary>
    public decimal Quote(CreateOrderRequest request)
    {
        var order = Build(request, "(báo giá)");
        return _fees.CalculateFee(order);
    }

    /// <summary>A1: kiểm tra dữ liệu, tính cước, lưu đơn CREATED, phát sự kiện Created.</summary>
    public Order CreateOrder(CreateOrderRequest request)
    {
        var order = Build(request, _orders.NextId());
        order.SetShippingFee(_fees.CalculateFee(order));
        _orders.Save(order);
        _publisher.Publish(order, null, "Đơn hàng được tạo");
        return order;
    }

    /// <summary>A3: hủy đơn. Quyền hủy do trạng thái quyết định (BR5); khách chỉ hủy được đơn của mình.</summary>
    public Order CancelOrder(string orderId, string? customerId = null)
    {
        var order = GetOrder(orderId);
        if (customerId is not null && order.Sender.Id != customerId)
        {
            // Đơn của người khác: báo "không tìm thấy" để không lộ việc mã đơn đó có tồn tại.
            throw new EntityNotFoundException("đơn hàng", orderId);
        }

        var from = order.Status;
        order.Cancel();
        _orders.Save(order);
        _publisher.Publish(order, from, "Khách hủy đơn");
        return order;
    }

    private Order Build(CreateOrderRequest r, string orderId)
    {
        var customer = GetCustomer(r.CustomerId);
        var pickup = new Address(r.Pickup.Street, r.Pickup.Ward, r.Pickup.District, r.Pickup.Province);
        var delivery = new Address(r.Delivery.Street, r.Delivery.Ward, r.Delivery.District, r.Delivery.Province);
        var parcel = new Parcel(r.WeightKg, r.DeclaredValue, _config.MaxParcelKg);                 // BR1
        return new Order(orderId, customer, r.ReceiverName, r.ReceiverPhone, pickup, delivery, parcel,   // BR12
            r.Service, r.Method, r.CodAmount, _time.GetLocalNow().DateTime);
    }
}
