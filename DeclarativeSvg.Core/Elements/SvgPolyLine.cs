using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Scene;

namespace DeclarativeSvg.Core.Elements;

public class SvgPolyline : SvgElementBase
{
    public List<(double X, double Y)> Points { get; set; } = [];
    public bool IsClosed { get; set; } = false;

    public string Fill { get; set; } = "none";
    public string Stroke { get; set; } = "Secondary1";
    public double StrokeWidth { get; set; } = 20;
    public string? StrokeDashArray { get; set; }
    public bool EndArrow { get; set; } = false;

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible || Points.Count < 2) return null;

        // Смещаем все точки на базовые (X, Y) элемента, чтобы ломаную можно было двигать целиком
        var absPoints = Points.Select(p => (X: p.X + X, Y: p.Y + Y)).ToList();
        string pathData = BuildRoundedPath(absPoints, CornerRadius, IsClosed);

        var ns = SvgBuildContext.Ns;
        string resolvedStroke = context.ResolveColor(Stroke);

        var path = new XElement(ns + "path",
            new XAttribute("d", pathData),
            new XAttribute("fill", context.ResolveColor(Fill)),
            new XAttribute("stroke-linejoin", "round"),
            new XAttribute("stroke-linecap", "round")
        );

        if (StrokeWidth > 0 && !string.IsNullOrWhiteSpace(Stroke))
        {
            path.SetAttributeValue("stroke", resolvedStroke);
            path.SetAttributeValue("stroke-width", Fmt(StrokeWidth));

            if (!string.IsNullOrWhiteSpace(StrokeDashArray))
            {
                path.SetAttributeValue("stroke-dasharray", StrokeDashArray);
            }
        }

        if (EndArrow && !IsClosed)
        {
            string safeId = "arrow_" + resolvedStroke.TrimStart('#');
            context.RegisterDef(safeId, new XElement(ns + "marker",
                new XAttribute("id", safeId),
                new XAttribute("viewBox", "0 0 10 10"),
                new XAttribute("refX", "8"),
                new XAttribute("refY", "5"),
                new XAttribute("markerWidth", "5"),
                new XAttribute("markerHeight", "5"),
                new XAttribute("orient", "auto-start-reverse"),
                new XElement(ns + "path",
                    new XAttribute("d", "M 0 1.5 L 9 5 L 0 8.5 z"),
                    new XAttribute("fill", resolvedStroke)
                )
            ));
            path.SetAttributeValue("marker-end", $"url(#{safeId})");
        }

        ApplyCommonAttributes(path);
        return path;
    }

    private static string BuildRoundedPath(List<(double X, double Y)> pts, double radius, bool closed)
    {
        var sb = new StringBuilder();
        int count = pts.Count;

        if (radius <= 0 || count < 3)
        {
            sb.Append($"M {Fmt(pts[0].X)} {Fmt(pts[0].Y)}");
            for (int i = 1; i < count; i++)
                sb.Append($" L {Fmt(pts[i].X)} {Fmt(pts[i].Y)}");
            if (closed) sb.Append(" Z");
            return sb.ToString();
        }

        for (int i = 0; i < count; i++)
        {
            if (!closed && (i == 0 || i == count - 1))
            {
                sb.Append(i == 0
                    ? $"M {Fmt(pts[i].X)} {Fmt(pts[i].Y)}"
                    : $" L {Fmt(pts[i].X)} {Fmt(pts[i].Y)}");
                continue;
            }

            var prev = pts[(i - 1 + count) % count];
            var curr = pts[i];
            var next = pts[(i + 1) % count];

            var (dx1, dy1, len1) = VectorInfo(curr, prev);
            var (dx2, dy2, len2) = VectorInfo(curr, next);

            double r = Math.Min(radius, Math.Min(len1, len2) / 2.0);
            double startX = curr.X + dx1 * r;
            double startY = curr.Y + dy1 * r;
            double endX = curr.X + dx2 * r;
            double endY = curr.Y + dy2 * r;

            sb.Append(i == 0 ? $"M {Fmt(startX)} {Fmt(startY)}" : $" L {Fmt(startX)} {Fmt(startY)}");
            sb.Append($" Q {Fmt(curr.X)} {Fmt(curr.Y)} {Fmt(endX)} {Fmt(endY)}");
        }

        if (closed) sb.Append(" Z");
        return sb.ToString();
    }

    private static (double ux, double uy, double len) VectorInfo((double X, double Y) from, (double X, double Y) to)
    {
        double dx = to.X - from.X;
        double dy = to.Y - from.Y;
        double len = Math.Sqrt(dx * dx + dy * dy);
        return len > 0.0001 ? (dx / len, dy / len, len) : (0, 0, 0);
    }
}
