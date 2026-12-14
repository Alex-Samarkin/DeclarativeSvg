using System;
using System.Collections.Generic;
using System.Xml.Linq;
using SkiaSharp;
using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Elements;
using DeclarativeSvg.Core.Scene;

namespace DeclarativeSvg.Core.Components;

public enum AnchorSide { Auto, Top, Bottom, Left, Right }

public class SvgConnector : SvgElementBase
{
    public string FromId { get; set; } = string.Empty;
    public string ToId { get; set; } = string.Empty;

    public AnchorSide FromSide { get; set; } = AnchorSide.Auto;
    public AnchorSide ToSide { get; set; } = AnchorSide.Auto;

    public string Stroke { get; set; } = "Primary2";
    public double StrokeWidth { get; set; } = 26;
    public string? StrokeDashArray { get; set; }

    // Опциональные стрелки на концах
    public bool StartArrow { get; set; } = false;
    public bool EndArrow { get; set; } = true;

    // Опциональная текстовая подпись на линии
    public string? Label { get; set; }
    public string LabelColor { get; set; } = "TextPrimary";
    public string BadgeFill { get; set; } = "Surface";
    public double FontSize { get; set; } = 145;

    // Вынос колена от края блока перед первым поворотом
    public double StubLength { get; set; } = 220;

    public SvgConnector()
    {
        CornerRadius = 140;
        ZIndex = 5;
    }

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible) return null;
        if (!context.TryGetBounds(FromId, out var fromBox) || !context.TryGetBounds(ToId, out var toBox))
            return null;

        var (startSide, endSide) = ResolveSides(fromBox, toBox);
        var pStart = GetAnchorPoint(fromBox, startSide);
        var pEnd = GetAnchorPoint(toBox, endSide);

        var routePoints = BuildOrthogonalRoute(pStart, startSide, pEnd, endSide, StubLength);

        var group = new SvgGroup { Id = Id, ZIndex = ZIndex };

        // 1. Ортогональная ломаная через SvgPolyline (со скруглением поворотов и опциональной стрелкой)
        group.Add(new SvgPolyline
        {
            Points = routePoints,
            CornerRadius = CornerRadius,
            Stroke = Stroke,
            StrokeWidth = StrokeWidth,
            StrokeDashArray = StrokeDashArray,
            EndArrow = EndArrow,
            Effect = Effect
        });

        // Если нужна стрелка в начале — рисуем её через наложение короткого SvgLine на первый сегмент
        if (StartArrow && routePoints.Count >= 2)
        {
            group.Add(new SvgLine
            {
                X = routePoints[0].X,
                Y = routePoints[0].Y,
                X2 = routePoints[1].X,
                Y2 = routePoints[1].Y,
                Stroke = Stroke,
                StrokeWidth = StrokeWidth,
                StartArrow = true
            });
        }

        // 2. Текстовый бейдж посередине центрального сегмента маршрута
        if (!string.IsNullOrWhiteSpace(Label) && routePoints.Count >= 2)
        {
            int midIdx = routePoints.Count / 2;
            var a = routePoints[midIdx - 1];
            var b = routePoints[midIdx];
            double midX = (a.X + b.X) / 2.0;
            double midY = (a.Y + b.Y) / 2.0;

            using var typeface = SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold);
            using var font = new SKFont(typeface, (float)FontSize);
            double textW = font.MeasureText(Label!);

            double badgeW = textW + FontSize * 1.3;
            double badgeH = FontSize * 1.9;

            group.Add(new SvgBox
            {
                X = midX - badgeW / 2.0,
                Y = midY - badgeH / 2.0,
                Width = badgeW,
                Height = badgeH,
                CornerRadius = badgeH / 2.0,
                Fill = BadgeFill,
                Stroke = Stroke,
                StrokeWidth = 14
            });

            group.Add(new SvgTextBlock
            {
                X = midX - badgeW / 2.0,
                Y = midY - badgeH / 2.0,
                Width = badgeW,
                Height = badgeH,
                Text = Label!,
                Color = LabelColor,
                FontSize = FontSize,
                IsBold = true,
                HorizontalAlign = TextHorizontalAlign.Center,
                VerticalAlign = TextVerticalAlign.Center
            });
        }

        return group.BuildSvg(context);
    }

    private (AnchorSide start, AnchorSide end) ResolveSides(
        (double X, double Y, double Width, double Height) from,
        (double X, double Y, double Width, double Height) to)
    {
        double fCx = from.X + from.Width / 2.0;
        double fCy = from.Y + from.Height / 2.0;
        double tCx = to.X + to.Width / 2.0;
        double tCy = to.Y + to.Height / 2.0;

        double dx = tCx - fCx;
        double dy = tCy - fCy;

        AnchorSide autoFrom, autoTo;
        if (Math.Abs(dx) >= Math.Abs(dy))
        {
            autoFrom = dx >= 0 ? AnchorSide.Right : AnchorSide.Left;
            autoTo = dx >= 0 ? AnchorSide.Left : AnchorSide.Right;
        }
        else
        {
            autoFrom = dy >= 0 ? AnchorSide.Bottom : AnchorSide.Top;
            autoTo = dy >= 0 ? AnchorSide.Top : AnchorSide.Bottom;
        }

        return (FromSide == AnchorSide.Auto ? autoFrom : FromSide,
                ToSide == AnchorSide.Auto ? autoTo : ToSide);
    }

    private static (double X, double Y) GetAnchorPoint((double X, double Y, double Width, double Height) box, AnchorSide side) => side switch
    {
        AnchorSide.Top => (box.X + box.Width / 2.0, box.Y),
        AnchorSide.Bottom => (box.X + box.Width / 2.0, box.Y + box.Height),
        AnchorSide.Left => (box.X, box.Y + box.Height / 2.0),
        _ => (box.X + box.Width, box.Y + box.Height / 2.0)
    };

    private static List<(double X, double Y)> BuildOrthogonalRoute(
        (double X, double Y) p1, AnchorSide s1,
        (double X, double Y) p2, AnchorSide s2,
        double stub)
    {
        var pts = new List<(double X, double Y)> { p1 };

        // Вынос от стартового блока
        var out1 = StepOut(p1, s1, stub);
        var out2 = StepOut(p2, s2, stub);

        bool s1Horiz = s1 is AnchorSide.Left or AnchorSide.Right;
        bool s2Horiz = s2 is AnchorSide.Left or AnchorSide.Right;

        if (s1Horiz && s2Horiz)
        {
            double midX = (out1.X + out2.X) / 2.0;
            pts.Add((midX, p1.Y));
            pts.Add((midX, p2.Y));
        }
        else if (!s1Horiz && !s2Horiz)
        {
            double midY = (out1.Y + out2.Y) / 2.0;
            pts.Add((p1.X, midY));
            pts.Add((p2.X, midY));
        }
        else if (s1Horiz && !s2Horiz)
        {
            pts.Add((p2.X, p1.Y));
        }
        else
        {
            pts.Add((p1.X, p2.Y));
        }

        pts.Add(p2);
        return pts;
    }

    private static (double X, double Y) StepOut((double X, double Y) p, AnchorSide side, double dist) => side switch
    {
        AnchorSide.Top => (p.X, p.Y - dist),
        AnchorSide.Bottom => (p.X, p.Y + dist),
        AnchorSide.Left => (p.X - dist, p.Y),
        _ => (p.X + dist, p.Y)
    };
}
