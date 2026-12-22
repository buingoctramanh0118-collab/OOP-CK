namespace DeliveryManagement.App.Infrastructure;

/// <summary>Sinh mã dạng "ORD0001": tiền tố + số thứ tự lớn nhất đang có + 1.</summary>
public static class IdGenerator
{
    public static string Next(string prefix, IEnumerable<string> existingIds, int width = 4)
    {
        var max = 0;
        foreach (var id in existingIds)
        {
            if (id.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                && int.TryParse(id.AsSpan(prefix.Length), out var n) && n > max)
            {
                max = n;
            }
        }

        return prefix + (max + 1).ToString().PadLeft(width, '0');
    }
}
