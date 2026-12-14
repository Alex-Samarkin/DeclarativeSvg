using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Scene;

namespace DeclarativeSvg.Core.Elements;

public enum PolygonShape
{
    Diamond,      // Ромб (блок-схемы)
    TriangleUp,   // Треугольник вверх
    TriangleDown, // Треугольник вниз
    Hexagon,      // Шестиугольник
    Octagon,      // Восьмиугольник
    Star5,        // Пятиконечная звезда
    Regular       // Правильный многоугольник с заданным Sides
}

public class SvgPolygon : SvgElementBase
{
    public PolygonShape Shape { get; set; } = PolygonShape.Diamond;
    public int Sides { get; set; } = 6; // Используется для PolygonShape.Regular
    public double InnerRadiusRatio { get; set; } = 0.45; // Для звезды (соотношение внутреннего и внешнего радиусов)

    public string Fill { get; set; } = "Primary4";
    public string Stroke { get; set; } = "Primary1";
    public double StrokeWidth { get; set; } = 24;
    public string? StrokeDashArray { get; set; }
    public bool RoundCorners { get; set; } = true;

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible || ContentWidth <= 0 || ContentHeight <= 0) return null;

        var points = CalculatePoints();
        if (points.Count < 3) return null;

        string pointsAttr = string.Join(" ", points.Select(p => $"{Fmt(p.x)},{Fmt(p.y)}"));
        var ns = SvgBuildContext.Ns;

        var poly = new XElement(ns + "polygon",
            new XAttribute("points", pointsAttr),
            new XAttribute("fill", context.ResolveColor(Fill))
        );

        if (StrokeWidth > 0 && !string.IsNullOrWhiteSpace(Stroke))
        {
            poly.SetAttributeValue("stroke", context.ResolveColor(Stroke));
            poly.SetAttributeValue("stroke-width", Fmt(StrokeWidth));

            if (RoundCorners)
            {
                poly.SetAttributeValue("stroke-linejoin", "round");
            }

            if (!string.IsNullOrWhiteSpace(StrokeDashArray))
            {
                poly.SetAttributeValue("stroke-dasharray", StrokeDashArray);
            }
        }

        ApplyCommonAttributes(poly);
        return poly;
    }

    private List<(double x, double y)> CalculatePoints()
    {
        double left = X + Padding.Left;
        double top = Y + Padding.Top;
        double right = left + ContentWidth;
        double bottom = top + ContentHeight;
        double cx = left + ContentWidth / 2.0;
        double cy = top + ContentHeight / 2.0;
        double rx = ContentWidth / 2.0;
        double ry = ContentHeight / 2.0;

        return Shape switch
        {
            PolygonShape.Diamond =>
            [
                (cx, top),
                (right, cy),
                (cx, bottom),
                (left, cy)
            ],
            PolygonShape.TriangleUp =>
            [
                (cx, top),
                (right, bottom),
                (left, bottom)
            ],
            PolygonShape.TriangleDown =>
            [
                (left, top),
                (right, top),
                (cx, bottom)
            ],
            PolygonShape.Hexagon => BuildRegularPolygon(cx, cy, rx, ry, 6, -Math.PI / 2.0),
            PolygonShape.Octagon => BuildRegularPolygon(cx, cy, rx, ry, 8, Math.PI / 8.0),
            PolygonShape.Star5 => BuildStar(cx, cy, rx, ry, 5, InnerRadiusRatio),
            _ => BuildRegularPolygon(cx, cy, rx, ry, Math.Max(3, Sides), -Math.PI / 2.0)
        };
    }

    private static List<(double x, double y)> BuildRegularPolygon(
        double cx, double cy, double rx, double ry, int sides, double startAngle)
    {
        var pts = new List<(double x, double y)>(sides);
        double step = 2.0 * Math.PI / sides;
        for (int i = 0; i < sides; i++)
        {
            double angle = startAngle + i * step;
            pts.Add((cx + rx * Math.Cos(angle), cy + ry * Math.Sin(angle)));
        }
        return pts;
    }

    private static List<(double x, double y)> BuildStar(
        double cx, double cy, double rx, double ry, int spikes, double innerRatio)
    {
        var pts = new List<(double x, double y)>(spikes * 2);
        double step = Math.PI / spikes;
        double angle = -Math.PI / 2.0;

        for (int i = 0; i < spikes * 2; i++)
        {
            double factor = (i % 2 == 0) ? 1.0 : innerRatio;
            pts.Add((cx + rx * factor * Math.Cos(angle), cy + ry * factor * Math.Sin(angle)));
            angle += step;
        }
        return pts;
    }
}
