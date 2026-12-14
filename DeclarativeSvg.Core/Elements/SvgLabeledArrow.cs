using System;
using System.Xml.Linq;
using SkiaSharp;
using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Scene;

namespace DeclarativeSvg.Core.Elements;

public class SvgLabeledArrow : SvgElementBase
{
    public double? X2 { get; set; }
    public double? Y2 { get; set; }
    public BoxLineDirection Direction { get; set; } = BoxLineDirection.HorizontalCenter;

    public string Stroke { get; set; } = "Secondary1";
    public double StrokeWidth { get; set; } = 24;
    public string? StrokeDashArray { get; set; }
    public bool StartArrow { get; set; } = false;
    public bool EndArrow { get; set; } = true;

    public string Label { get; set; } = string.Empty;
    public string LabelColor { get; set; } = "TextPrimary";
    public string BadgeFill { get; set; } = "Surface";
    public string BadgeStroke { get; set; } = "Border";
    public double FontSize { get; set; } = 150;

    // Положение подписи вдоль стрелки (0.5 = ровно по центру)
    public double LabelPosition { get; set; } = 0.5;

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible) return null;

        var (x1, y1, x2, y2) = ResolveEndpoints();

        var group = new SvgGroup
        {
            Id = Id,
            X = 0,
            Y = 0,
            ZIndex = ZIndex
        };

        // 1. Сама линия со стрелкой
        group.Add(new SvgLine
        {
            X = x1,
            Y = y1,
            X2 = x2,
            Y2 = y2,
            Stroke = Stroke,
            StrokeWidth = StrokeWidth,
            StrokeDashArray = StrokeDashArray,
            StartArrow = StartArrow,
            EndArrow = EndArrow,
            Effect = Effect
        });

        // 2. Подпись на плашке-капсуле в заданной точке отрезка
        if (!string.IsNullOrWhiteSpace(Label))
        {
            double t = Math.Clamp(LabelPosition, 0.1, 0.9);
            double midX = x1 + (x2 - x1) * t;
            double midY = y1 + (y2 - y1) * t;

            using var typeface = SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold);
            using var font = new SKFont(typeface, (float)FontSize);
            double textWidth = font.MeasureText(Label);

            double padX = FontSize * 0.65;
            double padY = FontSize * 0.35;
            double badgeW = textWidth + padX * 2;
            double badgeH = FontSize * 1.2 + padY * 2;

            group.Add(new SvgBox
            {
                X = midX - badgeW / 2.0,
                Y = midY - badgeH / 2.0,
                Width = badgeW,
                Height = badgeH,
                CornerRadius = badgeH / 2.0,
                Fill = BadgeFill,
                Stroke = BadgeStroke,
                StrokeWidth = 14
            });

            group.Add(new SvgTextBlock
            {
                X = midX - badgeW / 2.0,
                Y = midY - badgeH / 2.0,
                Width = badgeW,
                Height = badgeH,
                Text = Label,
                Color = LabelColor,
                FontSize = FontSize,
                IsBold = true,
                HorizontalAlign = TextHorizontalAlign.Center,
                VerticalAlign = TextVerticalAlign.Center
            });
        }

        return group.BuildSvg(context);
    }

    private (double x1, double y1, double x2, double y2) ResolveEndpoints()
    {
        if (X2.HasValue && Y2.HasValue)
            return (X, Y, X2.Value, Y2.Value);

        double left = X + Padding.Left;
        double top = Y + Padding.Top;
        double right = left + ContentWidth;
        double bottom = top + ContentHeight;

        return Direction switch
        {
            BoxLineDirection.BottomLeftToTopRight => (left, bottom, right, top),
            BoxLineDirection.HorizontalCenter => (left, top + ContentHeight / 2.0, right, top + ContentHeight / 2.0),
            BoxLineDirection.VerticalCenter => (left + ContentWidth / 2.0, top, left + ContentWidth / 2.0, bottom),
            _ => (left, top, right, bottom)
        };
    }
}
