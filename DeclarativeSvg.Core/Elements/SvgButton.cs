using System.Xml.Linq;
using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Scene;

namespace DeclarativeSvg.Core.Elements;

public enum ButtonVariant
{
    Primary,   // Сплошная акцентная заливка, светлый текст
    Secondary, // Мягкая полупрозрачная заливка, цветной текст
    Outline    // Прозрачный/светлый фон, выраженная рамка
}

public class SvgButton : SvgElementBase
{
    public string Text { get; set; } = "Кнопка";
    public string? LeadingSymbol { get; set; } // Например "▶", "✓", "+", "★"
    public ButtonVariant Variant { get; set; } = ButtonVariant.Primary;

    public string AccentColor { get; set; } = "Primary2";
    public string TextColorOverride { get; set; } = string.Empty;
    public double FontSize { get; set; } = 170;

    public SvgButton()
    {
        CornerRadius = 90;
    }

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible || Width <= 0 || Height <= 0) return null;

        var (fill, stroke, strokeW, textColor) = Variant switch
        {
            ButtonVariant.Secondary => ($"{AccentColor}/2", AccentColor, 12.0, AccentColor),
            ButtonVariant.Outline => ("Surface", AccentColor, 20.0, AccentColor),
            _ => (AccentColor, "none", 0.0, "Surface")
        };

        if (!string.IsNullOrWhiteSpace(TextColorOverride))
        {
            textColor = TextColorOverride;
        }

        var group = new SvgGroup
        {
            Id = Id,
            X = X,
            Y = Y,
            Width = Width,
            Height = Height,
            ZIndex = ZIndex
        };

        group.Add(new SvgBox
        {
            X = 0,
            Y = 0,
            Width = Width,
            Height = Height,
            CornerRadius = CornerRadius,
            Fill = fill,
            Stroke = stroke,
            StrokeWidth = strokeW,
            Effect = Effect
        });

        string displayLabel = string.IsNullOrWhiteSpace(LeadingSymbol)
            ? Text
            : $"{LeadingSymbol}  {Text}";

        group.Add(new SvgTextBlock
        {
            X = 0,
            Y = 0,
            Width = Width,
            Height = Height,
            Padding = Padding == Styling.Thickness.Zero ? (80, 20) : Padding,
            Text = displayLabel,
            Color = textColor,
            FontSize = FontSize,
            IsBold = true,
            HorizontalAlign = TextHorizontalAlign.Center,
            VerticalAlign = TextVerticalAlign.Center
        });

        return group.BuildSvg(context);
    }

    public override (double Width, double Height) MeasureDesiredSize(double availableWidth, double availableHeight)
    {
        string displayLabel = string.IsNullOrWhiteSpace(LeadingSymbol)
            ? Text
            : $"{LeadingSymbol}  {Text}";

        using var typeface = SkiaSharp.SKTypeface.FromFamilyName("Segoe UI", SkiaSharp.SKFontStyle.Bold);
        using var font = new SkiaSharp.SKFont(typeface, (float)FontSize);

        double textW = font.MeasureText(displayLabel);
        var pad = Padding == Styling.Thickness.Zero ? new Styling.Thickness(120, 40) : Padding;

        double w = LayoutWidth.IsFixed ? LayoutWidth.Value : textW + pad.Horizontal;
        double h = LayoutHeight.IsFixed ? LayoutHeight.Value : FontSize * 1.25 + pad.Vertical;
        return (w, h);
    }

}
