using System;
using System.Collections.Generic;
using System.Linq;
using DeclarativeSvg.Core.Elements;
using DeclarativeSvg.Core.Layout;

namespace DeclarativeSvg.Core.Components;

public sealed class TableColumn
{
    public string Header { get; set; } = string.Empty;
    public LayoutSize Width { get; set; } = LayoutSize.Star(1);
    public TextHorizontalAlign Align { get; set; } = TextHorizontalAlign.Left;
    public string? ColumnFill { get; set; } // Индивидуальный фон столбца (опционально)
    public string? TextColor { get; set; }
    public bool IsBold { get; set; } = false;
}

public sealed class TableCellStyle
{
    public string? Fill { get; set; }
    public string? TextColor { get; set; }
    public bool? IsBold { get; set; }
}

public class SvgTable : SvgVStack
{
    public string? TopCaption { get; set; }
    public string? BottomCaption { get; set; }

    public List<TableColumn> Columns { get; set; } = [];
    public List<string[]> Rows { get; set; } = [];
    public string[]? FooterRow { get; set; }

    // Оформление
    public string HeaderFill { get; set; } = "Primary1";
    public string HeaderTextColor { get; set; } = "Surface";
    public string OddRowFill { get; set; } = "Surface";
    public string EvenRowFill { get; set; } = "SurfaceAlt";
    public string FooterFill { get; set; } = "Primary4/5";
    public string GridLineColor { get; set; } = "Border";
    public double GridLineWidth { get; set; } = 14;
    public double FontSize { get; set; } = 165;

    // Точечное форматирование по координатам (row, col) и условный делегат
    public Dictionary<(int Row, int Col), TableCellStyle> CellStyles { get; } = [];
    public Func<int, int, string, TableCellStyle?>? ConditionalFormatter { get; set; }

    public SvgTable()
    {
        Spacing = 100;
    }

    // Удобный хелпер для быстрой инициализации массивами строк
    public void SetSimpleHeaders(params string[] headers)
    {
        Columns = headers.Select(h => new TableColumn { Header = h }).ToList();
    }

    public override (double Width, double Height) MeasureDesiredSize(double availableWidth, double availableHeight)
    {
        BuildTableLayout();
        return base.MeasureDesiredSize(availableWidth, availableHeight);
    }

    protected override void ArrangeChildren()
    {
        BuildTableLayout();
        base.ArrangeChildren();
    }

