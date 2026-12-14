using System;
using System.Xml.Linq;
using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Elements;
using DeclarativeSvg.Core.Layout;
using DeclarativeSvg.Core.Scene;

namespace DeclarativeSvg.Core.Components;

public enum CalloutVariant { Info, Success, Warning, Danger }
public enum CalloutBarSide { Left, Right, Top, Bottom }

public class SvgCallout : SvgElementBase
{
    public CalloutVariant Variant { get; set; } = CalloutVariant.Info;
    public CalloutBarSide BarSide { get; set; } = CalloutBarSide.Left;

    public string? Title { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? IconSymbol { get; set; }
    public bool ShowIcon { get; set; } = true;

    public double BarThickness { get; set; } = 36;
    public double FontSize { get; set; } = 165;

    public SvgCallout()
    {
        CornerRadius = 120;
        Padding = 200;
    }

    public override (double Width, double Height) MeasureDesiredSize(double availableWidth, double availableHeight)
    {
        var inner = BuildInnerStack(availableWidth);
        var (w, h) = inner.MeasureDesiredSize(availableWidth, availableHeight);
        return (LayoutWidth.IsFixed ? LayoutWidth.Value : availableWidth,
                LayoutHeight.IsFixed ? LayoutHeight.Value : h);
    }

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible || Width <= 0 || Height <= 0) return null;

        var (accentColor, defaultIcon) = Variant switch
        {
            CalloutVariant.Success => ("Accent1", "✓"),
            CalloutVariant.Warning => ("Accent2", "!"),
            CalloutVariant.Danger => ("Accent3", "✕"),
            _ => ("Primary2", "i")
        };

        var ns = SvgBuildContext.Ns;
        var wrapper = new XElement(ns + "g");
        ApplyCommonAttributes(wrapper);

        // 1. Фоновая плашка выноски
        var bgNode = new SvgBox
        {
            X = X,
            Y = Y,
            Width = Width,
            Height = Height,
            CornerRadius = CornerRadius,
            Fill = $"{accentColor}/1",
            Stroke = $"{accentColor}/4",
            StrokeWidth = 16,
            Effect = Effect
        }.BuildSvg(context);
        if (bgNode is not null) wrapper.Add(bgNode);

        // 2. Акцентная полоса с выбранной стороны (Left, Right, Top, Bottom)
        var (barX, barY, barW, barH, barRadii) = BarSide switch
        {
            CalloutBarSide.Right => (X + Width - BarThickness, Y, BarThickness, Height, CornerRadii.RightOnly(CornerRadius)),
            CalloutBarSide.Top => (X, Y, Width, BarThickness, CornerRadii.TopOnly(CornerRadius)),
            CalloutBarSide.Bottom => (X, Y + Height - BarThickness, Width, BarThickness, CornerRadii.BottomOnly(CornerRadius)),
            _ => (X, Y, BarThickness, Height, CornerRadii.LeftOnly(CornerRadius))
        };

        var barNode = new SvgRoundedBox
        {
            X = barX,
            Y = barY,
            Width = barW,
            Height = barH,
            Radii = barRadii,
            Fill = accentColor,
            StrokeWidth = 0
        }.BuildSvg(context);
        if (barNode is not null) wrapper.Add(barNode);

        // 3. Внутреннее содержимое (иконка + заголовок + текст)
        var content = BuildInnerStack(Width, accentColor, defaultIcon);
        content.X = X;
        content.Y = Y;
        content.Width = Width;
        content.Height = Height;
        content.ArrangeLayout();

        var contentNode = content.BuildSvg(context);
        if (contentNode is not null) wrapper.Add(contentNode);

        return wrapper;
    }

    private SvgHStack BuildInnerStack(double targetWidth, string accentColor = "Primary2", string defaultIcon = "i")
    {
        // Увеличиваем отступ со стороны акцентной полосы
        var pad = Padding;
        pad = BarSide switch
        {
            CalloutBarSide.Left => pad with { Left = pad.Left + BarThickness },
            CalloutBarSide.Right => pad with { Right = pad.Right + BarThickness },
            CalloutBarSide.Top => pad with { Top = pad.Top + BarThickness },
            CalloutBarSide.Bottom => pad with { Bottom = pad.Bottom + BarThickness },
            _ => pad
        };

        var hStack = new SvgHStack
        {
            Padding = pad,
            Spacing = 180,
            ItemVerticalAlign = VerticalAlignment.Top
        };

        if (ShowIcon)
        {
            double iconSize = FontSize * 2.1;
            var iconGroup = new SvgGroup
            {
                LayoutWidth = iconSize,
                LayoutHeight = iconSize
            };
            iconGroup.Add(new SvgEllipse
            {
                X = 0,
                Y = 0,
                Width = iconSize,
                Height = iconSize,
                Fill = accentColor
            });
            iconGroup.Add(new SvgTextBlock
            {
                X = 0,
                Y = 0,
                Width = iconSize,
                Height = iconSize,
                Text = string.IsNullOrWhiteSpace(IconSymbol) ? defaultIcon : IconSymbol!,
                Color = "Surface",
                FontSize = FontSize * 1.15,
                IsBold = true,
                HorizontalAlign = TextHorizontalAlign.Center,
                VerticalAlign = TextVerticalAlign.Center
            });
            hStack.Add(iconGroup);
        }

        var textStack = new SvgVStack
        {
            LayoutWidth = "1*",
            LayoutHeight = LayoutSize.Auto,
            Spacing = 80
        };

        if (!string.IsNullOrWhiteSpace(Title))
        {
            textStack.Add(new SvgHeading
            {
                LayoutHeight = LayoutSize.Auto,
                Level = 4,
                Text = Title!,
                Color = accentColor
            });
        }

        if (!string.IsNullOrWhiteSpace(Text))
        {
            textStack.Add(new SvgTextBlock
            {
                LayoutHeight = LayoutSize.Auto,
                Text = Text,
                Color = "TextPrimary",
                FontSize = FontSize,
                LineHeight = 1.3
            });
        }

        hStack.Add(textStack);
        return hStack;
    }
}
