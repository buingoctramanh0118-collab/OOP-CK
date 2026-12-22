namespace DeliveryManagement.App.Enums;

/// <summary>Loại dịch vụ giao hàng; mỗi loại là một chiến lược tính cước (Strategy).</summary>
public enum ServiceType
{
    Standard = 0,
    Express = 1,
    SameDay = 2
}
