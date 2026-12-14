using System;
using System.Xml.Linq;
using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Scene;

namespace DeclarativeSvg.Core.Elements;

public class SvgHeading : SvgElementBase
{
    // Шкала размеров шрифта для уровней 1..8 (индексы 1..8)
    private static readonly double[] LevelFontSizes = [300, 240, 220, 200, 180, 160, 140, 120, 100];

    private int _level = 1;
    public int Level
    {
        get => _level;
        set => _level = Math.Clamp(value, 1, 8);
    }

    public string Text { get; set; } = string.Empty;
    public string Color { get; set; } = "TextPrimary";
    public string AccentColor { get; set; } = "Primary2";
    public string FontFamily { get; set; } = "Segoe UI";
    public TextHorizontalAlign HorizontalAlign { get; set; } = TextHorizontalAlign.Left;

    public bool ShowUnderline { get; set; } = false;
    public bool ShowAccentBar { get; set; } = false;

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible || string.IsNullOrWhiteSpace(Text) || ContentWidth <= 0) return null;

        double fontSize = LevelFontSizes[Level];
        bool isBold = Level <= 5;
        double barWidth = ShowAccentBar ? Math.Max(24, fontSize * 0.12) : 0;
        double barGap = ShowAccentBar ? fontSize * 0.35 : 0;

        var group = new SvgGroup
        {
            Id = Id,
            X = X,
            Y = Y,
            Width = Width,
            Height = Height,
            Padding = Padding,
            ZIndex = ZIndex
        };

        // Опциональная вертикальная акцентная полоска слева от текста
        if (ShowAccentBar)
        {
            double barHeight = fontSize * 1.15;
            group.Add(new SvgBox
            {
                X = 0,
                Y = (ContentHeight > barHeight ? (ContentHeight - barHeight) / 2.0 : 0),
                Width = barWidth,
                Height = barHeight,
                CornerRadius = barWidth / 2.0,
                Fill = AccentColor
            });
        }

        // Текст заголовка через SvgTextBlock (с поддержкой переноса длинных заголовков)
        group.Add(new SvgTextBlock
        {
            X = barWidth + barGap,
            Y = 0,
            Width = Math.Max(0, ContentWidth - barWidth - barGap),
            Height = ContentHeight,
            Text = Text,
            Color = Color,
            FontFamily = FontFamily,
            FontSize = fontSize,
            IsBold = isBold,
            LineHeight = 1.15,
            HorizontalAlign = HorizontalAlign,
            VerticalAlign = ContentHeight > 0 ? TextVerticalAlign.Center : TextVerticalAlign.Top,
            ClipToBounds = ContentHeight > 0
        });

        // Опциональное подчеркивание на всю ширину блока
        if (ShowUnderline && ContentHeight > 0)
        {
            double lineThickness = Math.Max(10, fontSize * 0.05);
            group.Add(new SvgLine
            {
                X = 0,
                Y = ContentHeight - lineThickness,
                X2 = ContentWidth,
                Y2 = ContentHeight - lineThickness,
                Stroke = AccentColor,
                StrokeWidth = lineThickness,
                RoundCaps = true
            });
        }

        return group.BuildSvg(context);
    }

    public override (double Width, double Height) MeasureDesiredSize(double availableWidth, double availableHeight)
    {
        if (string.IsNullOrWhiteSpace(Text))
            return (Padding.Horizontal, Padding.Vertical);

        double fontSize = LevelFontSizes[Level];
        bool isBold = Level <= 5;
        double barWidth = ShowAccentBar ? Math.Max(24, fontSize * 0.12) : 0;
        double barGap = ShowAccentBar ? fontSize * 0.35 : 0;

        double textAvailW = LayoutWidth.IsFixed
            ? Math.Max(0, LayoutWidth.Value - Padding.Horizontal - barWidth - barGap)
            : Math.Max(0, availableWidth - Padding.Horizontal - barWidth - barGap);

        var probe = new SvgTextBlock
        {
            Text = Text,
            FontFamily = FontFamily,
            FontSize = fontSize,
            IsBold = isBold,
            LineHeight = 1.15
        };

        var (tw, th) = probe.MeasureDesiredSize(textAvailW, availableHeight);
        double underlineExtra = ShowUnderline ? Math.Max(24, fontSize * 0.15) : 0;

        double w = LayoutWidth.IsFixed ? LayoutWidth.Value : tw + barWidth + barGap + Padding.Horizontal;
        double h = LayoutHeight.IsFixed ? LayoutHeight.Value : th + underlineExtra + Padding.Vertical;
        return (w, h);
    }

}
