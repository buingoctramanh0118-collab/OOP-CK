using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Repositories;

namespace DeliveryManagement.App.Services;

public sealed class ReportService
{
    private readonly IOrderRepository _orders;
    private readonly ITaskRepository _tasks;
    private readonly AppConfig _config;

    public ReportService(IOrderRepository orders, ITaskRepository tasks, AppConfig config)
    {
        _orders = orders;
        _tasks = tasks;
        _config = config;
    }

    public decimal Commission(Order order)
    {
        if (order.Status != OrderStatus.Delivered)
        {
            throw new BusinessRuleException("Chỉ đơn giao thành công mới có hoa hồng.");
        }

        return Math.Round(order.ShippingFee * _config.CommissionRate, 0, MidpointRounding.AwayFromZero);
    }

    public decimal ShipperIncome(string shipperId, DateTime from, DateTime to)
    {
        CheckRange(from, to);
        return _tasks.GetAll()
            .Where(t => t.ShipperId == shipperId && t.ClosedAt is not null && InRange(t.ClosedAt.Value, from, to))
            .Sum(t => t.Commission);
    }

    public decimal SuccessRate(DateTime from, DateTime to)
    {
        CheckRange(from, to);
        var orders = InRangeOrders(from, to);
        var delivered = orders.Count(o => o.Status == OrderStatus.Delivered);
        var returned = orders.Count(o => o.Status == OrderStatus.Returned);
        return delivered + returned == 0 ? 0m : (decimal)delivered / (delivered + returned);
    }

    public ReportSummary Summary(DateTime from, DateTime to)
    {
        CheckRange(from, to);
        var orders = InRangeOrders(from, to);
        var counts = Enum.GetValues<OrderStatus>().ToDictionary(s => s, s => orders.Count(o => o.Status == s));
        var totalFee = orders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.ShippingFee);
        return new ReportSummary(from, to, counts, orders.Count, totalFee, SuccessRate(from, to));
    }

    private List<Order> InRangeOrders(DateTime from, DateTime to) =>
        _orders.GetAll().Where(o => InRange(o.CreatedAt, from, to)).ToList();

    private static bool InRange(DateTime d, DateTime from, DateTime to) => d.Date >= from.Date && d.Date <= to.Date;

    private static void CheckRange(DateTime from, DateTime to)
    {
        if (from.Date > to.Date)
        {
            throw new ValidationException("Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.");
        }
    }
}
