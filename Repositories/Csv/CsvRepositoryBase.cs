using System.Globalization;
using System.Text;
using OOP_CK.Exceptions;
using OOP_CK.Repositories.InMemory;

namespace OOP_CK.Repositories.Csv;

public abstract class CsvRepositoryBase<T, TId> : InMemoryRepository<T, TId>
    where T : class
    where TId : notnull
{
    private readonly string _filePath;
    private readonly string _header;

    protected CsvRepositoryBase(string filePath, string header, Func<T, TId> idSelector)
        : base(idSelector)
    {
        _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        _header = header ?? throw new ArgumentNullException(nameof(header));
    }

    protected void LoadFromFile()
    {
        Store.Clear();
        if (!File.Exists(_filePath))
        {
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(_filePath, Encoding.UTF8);
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] cols = ParseCsvLine(line);
                T entity = ParseRow(cols, i + 1);
                base.Save(entity);
            }
        }
        catch (DataAccessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new DataAccessException($"Lỗi đọc file CSV '{_filePath}': {ex.Message}", ex);
        }
    }

    public override void Save(T entity)
    {
        base.Save(entity);
        PersistToFile();
    }

    public override void Delete(TId id)
    {
        base.Delete(id);
        PersistToFile();
    }

    protected void PersistToFile()
    {
        try
        {
            string? dir = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var lines = new List<string>(Store.Count + 1) { _header };
            foreach (T item in Store.Values)
            {
                string[] cols = FormatRow(item);
                lines.Add(string.Join(",", cols.Select(EscapeCsvField)));
            }

            File.WriteAllLines(_filePath, lines, new UTF8Encoding(false));
        }
        catch (Exception ex) when (ex is not DataAccessException)
        {
            throw new DataAccessException($"Lỗi ghi file CSV '{_filePath}': {ex.Message}", ex);
        }
    }

    protected abstract T ParseRow(string[] cols, int lineNumber);
    protected abstract string[] FormatRow(T entity);

    protected static DateTime ParseDateTime(string raw, int lineNumber, string fieldName)
    {
        if (!DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime dt) &&
            !DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
        {
            throw new DataAccessException($"Dòng {lineNumber}: giá trị ngày '{fieldName}' không hợp lệ ('{raw}').");
        }
        return dt;
    }

    protected static double ParseDouble(string raw, int lineNumber, string fieldName)
    {
        if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double val))
        {
            throw new DataAccessException($"Dòng {lineNumber}: giá trị số thực '{fieldName}' không hợp lệ ('{raw}').");
        }
        return val;
    }

    protected static int ParseInt(string raw, int lineNumber, string fieldName)
    {
        if (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int val))
        {
            throw new DataAccessException($"Dòng {lineNumber}: giá trị số nguyên '{fieldName}' không hợp lệ ('{raw}').");
        }
        return val;
    }

    protected static TEnum ParseEnum<TEnum>(string raw, int lineNumber, string fieldName) where TEnum : struct, Enum
    {
        if (!Enum.TryParse<TEnum>(raw, ignoreCase: true, out TEnum value))
        {
            throw new DataAccessException($"Dòng {lineNumber}: giá trị enum '{fieldName}' không hợp lệ ('{raw}').");
        }
        return value;
    }

    private static string EscapeCsvField(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }

    private static string[] ParseCsvLine(string line)
    {
        var result = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    current.Append(c);
                }
            }
            else
            {
                if (c == '"')
                {
                    inQuotes = true;
                }
                else if (c == ',')
                {
                    result.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }
        }

        result.Add(current.ToString());
        return result.ToArray();
    }
}
