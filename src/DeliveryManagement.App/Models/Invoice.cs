namespace DeliveryManagement.App.Models;
public sealed class Invoice
{
    public string Id { get; }
    public string OrderId { get; }
    public decimal Subtotal { get; }
    public decimal Vat { get; }
    public decimal Total { get; }
    public DateTime IssuedAt { get; }
    public bool IsReturnInvoice { get; }

    public Invoice(string id, string orderId, decimal subtotal, decimal vat, DateTime issuedAt, bool isReturnInvoice)
    {
        Id = id;
        OrderId = orderId;
        Subtotal = subtotal;
        Vat = vat;
        Total = subtotal + vat;
        IssuedAt = issuedAt;
        IsReturnInvoice = isReturnInvoice;
    }
}
