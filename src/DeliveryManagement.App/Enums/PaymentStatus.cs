namespace DeliveryManagement.App.Enums;

/// <summary>Vòng đời một khoản tiền: chờ thu, đã thu, đã đối soát.</summary>
public enum PaymentStatus
{
    /// <summary>Chờ thu.</summary>
    Pending = 0,

    /// <summary>Đã thu (DA_THU).</summary>
    Collected = 1,

    /// <summary>Đã đối soát (DA_DOI_SOAT).</summary>
    Settled = 2
}
