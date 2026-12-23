using DeliveryManagement.App.Enums;

namespace DeliveryManagement.App.Services;
public sealed record AddressInput(string Street, string Ward, string District, string Province);

public sealed record CreateOrderRequest(
    string CustomerId,
    string ReceiverName,
    string ReceiverPhone,
    AddressInput Pickup,
    AddressInput Delivery,
    decimal WeightKg,
    decimal DeclaredValue,
    ServiceType Service,
    PaymentMethod Method,
    decimal CodAmount);
public sealed record TaskSummary(
    string TaskId,
    string OrderId,
    OrderStatus Status,
    string ReceiverName,
    string ReceiverPhone,
    string DeliveryAddress,
    decimal CodAmount,
    int Attempts);
public sealed record ReportSummary(
    DateTime From,
    DateTime To,
    IReadOnlyDictionary<OrderStatus, int> CountByStatus,
    int TotalOrders,
    decimal TotalFee,
    decimal SuccessRate);
