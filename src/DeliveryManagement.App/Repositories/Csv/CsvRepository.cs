using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Repositories.InMemory;

namespace DeliveryManagement.App.Repositories.Csv;

public abstract class CsvRepository<T> : InMemoryRepository<T> where T : class
{
    private readonly string _path;

    protected CsvRepository(string path) => _path = path;

    protected abstract string[] Header { get; }
    internal abstract string[] ToRow(T entity);
    internal abstract T FromRow(string[] row);

    protected void Load()
    {
        var line = 1;
        foreach (var row in CsvFile.Read(_path))
        {
            line++;
            try
            {
                var e = FromRow(row);
                Items[GetId(e)] = e;
            }
            catch (Exception ex) when (ex is FormatException or IndexOutOfRangeException or ArgumentException or OverflowException or AppException)
            {
                throw new DataAccessException($"File '{_path}' dòng {line} không hợp lệ: {ex.Message}", ex);
            }
        }
    }

    public override void Save(T entity)
    {
        base.Save(entity);
        CsvFile.Write(_path, Header, Items.Values.Select(ToRow));
    }
}
