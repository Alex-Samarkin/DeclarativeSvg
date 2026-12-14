using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Scene;
using DeclarativeSvg.Core.Styling;
using System.Xml.Linq;

namespace DeclarativeSvg.Core.Elements;

public enum BoxLineDirection
{
    TopLeftToBottomRight,
    BottomLeftToTopRight,
    HorizontalCenter,
    VerticalCenter
}

public class SvgLine : SvgElementBase
{
    public double? X2 { get; set; }
    public double? Y2 { get; set; }
    public BoxLineDirection Direction { get; set; } = BoxLineDirection.TopLeftToBottomRight;

    public string Stroke { get; set; } = "Secondary1";
    public double StrokeWidth { get; set; } = 16;
    public string? StrokeDashArray { get; set; }
    public bool RoundCaps { get; set; } = true;

    public bool StartArrow { get; set; } = false;
    public bool EndArrow { get; set; } = false;

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible || StrokeWidth <= 0) return null;

        var (x1, y1, x2, y2) = ResolveEndpoints();
        string resolvedColor = context.ResolveColor(Stroke);
        var ns = SvgBuildContext.Ns;

        var line = new XElement(ns + "line",
            new XAttribute("x1", Fmt(x1)),
            new XAttribute("y1", Fmt(y1)),
            new XAttribute("x2", Fmt(x2)),
            new XAttribute("y2", Fmt(y2)),
            new XAttribute("stroke", resolvedColor),
            new XAttribute("stroke-width", Fmt(StrokeWidth))
        );

        if (RoundCaps)
        {
            line.SetAttributeValue("stroke-linecap", "round");
        }

        if (!string.IsNullOrWhiteSpace(StrokeDashArray))
        {
            line.SetAttributeValue("stroke-dasharray", StrokeDashArray);
        }

        if (EndArrow || StartArrow)
        {
            string markerId = EnsureArrowMarker(context, resolvedColor);
            if (EndArrow) line.SetAttributeValue("marker-end", $"url(#{markerId})");
            if (StartArrow) line.SetAttributeValue("marker-start", $"url(#{markerId})");
        }

        ApplyCommonAttributes(line);
        return VectorEffectRenderer.WrapWithLineEffect(line, Effect, context, x1, y1, x2, y2, StrokeWidth, RoundCaps, Id);

    }

    private (double x1, double y1, double x2, double y2) ResolveEndpoints()
    {
        if (X2.HasValue && Y2.HasValue)
        {
            return (X, Y, X2.Value, Y2.Value);
        }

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

    private static string EnsureArrowMarker(SvgBuildContext context, string hexColor)
    {
        string safeId = "arrow_" + hexColor.TrimStart('#');
        var ns = SvgBuildContext.Ns;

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
                new XAttribute("fill", hexColor)
            )
        ));

        return safeId;
    }
}
