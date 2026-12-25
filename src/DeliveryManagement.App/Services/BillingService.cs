using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Repositories;

namespace DeliveryManagement.App.Services;
public sealed class BillingService
{
    private readonly IPaymentRepository _payments;
    private readonly IInvoiceRepository _invoices;
    private readonly IOrderRepository _orders;
    private readonly FeeService _fees;
    private readonly AppConfig _config;
    private readonly TimeProvider _time;

    public BillingService(IPaymentRepository payments, IInvoiceRepository invoices, IOrderRepository orders,
        FeeService fees, AppConfig config, TimeProvider? time = null)
    {
        _payments = payments;
        _invoices = invoices;
        _orders = orders;
        _fees = fees;
        _config = config;
        _time = time ?? TimeProvider.System;
    }

    private DateTime Now => _time.GetLocalNow().DateTime;

    private Order GetOrder(string orderId) =>
        _orders.GetById(orderId) ?? throw new EntityNotFoundException("đơn hàng", orderId);

    public Payment Pay(string orderId, string? customerId = null)
    {
        var order = GetOwnedOrder(orderId, customerId);
        if (order.PaymentMethod != PaymentMethod.Prepaid)
        {
            throw new BusinessRuleException("Đơn COD không thanh toán trước; tiền sẽ được thu khi giao.");
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            throw new BusinessRuleException("Đơn đã hủy, không thanh toán.");
        }

        if (_payments.GetByOrderId(orderId).Any())
        {
            throw new BusinessRuleException($"Đơn {orderId} đã được thanh toán.");
        }

        var payment = new Payment(_payments.NextId(), orderId, WithVat(order.ShippingFee), PaymentMethod.Prepaid);
        payment.MarkCollected(Now);
        _payments.Save(payment);
        return payment;
    }

    public Payment CollectCod(string orderId)
    {
        var order = GetOrder(orderId);
        if (!order.IsCod)
        {
            throw new BusinessRuleException("Đơn này không phải đơn COD.");
        }

        if (order.Status != OrderStatus.Delivered)
        {
            throw new BusinessRuleException("Chỉ thu COD khi đơn đã giao thành công.");
        }

        var existing = _payments.GetByOrderId(orderId).FirstOrDefault(p => p.Method == PaymentMethod.Cod);
        if (existing is not null)
        {
            return existing;
        }

        var payment = new Payment(_payments.NextId(), orderId, order.CodAmount, PaymentMethod.Cod);
        payment.MarkCollected(Now);
        _payments.Save(payment);
        return payment;
    }

    public Invoice IssueInvoice(string orderId)
    {
        var order = GetOrder(orderId);
        if (order.Status is not (OrderStatus.Delivered or OrderStatus.Returned))
        {
            throw new BusinessRuleException("Chỉ xuất hóa đơn khi đơn đã giao hoặc đã hoàn.");
        }

        var existing = _invoices.GetByOrderId(orderId);
        if (existing is not null)
        {
            return existing;
        }

        var returned = order.Status == OrderStatus.Returned;
        var subtotal = returned ? _fees.ReturnFee(order) : order.ShippingFee;
        var vat = Math.Round(subtotal * _config.VatRate, 0, MidpointRounding.AwayFromZero);
        var invoice = new Invoice(_invoices.NextId(), orderId, subtotal, vat, Now, returned);
        _invoices.Save(invoice);
        return invoice;
    }

    public Invoice ViewInvoice(string orderId, string customerId)
    {
        GetOwnedOrder(orderId, customerId);
        return IssueInvoice(orderId);
    }

    private Order GetOwnedOrder(string orderId, string? customerId)
    {
        var order = GetOrder(orderId);
        if (customerId is not null && order.Sender.Id != customerId)
        {
            throw new EntityNotFoundException("đơn hàng", orderId);
        }

        return order;
    }

    public Payment Settle(string paymentId)
    {
        var payment = _payments.GetById(paymentId) ?? throw new EntityNotFoundException("khoản thanh toán", paymentId);
        payment.MarkSettled(Now);
        _payments.Save(payment);
        return payment;
    }

    public IReadOnlyList<Payment> GetPendingSettlements() =>
        _payments.GetAll().Where(p => p.Status == PaymentStatus.Collected).OrderBy(p => p.CollectedAt).ToList();

    public IReadOnlyList<Payment> GetPayments(string orderId) => _payments.GetByOrderId(orderId);

    private decimal WithVat(decimal fee) => fee + Math.Round(fee * _config.VatRate, 0, MidpointRounding.AwayFromZero);
}
