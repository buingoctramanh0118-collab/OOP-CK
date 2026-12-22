namespace DeliveryManagement.App.Enums;

/// <summary>Lý do giao thất bại. <see cref="None"/> nghĩa là chưa nêu lý do (không hợp lệ khi báo thất bại).</summary>
public enum FailureReason
{
    None = 0,
    CustomerAbsent = 1,
    WrongAddress = 2,
    CustomerRefused = 3,
    PhoneUnreachable = 4,
    Other = 5
}
