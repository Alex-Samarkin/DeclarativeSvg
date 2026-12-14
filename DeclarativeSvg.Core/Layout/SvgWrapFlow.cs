using System;
using System.Collections.Generic;
using System.Linq;
using DeclarativeSvg.Core.Abstractions;

namespace DeclarativeSvg.Core.Layout;

public class SvgWrapFlow : SvgLayoutContainer
{
    public FlowOrientation Orientation { get; set; } = FlowOrientation.Horizontal;
    public double HorizontalSpacing { get; set; } = 160;
    public double VerticalSpacing { get; set; } = 160;

    // Для горизонтального потока: общая высота элементов (если null — берется максимум по строке)
    public double? ItemHeight { get; set; }

    // Для вертикального потока: общая ширина колонки (по умолчанию 3200)
    public double? ItemWidth { get; set; }

    public override (double Width, double Height) MeasureDesiredSize(double availableWidth, double availableHeight)
    {
        var visible = Children.Where(c => c.Visible).ToList();
        if (visible.Count == 0) return (Padding.Horizontal, Padding.Vertical);

        if (Orientation == FlowOrientation.Horizontal)
        {
            double maxW = Math.Max(0, availableWidth - Padding.Horizontal);
            double curX = 0;
            double totalH = Padding.Vertical;
            double rowMaxH = 0;
            bool hasInRow = false;

            foreach (var child in visible)
            {
                var (cw, ch) = child.MeasureDesiredSize(double.PositiveInfinity, double.PositiveInfinity);
                double w = (child.LayoutWidth.IsFixed ? child.LayoutWidth.Value : cw) + child.Margin.Horizontal;
                double h = (ItemHeight ?? (child.LayoutHeight.IsFixed ? child.LayoutHeight.Value : ch)) + child.Margin.Vertical;

                if (hasInRow && curX + w > maxW)
                {
                    totalH += rowMaxH + VerticalSpacing;
                    curX = 0;
                    rowMaxH = 0;
                    hasInRow = false;
                }

                curX += w + HorizontalSpacing;
                rowMaxH = Math.Max(rowMaxH, h);
                hasInRow = true;
            }

            if (hasInRow) totalH += rowMaxH;
            return (LayoutWidth.IsFixed ? LayoutWidth.Value : availableWidth,
                    LayoutHeight.IsFixed ? LayoutHeight.Value : totalH);
        }
        else
        {
            double colW = ItemWidth ?? 3200;
            double maxH = Math.Max(0, availableHeight - Padding.Vertical);
            double curY = 0;
            double totalW = Padding.Horizontal + colW;
            bool hasInCol = false;

            foreach (var child in visible)
            {
                double availChildW = Math.Max(0, colW - child.Margin.Horizontal);
                var (_, ch) = child.MeasureDesiredSize(availChildW, double.PositiveInfinity);
                double h = (child.LayoutHeight.IsFixed ? child.LayoutHeight.Value : ch) + child.Margin.Vertical;

                if (hasInCol && curY + h > maxH)
                {
                    totalW += colW + HorizontalSpacing;
                    curY = 0;
                    hasInCol = false;
                }

                curY += h + VerticalSpacing;
                hasInCol = true;
            }

            return (LayoutWidth.IsFixed ? LayoutWidth.Value : totalW,
                    LayoutHeight.IsFixed ? LayoutHeight.Value : availableHeight);
        }
    }

    protected override void ArrangeChildren()
    {
        var visible = Children.Where(c => c.Visible).ToList();
        if (visible.Count == 0) return;

        if (Orientation == FlowOrientation.Horizontal)
            ArrangeHorizontal(visible);
        else
            ArrangeVertical(visible);
    }

    private void ArrangeHorizontal(List<ISvgElement> visible)
    {
        // Разбиваем элементы на строки с учетом ContentWidth
        var rows = new List<(List<(ISvgElement Child, double W, double H)> Items, double RowHeight)>();
        var currentRow = new List<(ISvgElement Child, double W, double H)>();
        double currentX = 0;
        double currentRowMaxH = ItemHeight ?? 0;

        foreach (var child in visible)
        {
            var (cw, ch) = child.MeasureDesiredSize(double.PositiveInfinity, ItemHeight ?? double.PositiveInfinity);
            double boxW = child.LayoutWidth.IsFixed ? child.LayoutWidth.Value : cw;
            double boxH = ItemHeight ?? (child.LayoutHeight.IsFixed ? child.LayoutHeight.Value : ch);

            double totalItemW = boxW + child.Margin.Horizontal;

            if (currentRow.Count > 0 && currentX + totalItemW > ContentWidth)
            {
                rows.Add((currentRow, currentRowMaxH));
                currentRow = [];
                currentX = 0;
                currentRowMaxH = ItemHeight ?? 0;
            }

            currentRow.Add((child, boxW, boxH));
            currentX += totalItemW + HorizontalSpacing;
            if (!ItemHeight.HasValue)
            {
                currentRowMaxH = Math.Max(currentRowMaxH, boxH + child.Margin.Vertical);
            }
        }

        if (currentRow.Count > 0)
        {
            rows.Add((currentRow, currentRowMaxH));
        }

        // Расставляем строки сверху вниз, выравнивая высоту элементов в каждой строке
        double y = 0;
        foreach (var (items, rowH) in rows)
        {
            double x = 0;
            foreach (var (child, w, _) in items)
            {
                child.X = x + child.Margin.Left;
                child.Y = y + child.Margin.Top;
                child.Width = Math.Max(0, w);
                child.Height = Math.Max(0, rowH - child.Margin.Vertical);

                x += w + child.Margin.Horizontal + HorizontalSpacing;
            }
            y += rowH + VerticalSpacing;
        }
    }

    private void ArrangeVertical(List<ISvgElement> visible)
    {
        double colW = ItemWidth ?? Math.Min(3600, ContentWidth);
        double x = 0;
        double y = 0;
        bool hasInCol = false;

        foreach (var child in visible)
        {
            double innerW = Math.Max(0, colW - child.Margin.Horizontal);
            var (_, ch) = child.MeasureDesiredSize(innerW, double.PositiveInfinity);
            double boxH = child.LayoutHeight.IsFixed ? child.LayoutHeight.Value : ch;
            double totalItemH = boxH + child.Margin.Vertical;

            if (hasInCol && y + totalItemH > ContentHeight)
            {
                x += colW + HorizontalSpacing;
                y = 0;
                hasInCol = false;
            }

            child.X = x + child.Margin.Left;
            child.Y = y + child.Margin.Top;
            child.Width = Math.Max(0, innerW);
            child.Height = Math.Max(0, boxH);

            y += totalItemH + VerticalSpacing;
            hasInCol = true;
        }
    }
}
