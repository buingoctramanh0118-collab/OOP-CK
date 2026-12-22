namespace DeliveryManagement.App.Infrastructure;

public abstract class AppException : Exception
{
    protected AppException(string message) : base(message) { }
    protected AppException(string message, Exception inner) : base(message, inner) { }
}

public sealed class BusinessRuleException : AppException
{
    public BusinessRuleException(string message) : base(message) { }
}

/// <summary>Dữ liệu đầu vào không hợp lệ (BR1, BR12): SĐT sai, cân nặng ngoài (0, 50], thiếu địa chỉ...</summary>
public sealed class ValidationException : AppException
{
    public ValidationException(string message) : base(message) { }
}

/// <summary>Không tìm thấy thực thể theo mã.</summary>
public sealed class EntityNotFoundException : AppException
{
    public EntityNotFoundException(string entityName, string id)
        : base($"Không tìm thấy {entityName} có mã '{id}'.") { }
}

/// <summary>Lỗi đọc/ghi nơi lưu trữ (ví dụ file CSV hỏng).</summary>
public sealed class DataAccessException : AppException
{
    public DataAccessException(string message) : base(message) { }
    public DataAccessException(string message, Exception inner) : base(message, inner) { }
}
