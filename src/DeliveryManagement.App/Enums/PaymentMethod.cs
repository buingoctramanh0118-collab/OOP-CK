namespace DeliveryManagement.App.Enums;

/// <summary>Phương thức thanh toán cước.</summary>
public enum PaymentMethod
{
    /// <summary>Trả trước.</summary>
    Prepaid = 0,

    /// <summary>Thu hộ tiền (COD): shipper thu của người nhận rồi đối soát trả người gửi.</summary>
    Cod = 1
}
