using System;
using System.Xml.Linq;
using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Scene;
using DeclarativeSvg.Core.Styling;

namespace DeclarativeSvg.Core.Elements;

public readonly record struct CornerRadii(double TopLeft, double TopRight, double BottomRight, double BottomLeft)
{
    public static CornerRadii Zero => new(0, 0, 0, 0);
    public static CornerRadii TopOnly(double radius) => new(radius, radius, 0, 0);
    public static CornerRadii BottomOnly(double radius) => new(0, 0, radius, radius);
    public static CornerRadii LeftOnly(double radius) => new(radius, 0, 0, radius);
    public static CornerRadii RightOnly(double radius) => new(0, radius, radius, 0);

    public static implicit operator CornerRadii(double uniform) => new(uniform, uniform, uniform, uniform);
    public static implicit operator CornerRadii((double Top, double Bottom) tb) => new(tb.Top, tb.Top, tb.Bottom, tb.Bottom);
    public static implicit operator CornerRadii((double TL, double TR, double BR, double BL) c) => new(c.TL, c.TR, c.BR, c.BL);
}

public class SvgRoundedBox : SvgElementBase
{
    public CornerRadii Radii { get; set; } = CornerRadii.Zero;
    public string Fill { get; set; } = "Surface";
    public string Stroke { get; set; } = "Border";
    public double StrokeWidth { get; set; } = 0;
    public string? StrokeDashArray { get; set; }

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible || Width <= 0 || Height <= 0) return null;

        // Если задан общий CornerRadius, а Radii нулевой — используем общий
        var r = (Radii == CornerRadii.Zero && CornerRadius > 0)
            ? new CornerRadii(CornerRadius, CornerRadius, CornerRadius, CornerRadius)
            : Radii;

        double maxR = Math.Min(Width, Height) / 2.0;
        double tl = Math.Clamp(r.TopLeft, 0, maxR);
        double tr = Math.Clamp(r.TopRight, 0, maxR);
        double br = Math.Clamp(r.BottomRight, 0, maxR);
        double bl = Math.Clamp(r.BottomLeft, 0, maxR);

        string d = BuildRoundedRectPath(X, Y, Width, Height, tl, tr, br, bl);
        var ns = SvgBuildContext.Ns;

        var path = new XElement(ns + "path",
            new XAttribute("d", d),
            new XAttribute("fill", context.ResolveColor(Fill))
        );

        if (StrokeWidth > 0 && !string.IsNullOrWhiteSpace(Stroke))
        {
            path.SetAttributeValue("stroke", context.ResolveColor(Stroke));
            path.SetAttributeValue("stroke-width", Fmt(StrokeWidth));

            if (!string.IsNullOrWhiteSpace(StrokeDashArray))
            {
                path.SetAttributeValue("stroke-dasharray", StrokeDashArray);
            }
        }

        double avgRadius = (tl + tr + br + bl) / 4.0;
        ApplyCommonAttributes(path);
        return VectorEffectRenderer.WrapWithBoxEffect(path, Effect, context, X, Y, Width, Height, avgRadius, Id);
    }

    private static string BuildRoundedRectPath(double x, double y, double w, double h, double tl, double tr, double br, double bl)
    {
        double r = x + w;
        double b = y + h;

        return $"M {Fmt(x + tl)} {Fmt(y)} " +
               $"L {Fmt(r - tr)} {Fmt(y)} " +
               (tr > 0 ? $"A {Fmt(tr)} {Fmt(tr)} 0 0 1 {Fmt(r)} {Fmt(y + tr)} " : "") +
               $"L {Fmt(r)} {Fmt(b - br)} " +
               (br > 0 ? $"A {Fmt(br)} {Fmt(br)} 0 0 1 {Fmt(r - br)} {Fmt(b)} " : "") +
               $"L {Fmt(x + bl)} {Fmt(b)} " +
               (bl > 0 ? $"A {Fmt(bl)} {Fmt(bl)} 0 0 1 {Fmt(x)} {Fmt(b - bl)} " : "") +
               $"L {Fmt(x)} {Fmt(y + tl)} " +
               (tl > 0 ? $"A {Fmt(tl)} {Fmt(tl)} 0 0 1 {Fmt(x + tl)} {Fmt(y)} " : "") +
               "Z";
    }
}
