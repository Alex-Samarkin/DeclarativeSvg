using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Scene;
using DeclarativeSvg.Core.Styling;
using System.Xml.Linq;

namespace DeclarativeSvg.Core.Elements;

public class SvgBox : SvgElementBase
{
    public string Fill { get; set; } = "Surface";
    public string Stroke { get; set; } = "Border";
    public double StrokeWidth { get; set; } = 0;
    public string? StrokeDashArray { get; set; }

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible || Width <= 0 || Height <= 0) return null;

        var ns = SvgBuildContext.Ns;
        var rect = new XElement(ns + "rect",
            new XAttribute("x", Fmt(X)),
            new XAttribute("y", Fmt(Y)),
            new XAttribute("width", Fmt(Width)),
            new XAttribute("height", Fmt(Height)),
            new XAttribute("fill", context.ResolveColor(Fill))
        );

        if (CornerRadius > 0)
        {
            rect.SetAttributeValue("rx", Fmt(CornerRadius));
            rect.SetAttributeValue("ry", Fmt(CornerRadius));
        }

        if (StrokeWidth > 0 && !string.IsNullOrWhiteSpace(Stroke))
        {
            rect.SetAttributeValue("stroke", context.ResolveColor(Stroke));
            rect.SetAttributeValue("stroke-width", Fmt(StrokeWidth));

            if (!string.IsNullOrWhiteSpace(StrokeDashArray))
            {
                rect.SetAttributeValue("stroke-dasharray", StrokeDashArray);
            }
        }

        ApplyCommonAttributes(rect);
        return VectorEffectRenderer.WrapWithBoxEffect(rect, Effect, context, X, Y, Width, Height, CornerRadius, Id);
    }
}
