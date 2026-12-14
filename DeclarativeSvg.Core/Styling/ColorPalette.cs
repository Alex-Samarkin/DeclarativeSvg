using System;
using System.Collections.Generic;

namespace DeclarativeSvg.Core.Styling;

public enum OpacityLevel
{
    Level1 = 1, // 8%  (едва заметный тон)
    Level2 = 2, // 15% (мягкая подложка)
    Level3 = 3, // 30% (легкое выделение)
    Level4 = 4, // 50% (полупрозрачный)
    Level5 = 5, // 75% (плотный полупрозрачный)
    Level6 = 6  // 90% (почти сплошной)
}

public sealed class ColorPalette
{
    private readonly Dictionary<string, string> _tokens = new(StringComparer.OrdinalIgnoreCase);

    // Таблица 6 уровней прозрачности (индексы 1..6)
    private static readonly double[] AlphaLevels =
    [
        1.00, // 0: полная непрозрачность
        0.08, // 1: Level1 (8%)
        0.15, // 2: Level2 (15%)
        0.30, // 3: Level3 (30%)
        0.50, // 4: Level4 (50%)
        0.75, // 5: Level5 (75%)
        0.90  // 6: Level6 (90%)
    ];

    // Базовые семантические поверхности и текст
    public string CanvasBackground { get => Get("CanvasBackground"); set => Set("CanvasBackground", value); }
    public string Surface { get => Get("Surface"); set => Set("Surface", value); }
    public string SurfaceAlt { get => Get("SurfaceAlt"); set => Set("SurfaceAlt", value); }
    public string Border { get => Get("Border"); set => Set("Border", value); }
    public string TextPrimary { get => Get("TextPrimary"); set => Set("TextPrimary", value); }
    public string TextSecondary { get => Get("TextSecondary"); set => Set("TextSecondary", value); }

    // Основные цвета (Primary 1-4)
    public string Primary1 { get => Get("Primary1"); set => Set("Primary1", value); }
    public string Primary2 { get => Get("Primary2"); set => Set("Primary2", value); }
    public string Primary3 { get => Get("Primary3"); set => Set("Primary3", value); }
    public string Primary4 { get => Get("Primary4"); set => Set("Primary4", value); }

    // Дополнительные цвета (Secondary 1-4)
    public string Secondary1 { get => Get("Secondary1"); set => Set("Secondary1", value); }
    public string Secondary2 { get => Get("Secondary2"); set => Set("Secondary2", value); }
    public string Secondary3 { get => Get("Secondary3"); set => Set("Secondary3", value); }
    public string Secondary4 { get => Get("Secondary4"); set => Set("Secondary4", value); }

    // Акцентные цвета (Accent 1-4)
    public string Accent1 { get => Get("Accent1"); set => Set("Accent1", value); }
    public string Accent2 { get => Get("Accent2"); set => Set("Accent2", value); }
    public string Accent3 { get => Get("Accent3"); set => Set("Accent3", value); }
    public string Accent4 { get => Get("Accent4"); set => Set("Accent4", value); }

    public ColorPalette()
    {
        CanvasBackground = "#F8F9FA";
        Surface = "#FFFFFF";
        SurfaceAlt = "#F1F3F5";
        Border = "#DEE2E6";
        TextPrimary = "#212529";
        TextSecondary = "#495057";

        Primary1 = "#1E40AF";
        Primary2 = "#2563EB";
        Primary3 = "#60A5FA";
        Primary4 = "#DBEAFE";

        Secondary1 = "#334155";
        Secondary2 = "#64748B";
        Secondary3 = "#CBD5E1";
        Secondary4 = "#F1F5F9";

        Accent1 = "#0D9488";
        Accent2 = "#D97706";
        Accent3 = "#DC2626";
        Accent4 = "#7C3AED";
    }

    public void Set(string tokenName, string hexColor) => _tokens[tokenName] = hexColor;

    public string Get(string tokenName) => _tokens.TryGetValue(tokenName, out var color) ? color : "#000000";

    // Поддерживает синтаксис "Primary1" или "Primary1/2" (уровни 1..6), а также "#RRGGBB/3"
    public string Resolve(string colorOrToken)
    {
        if (string.IsNullOrWhiteSpace(colorOrToken)) return "none";

        string basePart = colorOrToken.Trim();
        int opacityLevel = 0;

        int slashIndex = basePart.IndexOf('/');
        if (slashIndex > 0)
        {
            string levelPart = basePart[(slashIndex + 1)..];
            basePart = basePart[..slashIndex].Trim();

            if (int.TryParse(levelPart, out int parsedLevel) && parsedLevel is >= 1 and <= 6)
            {
                opacityLevel = parsedLevel;
            }
        }

        string resolvedHex = ResolveBaseColor(basePart);
        return opacityLevel > 0 ? ApplyAlpha(resolvedHex, opacityLevel) : resolvedHex;
    }

    // Перегрузка для удобного вызова из C# кода с перечислением OpacityLevel
    public string Resolve(string colorOrToken, OpacityLevel level)
    {
        string resolvedHex = ResolveBaseColor(colorOrToken.Trim());
        return ApplyAlpha(resolvedHex, (int)level);
    }

    private string ResolveBaseColor(string token)
    {
        if (token.StartsWith('#') || token.Equals("none", StringComparison.OrdinalIgnoreCase))
            return token;

        return _tokens.TryGetValue(token, out var resolved) ? resolved : token;
    }

    private static string ApplyAlpha(string hexColor, int level)
    {
        if (!hexColor.StartsWith('#')) return hexColor;

        string cleanHex = hexColor[1..];

        // Если передан короткий формат #RGB -> разворачиваем в #RRGGBB
        if (cleanHex.Length == 3)
        {
            cleanHex = $"{cleanHex[0]}{cleanHex[0]}{cleanHex[1]}{cleanHex[1]}{cleanHex[2]}{cleanHex[2]}";
        }

        // Берем только первые 6 символов (RGB), отбрасывая старую альфу при её наличии
        if (cleanHex.Length >= 6)
        {
            string rgb = cleanHex[..6].ToUpperInvariant();
            byte alphaByte = (byte)Math.Round(AlphaLevels[level] * 255);
            return $"#{rgb}{alphaByte:X2}";
        }

        return hexColor;
    }
}
