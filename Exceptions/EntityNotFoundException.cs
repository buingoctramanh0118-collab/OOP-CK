namespace OOP_CK.Exceptions;

public class EntityNotFoundException : Exception
{
    public EntityNotFoundException(string message) : base(message) { }
    public EntityNotFoundException(string entityName, object id)
        : base($"Không tìm thấy {entityName} với mã '{id}'.") { }
}
