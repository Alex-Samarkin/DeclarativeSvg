using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using DeclarativeSvg.Core.Layout;
using DeclarativeSvg.Core.Styling;

namespace DeclarativeSvg.Core.Parsing;

public sealed class PropertyBag
{
    private readonly Dictionary<string, string> _values = new(StringComparer.OrdinalIgnoreCase);

    public bool Has(string key) => _values.ContainsKey(key);

    public string? GetString(string key, string? defaultValue = null)
        => _values.TryGetValue(key, out var val) ? val : defaultValue;

    public double GetDouble(string key, double defaultValue = 0)
        => _values.TryGetValue(key, out var val) && double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out double d)
            ? d
            : defaultValue;

    public double? GetNullableDouble(string key)
        => _values.TryGetValue(key, out var val) && double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out double d)
            ? d
            : null;

    public int GetInt(string key, int defaultValue = 0)
        => _values.TryGetValue(key, out var val) && int.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out int i)
            ? i
            : defaultValue;

    public int? GetNullableInt(string key)
        => _values.TryGetValue(key, out var val) && int.TryParse(val, NumberStyles.Integer, CultureInfo.InvariantCulture, out int i)
            ? i
            : null;

    public bool GetBool(string key, bool defaultValue = false)
    {
        if (!_values.TryGetValue(key, out var val)) return defaultValue;
        return val.Equals("true", StringComparison.OrdinalIgnoreCase) || val == "1";
    }

    public LayoutSize GetLayoutSize(string key, LayoutSize defaultValue)
        => _values.TryGetValue(key, out var val) ? LayoutSize.Parse(val) : defaultValue;

    public List<LayoutSize> GetLayoutSizeList(string key)
    {
        if (!_values.TryGetValue(key, out var val) || string.IsNullOrWhiteSpace(val))
            return [];

        return SplitTopLevel(val, ',')
            .Select(s => LayoutSize.Parse(s.Trim().Trim('"', '\'')))
            .ToList();
    }

    public Thickness GetThickness(string key, Thickness defaultValue)
    {
        if (!_values.TryGetValue(key, out var val) || string.IsNullOrWhiteSpace(val))
            return defaultValue;

        string clean = val.Trim().Trim('(', ')');
        var parts = clean.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(p => double.TryParse(p, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) ? d : 0.0)
            .ToArray();

        return parts.Length switch
        {
            1 => new Thickness(parts[0]),
            2 => new Thickness(parts[0], parts[1]),
            4 => new Thickness(parts[0], parts[1], parts[2], parts[3]),
            _ => defaultValue
        };
    }

    public TEnum GetEnum<TEnum>(string key, TEnum defaultValue) where TEnum : struct, Enum
    {
        if (_values.TryGetValue(key, out var val) && Enum.TryParse<TEnum>(val, ignoreCase: true, out var parsed))
            return parsed;
        return defaultValue;
    }

    public VectorEffect? GetVectorEffect()
    {
        if (GetBool("shadow"))
        {
            string color = GetString("shadowColor", "#000000")!;
            double spread = GetDouble("shadowSpread", 100);
            double offsetY = GetDouble("shadowOffsetY", 45);
            return VectorEffect.CreateShadow(color: color, offsetY: offsetY, spread: spread);
        }

        if (GetBool("glow"))
        {
            string color = GetString("glowColor", GetString("accent", "Primary2")!)!;
            double spread = GetDouble("glowSpread", 120);
            return VectorEffect.CreateGlow(color: color, spread: spread);
        }

        return null;
    }

    public static PropertyBag Parse(string? rawArgs)
    {
        var bag = new PropertyBag();
        if (string.IsNullOrWhiteSpace(rawArgs)) return bag;

        foreach (var pair in SplitTopLevel(rawArgs, ','))
        {
            int eqIdx = FindTopLevelChar(pair, '=');
            if (eqIdx <= 0) continue;

            string key = pair[..eqIdx].Trim();
            string val = pair[(eqIdx + 1)..].Trim();

            if (val.Length >= 2 && ((val.StartsWith('"') && val.EndsWith('"')) || (val.StartsWith('\'') && val.EndsWith('\''))))
            {
                val = val[1..^1];
            }

            bag._values[key] = val;
        }

        return bag;
    }

    private static List<string> SplitTopLevel(string input, char separator)
    {
        var result = new List<string>();
        var current = new StringBuilder();
        int parenDepth = 0;
        bool inQuotes = false;
        char quoteChar = '\0';

        foreach (char ch in input)
        {
            if (inQuotes)
            {
                if (ch == quoteChar) inQuotes = false;
                current.Append(ch);
                continue;
            }

            if (ch is '"' or '\'')
            {
                inQuotes = true;
                quoteChar = ch;
                current.Append(ch);
            }
            else if (ch == '(')
            {
                parenDepth++;
                current.Append(ch);
            }
            else if (ch == ')')
            {
                parenDepth = Math.Max(0, parenDepth - 1);
                current.Append(ch);
            }
            else if (ch == separator && parenDepth == 0)
            {
                result.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(ch);
            }
        }

        if (current.Length > 0) result.Add(current.ToString());
        return result;
    }

    private static int FindTopLevelChar(string input, char target)
    {
        int parenDepth = 0;
        bool inQuotes = false;
        char quoteChar = '\0';

        for (int i = 0; i < input.Length; i++)
        {
            char ch = input[i];
            if (inQuotes)
            {
                if (ch == quoteChar) inQuotes = false;
                continue;
            }

            if (ch is '"' or '\'') { inQuotes = true; quoteChar = ch; }
            else if (ch == '(') parenDepth++;
            else if (ch == ')') parenDepth = Math.Max(0, parenDepth - 1);
            else if (ch == target && parenDepth == 0) return i;
        }

        return -1;
    }
}
