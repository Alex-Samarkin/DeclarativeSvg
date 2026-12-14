using System;
using System.Xml.Linq;
using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Scene;

namespace DeclarativeSvg.Core.Elements;

public class SvgCheckBox : SvgElementBase
{
    public bool IsChecked { get; set; } = true;
    public bool IsRadio { get; set; } = false;
    public string Label { get; set; } = string.Empty;

    public string AccentColor { get; set; } = "Primary2";
    public string LabelColor { get; set; } = "TextPrimary";
    public double BoxSize { get; set; } = 220;
    public double FontSize { get; set; } = 175;
    public double Gap { get; set; } = 90;

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible || ContentWidth <= 0 || ContentHeight <= 0) return null;

        double size = Math.Min(BoxSize, Math.Min(ContentWidth, ContentHeight));
        double boxY = (ContentHeight - size) / 2.0;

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

        string boxFill = IsChecked ? AccentColor : "Surface";
        string boxStroke = IsChecked ? AccentColor : "Secondary2";
        double strokeW = Math.Max(14, size * 0.09);

        if (IsRadio)
        {
            // Круглый радио-переключатель
            group.Add(new SvgEllipse
            {
                X = 0,
                Y = boxY,
                Width = size,
                Height = size,
                Fill = IsChecked ? "Surface" : "Surface",
                Stroke = boxStroke,
                StrokeWidth = strokeW,
                Effect = Effect
            });

            if (IsChecked)
            {
                double dotSize = size * 0.52;
                double dotOffset = (size - dotSize) / 2.0;
                group.Add(new SvgEllipse
                {
                    X = dotOffset,
                    Y = boxY + dotOffset,
                    Width = dotSize,
                    Height = dotSize,
                    Fill = AccentColor
                });
            }
        }
        else
        {
            // Квадратный чекбокс со скруглением и векторной галочкой
            group.Add(new SvgBox
            {
                X = 0,
                Y = boxY,
                Width = size,
                Height = size,
                CornerRadius = size * 0.22,
                Fill = boxFill,
                Stroke = boxStroke,
                StrokeWidth = strokeW,
                Effect = Effect
            });

            if (IsChecked)
            {
                group.Add(new SvgPolyline
                {
                    Stroke = "Surface",
                    StrokeWidth = Math.Max(18, size * 0.12),
                    Points =
                    [
                        (size * 0.24, boxY + size * 0.52),
                        (size * 0.43, boxY + size * 0.72),
                        (size * 0.77, boxY + size * 0.30)
                    ]
                });
            }
        }

        // Текстовая подпись справа от индикатора
        if (!string.IsNullOrWhiteSpace(Label))
        {
            double textX = size + Gap;
            double textW = ContentWidth - textX;
            if (textW > 0)
            {
                group.Add(new SvgTextBlock
                {
                    X = textX,
                    Y = 0,
                    Width = textW,
                    Height = ContentHeight,
                    Text = Label,
                    Color = LabelColor,
                    FontSize = FontSize,
                    VerticalAlign = TextVerticalAlign.Center
                });
            }
        }

        return group.BuildSvg(context);
    }

    public override (double Width, double Height) MeasureDesiredSize(double availableWidth, double availableHeight)
    {
        using var typeface = SkiaSharp.SKTypeface.FromFamilyName("Segoe UI", SkiaSharp.SKFontStyle.Normal);
        using var font = new SkiaSharp.SKFont(typeface, (float)FontSize);

        double labelW = string.IsNullOrWhiteSpace(Label) ? 0 : Gap + font.MeasureText(Label);
        double w = LayoutWidth.IsFixed ? LayoutWidth.Value : BoxSize + labelW + Padding.Horizontal;
        double h = LayoutHeight.IsFixed ? LayoutHeight.Value : Math.Max(BoxSize, FontSize * 1.3) + Padding.Vertical;
        return (w, h);
    }

}
