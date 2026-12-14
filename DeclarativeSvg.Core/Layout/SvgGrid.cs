using System;
using System.Collections.Generic;
using System.Linq;

namespace DeclarativeSvg.Core.Layout;

public class SvgGrid : SvgLayoutContainer
{
    public List<LayoutSize> Columns { get; set; } = [];
    public List<LayoutSize> Rows { get; set; } = [];
    public double ColumnSpacing { get; set; } = 0;
    public double RowSpacing { get; set; } = 0;

    protected override void ArrangeChildren()
    {
        var visible = Children.Where(c => c.Visible).ToList();
        if (visible.Count == 0) return;

        int colCount = Math.Max(1, Columns.Count > 0 ? Columns.Count : visible.Max(c => c.GridColumn + Math.Max(1, c.GridColumnSpan)));
        int rowCount = Math.Max(1, Rows.Count > 0 ? Rows.Count : visible.Max(c => c.GridRow + Math.Max(1, c.GridRowSpan)));

        var colDefs = NormalizeDefs(Columns, colCount);
        var rowDefs = NormalizeDefs(Rows, rowCount);

        var colWidths = ResolveTrackSizes(colDefs, ContentWidth, ColumnSpacing);

        var colOffsets = ComputeOffsets(colWidths, ColumnSpacing);
        
        // var rowHeights = ResolveTrackSizes(rowDefs, ContentHeight, RowSpacing);

        // Замените строку:
        // var rowHeights = ResolveTrackSizes(rowDefs, ContentHeight, RowSpacing);
        // На следующий блок:
        var rowHeights = ResolveRowHeightsWithAuto(rowDefs, visible, colWidths, colOffsets, colCount, rowCount);

        var rowOffsets = ComputeOffsets(rowHeights, RowSpacing);


        foreach (var child in visible)
        {
            int cStart = Math.Clamp(child.GridColumn, 0, colCount - 1);
            int cEnd = Math.Clamp(cStart + Math.Max(1, child.GridColumnSpan) - 1, cStart, colCount - 1);

            int rStart = Math.Clamp(child.GridRow, 0, rowCount - 1);
            int rEnd = Math.Clamp(rStart + Math.Max(1, child.GridRowSpan) - 1, rStart, rowCount - 1);

            double cellX = colOffsets[cStart];
            double cellY = rowOffsets[rStart];
            double cellW = (colOffsets[cEnd] + colWidths[cEnd]) - cellX;
            double cellH = (rowOffsets[rEnd] + rowHeights[rEnd]) - cellY;

            child.X = cellX + child.Margin.Left;
            child.Y = cellY + child.Margin.Top;
            child.Width = Math.Max(0, cellW - child.Margin.Horizontal);
            child.Height = Math.Max(0, cellH - child.Margin.Vertical);
        }
    }

    private static List<LayoutSize> NormalizeDefs(List<LayoutSize> defs, int count)
    {
        var result = new List<LayoutSize>(count);
        for (int i = 0; i < count; i++)
        {
            result.Add(i < defs.Count ? defs[i] : LayoutSize.Star(1.0));
        }
        return result;
    }

    private static double[] ResolveTrackSizes(List<LayoutSize> defs, double totalAvailable, double spacing)
    {
        int n = defs.Count;
        var sizes = new double[n];
        double usedFixed = spacing * Math.Max(0, n - 1);
        double totalWeight = 0;

        for (int i = 0; i < n; i++)
        {
            if (defs[i].IsFixed)
            {
                sizes[i] = defs[i].Value;
                usedFixed += defs[i].Value;
            }
            else
            {
                totalWeight += defs[i].IsStar ? defs[i].Value : 1.0;
            }
        }

        double remaining = Math.Max(0, totalAvailable - usedFixed);
        double unitStar = totalWeight > 0 ? remaining / totalWeight : 0;

        for (int i = 0; i < n; i++)
        {
            if (!defs[i].IsFixed)
            {
                double w = defs[i].IsStar ? defs[i].Value : 1.0;
                sizes[i] = unitStar * w;
            }
        }

        return sizes;
    }

    private static double[] ComputeOffsets(double[] sizes, double spacing)
    {
        var offsets = new double[sizes.Length];
        double acc = 0;
        for (int i = 0; i < sizes.Length; i++)
        {
            offsets[i] = acc;
            acc += sizes[i] + spacing;
        }
        return offsets;
    }

