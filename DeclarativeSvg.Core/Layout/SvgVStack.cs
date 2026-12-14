using System;
using System.Collections.Generic;
using System.Linq;
using DeclarativeSvg.Core.Abstractions;

namespace DeclarativeSvg.Core.Layout;

public enum HorizontalAlignment { Stretch, Left, Center, Right }
public enum VerticalAlignment { Stretch, Top, Center, Bottom }

public class SvgVStack : SvgLayoutContainer
{
    public double Spacing { get; set; } = 0;
    public HorizontalAlignment ItemHorizontalAlign { get; set; } = HorizontalAlignment.Stretch;

    public override (double Width, double Height) MeasureDesiredSize(double availableWidth, double availableHeight)
    {
        var visible = Children.Where(c => c.Visible).ToList();
        if (visible.Count == 0) return (Padding.Horizontal, Padding.Vertical);

        double innerW = Math.Max(0, availableWidth - Padding.Horizontal);
        double totalH = Padding.Vertical + Spacing * Math.Max(0, visible.Count - 1);
        double maxW = 0;

        foreach (var child in visible)
        {
            double childAvailW = Math.Max(0, innerW - child.Margin.Horizontal);
            var (cw, ch) = child.MeasureDesiredSize(childAvailW, double.PositiveInfinity);

            double resolvedW = child.LayoutWidth.IsFixed ? child.LayoutWidth.Value : cw;
            double resolvedH = child.LayoutHeight.IsFixed ? child.LayoutHeight.Value : ch;

            maxW = Math.Max(maxW, resolvedW + child.Margin.Horizontal);
            totalH += resolvedH + child.Margin.Vertical;
        }

        double w = LayoutWidth.IsFixed ? LayoutWidth.Value : maxW;
        double h = LayoutHeight.IsFixed ? LayoutHeight.Value : totalH;
        return (w, h);
    }

    protected override void ArrangeChildren()
    {
        var visible = Children.Where(c => c.Visible).ToList();
        if (visible.Count == 0) return;

        double totalSpacing = Spacing * Math.Max(0, visible.Count - 1);
        double usedFixedHeight = totalSpacing;
        double totalStarWeight = 0;

        var measuredHeights = new Dictionary<ISvgElement, double>(visible.Count);

        // 1. Измеряем фиксированные и Auto-элементы, суммируем веса долей (*)
        foreach (var child in visible)
        {
            usedFixedHeight += child.Margin.Vertical;
            double childAvailW = Math.Max(0, ContentWidth - child.Margin.Horizontal);

            if (child.LayoutHeight.IsFixed)
            {
                measuredHeights[child] = child.LayoutHeight.Value;
                usedFixedHeight += child.LayoutHeight.Value;
            }
            else if (child.LayoutHeight.IsAuto)
            {
                var (_, ch) = child.MeasureDesiredSize(childAvailW, double.PositiveInfinity);
                measuredHeights[child] = ch;
                usedFixedHeight += ch;
            }
            else
            {
                double weight = child.LayoutHeight.IsStar ? child.LayoutHeight.Value : 1.0;
                totalStarWeight += weight;
            }
        }

        double remainingHeight = Math.Max(0, ContentHeight - usedFixedHeight);
        double unitStarHeight = totalStarWeight > 0 ? remainingHeight / totalStarWeight : 0;

        // 2. Расставляем элементы сверху вниз
        double currentY = 0;
        foreach (var child in visible)
        {
            double childAvailW = Math.Max(0, ContentWidth - child.Margin.Horizontal);
            double finalW;

            if (child.LayoutWidth.IsFixed)
            {
                finalW = Math.Min(childAvailW, child.LayoutWidth.Value);
            }
            else if (child.LayoutWidth.IsAuto || ItemHorizontalAlign != HorizontalAlignment.Stretch)
            {
                var (cw, _) = child.MeasureDesiredSize(childAvailW, double.PositiveInfinity);
                finalW = Math.Min(childAvailW, cw);
            }
            else
            {
                finalW = childAvailW;
            }

            double finalH = measuredHeights.TryGetValue(child, out double mh)
                ? mh
                : unitStarHeight * (child.LayoutHeight.IsStar ? child.LayoutHeight.Value : 1.0);

            double finalX = ItemHorizontalAlign switch
            {
                HorizontalAlignment.Center => child.Margin.Left + (childAvailW - finalW) / 2.0,
                HorizontalAlignment.Right => child.Margin.Left + (childAvailW - finalW),
                _ => child.Margin.Left
            };

            child.X = finalX;
            child.Y = currentY + child.Margin.Top;
            child.Width = Math.Max(0, finalW);
            child.Height = Math.Max(0, finalH);

            currentY += finalH + child.Margin.Vertical + Spacing;
        }
    }
}
