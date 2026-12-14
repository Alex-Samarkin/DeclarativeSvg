using System;
using System.Collections.Generic;

namespace DeclarativeSvg.Core.Styling;

public sealed class TypographyTheme
{
    public string Name { get; init; } = "ModernUI";
    public string Description { get; init; } = string.Empty;
    public string HeadingFont { get; init; } = "Segoe UI";
    public string BodyFont { get; init; } = "Segoe UI";
    public double ScaleFactor { get; init; } = 1.0;      // Общий множитель кегля
    public double LineHeight { get; init; } = 1.3;       // Межстрочный интервал

    private static readonly Dictionary<string, TypographyTheme> _presets = new(StringComparer.OrdinalIgnoreCase);

    static TypographyTheme()
    {
        Register(new() { Name = "ModernUI", Description = "Сбалансированный системный гротеск (по умолчанию)", HeadingFont = "Segoe UI", BodyFont = "Segoe UI", ScaleFactor = 1.0, LineHeight = 1.3 });
        Register(new() { Name = "Editorial", Description = "Журнальная верстка: антиква в заголовках + легкий гротеск", HeadingFont = "Georgia", BodyFont = "Segoe UI", ScaleFactor = 1.05, LineHeight = 1.4 });
        Register(new() { Name = "ClassicSerif", Description = "Академическая и книжная классика", HeadingFont = "Times New Roman", BodyFont = "Georgia", ScaleFactor = 1.0, LineHeight = 1.38 });
        Register(new() { Name = "SwissGrid", Description = "Швейцарский стиль: плотный гротеск и строгие пропорции", HeadingFont = "Arial", BodyFont = "Arial", ScaleFactor = 0.98, LineHeight = 1.25 });
        Register(new() { Name = "Technical", Description = "Инженерная документация и схемы", HeadingFont = "Consolas", BodyFont = "Segoe UI", ScaleFactor = 0.95, LineHeight = 1.28 });
        Register(new() { Name = "TerminalMono", Description = "Моноширинная типографика для кода и логов", HeadingFont = "Consolas", BodyFont = "Consolas", ScaleFactor = 0.92, LineHeight = 1.32 });
        Register(new() { Name = "Executive", Description = "Деловые презентации с крупными акцентами", HeadingFont = "Calibri", BodyFont = "Calibri", ScaleFactor = 1.08, LineHeight = 1.32 });
        Register(new() { Name = "CompactDense", Description = "Плотная подача для больших таблиц и дашбордов", HeadingFont = "Segoe UI", BodyFont = "Segoe UI", ScaleFactor = 0.85, LineHeight = 1.2 });
        Register(new() { Name = "PosterLarge", Description = "Крупный плакатный шрифт для обзорных схем", HeadingFont = "Segoe UI", BodyFont = "Segoe UI", ScaleFactor = 1.22, LineHeight = 1.25 });
        Register(new() { Name = "Humanist", Description = "Мягкий гуманистический шрифт для обучения и гайдов", HeadingFont = "Trebuchet MS", BodyFont = "Verdana", ScaleFactor = 0.96, LineHeight = 1.36 });
        Register(new() { Name = "LegalFormal", Description = "Строгий официальный стиль", HeadingFont = "Cambria", BodyFont = "Cambria", ScaleFactor = 1.0, LineHeight = 1.35 });
        Register(new() { Name = "MinimalAir", Description = "Воздушная типографика с увеличенным интерлиньяжем", HeadingFont = "Segoe UI Light", BodyFont = "Segoe UI", ScaleFactor = 1.02, LineHeight = 1.48 });
    }

    private static void Register(TypographyTheme theme) => _presets[theme.Name] = theme;

    public static TypographyTheme GetPreset(string? name) =>
        !string.IsNullOrWhiteSpace(name) && _presets.TryGetValue(name.Trim(), out var theme)
            ? theme
            : _presets["ModernUI"];

    public static IEnumerable<TypographyTheme> All => _presets.Values;
}