    private void BuildTableLayout()
    {
        var list = (System.Collections.IList)Children;
        list.Clear();

        if (!string.IsNullOrWhiteSpace(TopCaption))
        {
            Add(new SvgHeading
            {
                LayoutHeight = LayoutSize.Auto,
                Level = 4,
                Text = TopCaption!,
                ShowAccentBar = true,
                AccentColor = HeaderFill
            });
        }

        int colCount = Math.Max(Columns.Count, Rows.Count > 0 ? Rows.Max(r => r.Length) : 0);
        if (colCount == 0) return;

        var colWidths = Enumerable.Range(0, colCount)
            .Select(i => i < Columns.Count ? Columns[i].Width : LayoutSize.Star(1))
            .ToList();

        // Внутренний контейнер самой таблицы с общей рамкой и скруглением
        var tableFrame = new SvgCard
        {
            LayoutHeight = LayoutSize.Auto,
            Padding = Styling.Thickness.Zero,
            Spacing = 0,
            CornerRadius = 120,
            Stroke = GridLineColor,
            StrokeWidth = GridLineWidth,
            Effect = Effect
        };

        // 1. Ряд заголовков
        if (Columns.Any(c => !string.IsNullOrWhiteSpace(c.Header)))
        {
            var headerGrid = new SvgGrid
            {
                LayoutHeight = LayoutSize.Auto,
                Columns = colWidths,
                Rows = [LayoutSize.Auto]
            };

            for (int c = 0; c < colCount; c++)
            {
                var colDef = c < Columns.Count ? Columns[c] : new TableColumn();
                headerGrid.Add(new SvgFramedTextBox
                {
                    GridColumn = c,
                    LayoutHeight = LayoutSize.Auto,
                    Text = colDef.Header,
                    Fill = HeaderFill,
                    Color = HeaderTextColor,
                    FontSize = FontSize * 1.05,
                    IsBold = true,
                    HorizontalAlign = colDef.Align,
                    VerticalAlign = TextVerticalAlign.Center,
                    Stroke = GridLineColor,
                    StrokeWidth = GridLineWidth * 0.5,
                    CornerRadius = 0,
                    Padding = (140, 110)
                });
            }
            tableFrame.Add(headerGrid);
        }

        // 2. Строки данных
        for (int r = 0; r < Rows.Count; r++)
        {
            var rowValues = Rows[r];
            string defaultRowFill = (r % 2 == 0) ? OddRowFill : EvenRowFill;

            var rowGrid = new SvgGrid
            {
                LayoutHeight = LayoutSize.Auto,
                Columns = colWidths,
                Rows = [LayoutSize.Auto]
            };

            for (int c = 0; c < colCount; c++)
            {
                string val = c < rowValues.Length ? rowValues[c] : string.Empty;
                var colDef = c < Columns.Count ? Columns[c] : new TableColumn();

                // Применяем каскад стилей: строка -> столбец -> условное форматирование -> точечный стиль (row, col)
                string cellFill = colDef.ColumnFill ?? defaultRowFill;
                string cellTextColor = colDef.TextColor ?? "TextPrimary";
                bool cellBold = colDef.IsBold;

                var condStyle = ConditionalFormatter?.Invoke(r, c, val);
                if (condStyle is not null)
                {
                    if (condStyle.Fill is not null) cellFill = condStyle.Fill;
                    if (condStyle.TextColor is not null) cellTextColor = condStyle.TextColor;
                    if (condStyle.IsBold.HasValue) cellBold = condStyle.IsBold.Value;
                }

                if (CellStyles.TryGetValue((r, c), out var explicitStyle))
                {
                    if (explicitStyle.Fill is not null) cellFill = explicitStyle.Fill;
                    if (explicitStyle.TextColor is not null) cellTextColor = explicitStyle.TextColor;
                    if (explicitStyle.IsBold.HasValue) cellBold = explicitStyle.IsBold.Value;
                }

                rowGrid.Add(new SvgFramedTextBox
                {
                    GridColumn = c,
                    LayoutHeight = LayoutSize.Auto,
                    Text = val,
                    Fill = cellFill,
                    Color = cellTextColor,
                    FontSize = FontSize,
                    IsBold = cellBold,
                    HorizontalAlign = colDef.Align,
                    VerticalAlign = TextVerticalAlign.Center,
                    Stroke = GridLineColor,
                    StrokeWidth = GridLineWidth * 0.5,
                    CornerRadius = 0,
                    Padding = (140, 95)
                });
            }
            tableFrame.Add(rowGrid);
        }

        // 3. Строка итогов (FooterRow)
        if (FooterRow is not null && FooterRow.Length > 0)
        {
            var footerGrid = new SvgGrid
            {
                LayoutHeight = LayoutSize.Auto,
                Columns = colWidths,
                Rows = [LayoutSize.Auto]
            };

            for (int c = 0; c < colCount; c++)
            {
                string val = c < FooterRow.Length ? FooterRow[c] : string.Empty;
                var colDef = c < Columns.Count ? Columns[c] : new TableColumn();

                footerGrid.Add(new SvgFramedTextBox
                {
                    GridColumn = c,
                    LayoutHeight = LayoutSize.Auto,
                    Text = val,
                    Fill = FooterFill,
                    Color = "Primary1",
                    FontSize = FontSize,
                    IsBold = true,
                    HorizontalAlign = colDef.Align,
                    VerticalAlign = TextVerticalAlign.Center,
                    Stroke = GridLineColor,
                    StrokeWidth = GridLineWidth * 0.5,
                    CornerRadius = 0,
                    Padding = (140, 105)
                });
            }
            tableFrame.Add(footerGrid);
        }

        Add(tableFrame);

        if (!string.IsNullOrWhiteSpace(BottomCaption))
        {
            Add(new SvgTextBlock
            {
                LayoutHeight = LayoutSize.Auto,
                Text = BottomCaption!,
                Color = "TextSecondary",
                FontSize = FontSize * 0.85,
                HorizontalAlign = TextHorizontalAlign.Right
            });
        }
    }
}