    public override (double Width, double Height) MeasureDesiredSize(double availableWidth, double availableHeight)
    {
        var visible = Children.Where(c => c.Visible).ToList();
        if (visible.Count == 0) return (Padding.Horizontal, Padding.Vertical);

        int colCount = Math.Max(1, Columns.Count > 0 ? Columns.Count : visible.Max(c => c.GridColumn + Math.Max(1, c.GridColumnSpan)));
        int rowCount = Math.Max(1, Rows.Count > 0 ? Rows.Count : visible.Max(c => c.GridRow + Math.Max(1, c.GridRowSpan)));

        var colDefs = NormalizeDefs(Columns, colCount);
        var rowDefs = NormalizeDefs(Rows, rowCount);

        double innerW = LayoutWidth.IsFixed
            ? Math.Max(0, LayoutWidth.Value - Padding.Horizontal)
            : Math.Max(0, availableWidth - Padding.Horizontal);

        // Вычисляем ширину колонок (если ширина сетки известна)
        double[] colWidths = double.IsInfinity(innerW)
            ? Enumerable.Repeat(1000.0, colCount).ToArray()
            : ResolveTrackSizes(colDefs, innerW, ColumnSpacing);

        var rowHeights = new double[rowCount];
        for (int r = 0; r < rowCount; r++)
        {
            if (rowDefs[r].IsFixed)
            {
                rowHeights[r] = rowDefs[r].Value;
                continue;
            }

            double maxRowH = 0;
            foreach (var child in visible.Where(c => c.GridRow == r && Math.Max(1, c.GridRowSpan) == 1))
            {
                int cStart = Math.Clamp(child.GridColumn, 0, colCount - 1);
                int cEnd = Math.Clamp(cStart + Math.Max(1, child.GridColumnSpan) - 1, cStart, colCount - 1);

                double spanW = 0;
                for (int c = cStart; c <= cEnd; c++) spanW += colWidths[c];
                spanW += ColumnSpacing * (cEnd - cStart);

                var (_, ch) = child.MeasureDesiredSize(Math.Max(0, spanW - child.Margin.Horizontal), double.PositiveInfinity);
                double resolvedH = child.LayoutHeight.IsFixed ? child.LayoutHeight.Value : ch;
                maxRowH = Math.Max(maxRowH, resolvedH + child.Margin.Vertical);
            }
            rowHeights[r] = maxRowH;
        }

        double totalH = rowHeights.Sum() + RowSpacing * Math.Max(0, rowCount - 1) + Padding.Vertical;
        double totalW = double.IsInfinity(innerW)
            ? colWidths.Sum() + ColumnSpacing * Math.Max(0, colCount - 1) + Padding.Horizontal
            : innerW + Padding.Horizontal;

        return (LayoutWidth.IsFixed ? LayoutWidth.Value : totalW,
                LayoutHeight.IsFixed ? LayoutHeight.Value : totalH);
    }

    private double[] ResolveRowHeightsWithAuto(
    List<LayoutSize> rowDefs,
    List<Abstractions.ISvgElement> visible,
    double[] colWidths,
    double[] colOffsets,
    int colCount,
    int rowCount)
    {
        var heights = new double[rowCount];
        double usedFixed = RowSpacing * Math.Max(0, rowCount - 1);
        double totalWeight = 0;

        for (int r = 0; r < rowCount; r++)
        {
            if (rowDefs[r].IsFixed)
            {
                heights[r] = rowDefs[r].Value;
                usedFixed += heights[r];
            }
            else if (rowDefs[r].IsAuto)
            {
                double maxH = 0;
                foreach (var child in visible.Where(c => c.GridRow == r && Math.Max(1, c.GridRowSpan) == 1))
                {
                    int cStart = Math.Clamp(child.GridColumn, 0, colCount - 1);
                    int cEnd = Math.Clamp(cStart + Math.Max(1, child.GridColumnSpan) - 1, cStart, colCount - 1);
                    double spanW = (colOffsets[cEnd] + colWidths[cEnd]) - colOffsets[cStart];

                    var (_, ch) = child.MeasureDesiredSize(Math.Max(0, spanW - child.Margin.Horizontal), double.PositiveInfinity);
                    double resolvedH = child.LayoutHeight.IsFixed ? child.LayoutHeight.Value : ch;
                    maxH = Math.Max(maxH, resolvedH + child.Margin.Vertical);
                }
                heights[r] = maxH;
                usedFixed += maxH;
            }
            else
            {
                totalWeight += rowDefs[r].IsStar ? rowDefs[r].Value : 1.0;
            }
        }

        double remaining = Math.Max(0, ContentHeight - usedFixed);
        double unitStar = totalWeight > 0 ? remaining / totalWeight : 0;

        for (int r = 0; r < rowCount; r++)
        {
            if (!rowDefs[r].IsFixed && !rowDefs[r].IsAuto)
            {
                double w = rowDefs[r].IsStar ? rowDefs[r].Value : 1.0;
                heights[r] = unitStar * w;
            }
        }

        return heights;
    }

}
