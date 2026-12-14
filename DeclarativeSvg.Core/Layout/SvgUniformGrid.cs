using System;
using System.Linq;

namespace DeclarativeSvg.Core.Layout;

public enum FlowOrientation
{
    Horizontal, // Заполнение по строкам слева направо с переносом вниз
    Vertical    // Заполнение по столбцам сверху вниз с переносом вправо
}

public class SvgUniformGrid : SvgLayoutContainer
{
    public int? Columns { get; set; }
    public int? Rows { get; set; }
    public FlowOrientation Orientation { get; set; } = FlowOrientation.Horizontal;

    public double ColumnSpacing { get; set; } = 0;
    public double RowSpacing { get; set; } = 0;

    // Опциональные фиксированные размеры ячейки (если null — делят пространство контейнера поровну)
    public double? FixedCellWidth { get; set; }
    public double? FixedCellHeight { get; set; }

    protected override void ArrangeChildren()
    {
        var visible = Children.Where(c => c.Visible).ToList();
        int count = visible.Count;
        if (count == 0) return;

        int cols, rows;

        if (Orientation == FlowOrientation.Horizontal)
        {
            cols = Columns is > 0
                ? Columns.Value
                : (Rows is > 0 ? (int)Math.Ceiling((double)count / Rows.Value) : (int)Math.Ceiling(Math.Sqrt(count)));
            rows = (int)Math.Ceiling((double)count / cols);
        }
        else
        {
            rows = Rows is > 0
                ? Rows.Value
                : (Columns is > 0 ? (int)Math.Ceiling((double)count / Columns.Value) : (int)Math.Ceiling(Math.Sqrt(count)));
            cols = (int)Math.Ceiling((double)count / rows);
        }

        double cellW = FixedCellWidth ?? Math.Max(0, (ContentWidth - ColumnSpacing * Math.Max(0, cols - 1)) / cols);
        double cellH = FixedCellHeight ?? Math.Max(0, (ContentHeight - RowSpacing * Math.Max(0, rows - 1)) / rows);

        for (int i = 0; i < count; i++)
        {
            int r = Orientation == FlowOrientation.Horizontal ? (i / cols) : (i % rows);
            int c = Orientation == FlowOrientation.Horizontal ? (i % cols) : (i / rows);

            var child = visible[i];
            double x = c * (cellW + ColumnSpacing);
            double y = r * (cellH + RowSpacing);

            child.X = x + child.Margin.Left;
            child.Y = y + child.Margin.Top;
            child.Width = Math.Max(0, cellW - child.Margin.Horizontal);
            child.Height = Math.Max(0, cellH - child.Margin.Vertical);
        }
    }
}
