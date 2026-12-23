using System.Globalization;
using System.Text;
using DeliveryManagement.App.Infrastructure;

namespace DeliveryManagement.App.Repositories.Csv;

internal static class CsvFile
{
    public static string Dec(decimal v) => v.ToString(CultureInfo.InvariantCulture);
    public static decimal ParseDec(string s) => decimal.Parse(s, NumberStyles.Number, CultureInfo.InvariantCulture);
    public static string Dt(DateTime v) => v.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
    public static string Dt(DateTime? v) => v is null ? "" : Dt(v.Value);
    public static DateTime ParseDt(string s) => DateTime.ParseExact(s, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
    public static DateTime? ParseDtOrNull(string s) => string.IsNullOrEmpty(s) ? null : ParseDt(s);
    public static T ParseEnum<T>(string s) where T : struct, Enum => Enum.Parse<T>(s);

    public static string Escape(string field)
    {
        if (field.IndexOfAny(new[] { ',', '"', '\n', '\r' }) < 0)
        {
            return field;
        }

        return "\"" + field.Replace("\"", "\"\"") + "\"";
    }

    public static void Write(string path, string[] header, IEnumerable<string[]> rows)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", header.Select(Escape)));
        foreach (var row in rows)
        {
            sb.AppendLine(string.Join(",", row.Select(Escape)));
        }

        var dir = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        var tmp = path + ".tmp";
        try
        {
            File.WriteAllText(tmp, sb.ToString(), new UTF8Encoding(false));
            File.Move(tmp, path, overwrite: true);
        }
        catch (IOException ex)
        {
            throw new DataAccessException($"Không ghi được file '{path}': {ex.Message}", ex);
        }
    }

    public static List<string[]> Read(string path)
    {
        var rows = new List<string[]>();
        if (!File.Exists(path))
        {
            return rows;
        }

        string text;
        try
        {
            text = File.ReadAllText(path, Encoding.UTF8);
        }
        catch (IOException ex)
        {
            throw new DataAccessException($"Không đọc được file '{path}': {ex.Message}", ex);
        }

        var fields = new List<string>();
        var cur = new StringBuilder();
        var inQuotes = false;
        for (var i = 0; i < text.Length; i++)
        {
            var ch = text[i];
            if (inQuotes)
            {
                if (ch == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"') { cur.Append('"'); i++; }
                    else inQuotes = false;
                }
                else cur.Append(ch);
            }
            else if (ch == '"') inQuotes = true;
            else if (ch == ',') { fields.Add(cur.ToString()); cur.Clear(); }
            else if (ch == '\r') { }
            else if (ch == '\n') { EndRow(); }
            else cur.Append(ch);
        }

        if (cur.Length > 0 || fields.Count > 0)
        {
            EndRow();
        }

        if (rows.Count > 0)
        {
            rows.RemoveAt(0);   // dòng tiêu đề
        }

        return rows;

        void EndRow()
        {
            fields.Add(cur.ToString());
            cur.Clear();
            if (!(fields.Count == 1 && fields[0].Length == 0))
            {
                rows.Add(fields.ToArray());
            }

            fields.Clear();
        }
    }
}
