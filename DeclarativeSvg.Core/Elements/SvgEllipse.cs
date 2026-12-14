using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Scene;
using DeclarativeSvg.Core.Styling;
using System;
using System.Xml.Linq;

namespace DeclarativeSvg.Core.Elements;

public class SvgEllipse : SvgElementBase
{
    public string Fill { get; set; } = "Primary1";
    public string Stroke { get; set; } = "none";
    public double StrokeWidth { get; set; } = 0;
    public string? StrokeDashArray { get; set; }

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible || ContentWidth <= 0 || ContentHeight <= 0) return null;

        double rx = ContentWidth / 2.0;
        double ry = ContentHeight / 2.0;
        double cx = X + Padding.Left + rx;
        double cy = Y + Padding.Top + ry;

        var ns = SvgBuildContext.Ns;
        XElement shape;

        if (Math.Abs(rx - ry) < 0.001)
        {
            shape = new XElement(ns + "circle",
                new XAttribute("cx", Fmt(cx)),
                new XAttribute("cy", Fmt(cy)),
                new XAttribute("r", Fmt(rx))
            );
        }
        else
        {
            shape = new XElement(ns + "ellipse",
                new XAttribute("cx", Fmt(cx)),
                new XAttribute("cy", Fmt(cy)),
                new XAttribute("rx", Fmt(rx)),
                new XAttribute("ry", Fmt(ry))
            );
        }

        shape.SetAttributeValue("fill", context.ResolveColor(Fill));

        if (StrokeWidth > 0 && !string.IsNullOrWhiteSpace(Stroke))
        {
            shape.SetAttributeValue("stroke", context.ResolveColor(Stroke));
            shape.SetAttributeValue("stroke-width", Fmt(StrokeWidth));

            if (!string.IsNullOrWhiteSpace(StrokeDashArray))
            {
                shape.SetAttributeValue("stroke-dasharray", StrokeDashArray);
            }
        }

        ApplyCommonAttributes(shape);
        return VectorEffectRenderer.WrapWithEllipseEffect(shape, Effect, context, cx, cy, rx, ry, Id);
    }
}
