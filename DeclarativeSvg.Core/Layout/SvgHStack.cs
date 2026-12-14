using System;
using System.Collections.Generic;
using System.Linq;
using DeclarativeSvg.Core.Abstractions;

namespace DeclarativeSvg.Core.Layout;

public class SvgHStack : SvgLayoutContainer
{
    public double Spacing { get; set; } = 0;
    public VerticalAlignment ItemVerticalAlign { get; set; } = VerticalAlignment.Stretch;

    public override (double Width, double Height) MeasureDesiredSize(double availableWidth, double availableHeight)
    {
        var visible = Children.Where(c => c.Visible).ToList();
        if (visible.Count == 0) return (Padding.Horizontal, Padding.Vertical);

        double innerH = Math.Max(0, availableHeight - Padding.Vertical);
        double totalW = Padding.Horizontal + Spacing * Math.Max(0, visible.Count - 1);
        double maxH = 0;

        foreach (var child in visible)
        {
            double childAvailH = Math.Max(0, innerH - child.Margin.Vertical);
            var (cw, ch) = child.MeasureDesiredSize(double.PositiveInfinity, childAvailH);

            double resolvedW = child.LayoutWidth.IsFixed ? child.LayoutWidth.Value : cw;
            double resolvedH = child.LayoutHeight.IsFixed ? child.LayoutHeight.Value : ch;

            totalW += resolvedW + child.Margin.Horizontal;
            maxH = Math.Max(maxH, resolvedH + child.Margin.Vertical);
        }

        double w = LayoutWidth.IsFixed ? LayoutWidth.Value : totalW;
        double h = LayoutHeight.IsFixed ? LayoutHeight.Value : maxH;
        return (w, h);
    }

    protected override void ArrangeChildren()
    {
        var visible = Children.Where(c => c.Visible).ToList();
        if (visible.Count == 0) return;

        double totalSpacing = Spacing * Math.Max(0, visible.Count - 1);
        double usedFixedWidth = totalSpacing;
        double totalStarWeight = 0;

        var measuredWidths = new Dictionary<ISvgElement, double>(visible.Count);

        foreach (var child in visible)
        {
            usedFixedWidth += child.Margin.Horizontal;
            double childAvailH = Math.Max(0, ContentHeight - child.Margin.Vertical);

            if (child.LayoutWidth.IsFixed)
            {
                measuredWidths[child] = child.LayoutWidth.Value;
                usedFixedWidth += child.LayoutWidth.Value;
            }
            else if (child.LayoutWidth.IsAuto)
            {
                var (cw, _) = child.MeasureDesiredSize(double.PositiveInfinity, childAvailH);
                measuredWidths[child] = cw;
                usedFixedWidth += cw;
            }
            else
            {
                double weight = child.LayoutWidth.IsStar ? child.LayoutWidth.Value : 1.0;
                totalStarWeight += weight;
            }
        }

        double remainingWidth = Math.Max(0, ContentWidth - usedFixedWidth);
        double unitStarWidth = totalStarWeight > 0 ? remainingWidth / totalStarWeight : 0;

        double currentX = 0;
        foreach (var child in visible)
        {
            double finalW = measuredWidths.TryGetValue(child, out double mw)
                ? mw
                : unitStarWidth * (child.LayoutWidth.IsStar ? child.LayoutWidth.Value : 1.0);

            double childAvailH = Math.Max(0, ContentHeight - child.Margin.Vertical);
            double finalH;

            if (child.LayoutHeight.IsFixed)
            {
                finalH = Math.Min(childAvailH, child.LayoutHeight.Value);
            }
            else if (child.LayoutHeight.IsAuto || ItemVerticalAlign != VerticalAlignment.Stretch)
            {
                var (_, ch) = child.MeasureDesiredSize(finalW, childAvailH);
                finalH = Math.Min(childAvailH, ch);
            }
            else
            {
                finalH = childAvailH;
            }

            double finalY = ItemVerticalAlign switch
            {
                VerticalAlignment.Center => child.Margin.Top + (childAvailH - finalH) / 2.0,
                VerticalAlignment.Bottom => child.Margin.Top + (childAvailH - finalH),
                _ => child.Margin.Top
            };

            child.X = currentX + child.Margin.Left;
            child.Y = finalY;
            child.Width = Math.Max(0, finalW);
            child.Height = Math.Max(0, finalH);

            currentX += finalW + child.Margin.Horizontal + Spacing;
        }
    }
}
