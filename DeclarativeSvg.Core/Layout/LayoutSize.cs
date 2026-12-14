using System;
using System.Globalization;

namespace DeclarativeSvg.Core.Layout;

public enum LayoutUnit
{
    Stretch, // Растягиваться на всю доступную область (по умолчанию)
    Fixed,   // Точный размер в единицах холста (например, 600)
    Star,    // Пропорциональная доля свободного места (например, 1*, 2.5*)
    Auto     // Вычислять по содержимому элемента (MeasureDesiredSize)
}

public readonly record struct LayoutSize(double Value, LayoutUnit Unit)
{
    public static LayoutSize Stretch => new(1, LayoutUnit.Stretch);
    public static LayoutSize Auto => new(0, LayoutUnit.Auto);
    public static LayoutSize Fixed(double pixels) => new(pixels, LayoutUnit.Fixed);
    public static LayoutSize Star(double weight = 1.0) => new(weight, LayoutUnit.Star);

    public bool IsFixed => Unit == LayoutUnit.Fixed;
    public bool IsStar => Unit == LayoutUnit.Star;
    public bool IsAuto => Unit == LayoutUnit.Auto;
    public bool IsStretch => Unit == LayoutUnit.Stretch;

    // Неявное приведение из числа: LayoutWidth = 800
    public static implicit operator LayoutSize(double pixels) => Fixed(pixels);
    public static implicit operator LayoutSize(int pixels) => Fixed(pixels);

    // Неявное приведение из строки: LayoutWidth = "2*" или "Auto" или "500"
    public static implicit operator LayoutSize(string spec) => Parse(spec);

    public static LayoutSize Parse(string spec)
    {
        if (string.IsNullOrWhiteSpace(spec)) return Stretch;

        string s = spec.Trim();
        if (s.Equals("auto", StringComparison.OrdinalIgnoreCase)) return Auto;
        if (s.Equals("stretch", StringComparison.OrdinalIgnoreCase)) return Stretch;

        if (s.EndsWith('*'))
        {
            string weightPart = s[..^1].Trim();
            if (string.IsNullOrEmpty(weightPart)) return Star(1.0);

            if (double.TryParse(weightPart, NumberStyles.Float, CultureInfo.InvariantCulture, out double w))
                return Star(Math.Max(0.0001, w));
        }

        if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double px))
            return Fixed(px);

        return Stretch;
    }
}
