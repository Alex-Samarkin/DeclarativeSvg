using System;
using System.Xml.Linq;
using DeclarativeSvg.Core.Elements;
using DeclarativeSvg.Core.Layout;
using DeclarativeSvg.Core.Scene;

namespace DeclarativeSvg.Core.Components;

public class SvgKpiCard : SvgCard
{
    public string Title { get; set; } = "Показатель";
    public string Value { get; set; } = "0";
    public string? Subtitle { get; set; }

    // Бейдж динамики (например "+18.4%" или "-2.1%")
    public string? TrendText { get; set; }
    public bool IsPositiveTrend { get; set; } = true;

    // Мини-прогрессбар (если задан от 0.0 до 1.0)
    public double? Progress { get; set; }
    public string AccentColor { get; set; } = "Primary2";

    public SvgKpiCard()
    {
        Padding = 220;
        Spacing = 120;
        CornerRadius = 150;
    }

    public override (double Width, double Height) MeasureDesiredSize(double availableWidth, double availableHeight)
    {
        SyncKpiLayout();
        return base.MeasureDesiredSize(availableWidth, availableHeight);
    }

    protected override void ArrangeChildren()
    {
        SyncKpiLayout();
        base.ArrangeChildren();
    }

    private void SyncKpiLayout()
    {
        var list = (System.Collections.IList)Children;
        list.Clear();

        // 1. Верхняя строка: Название метрики + Бейдж тренда
        var topRow = new SvgGrid
        {
            LayoutHeight = LayoutSize.Auto,
            Columns = string.IsNullOrWhiteSpace(TrendText) ? ["1*"] : ["1*", "Auto"],
            Rows = [LayoutSize.Auto],
            ColumnSpacing = 100
        };

        topRow.Add(new SvgTextBlock
        {
            GridColumn = 0,
            LayoutHeight = LayoutSize.Auto,
            Text = Title,
            Color = "TextSecondary",
            FontSize = 175,
            IsBold = true,
            VerticalAlign = TextVerticalAlign.Center
        });

        if (!string.IsNullOrWhiteSpace(TrendText))
        {
            string trendColor = IsPositiveTrend ? "Accent1" : "Accent3";
            topRow.Add(new SvgButton
            {
                GridColumn = 1,
                LayoutWidth = LayoutSize.Auto,
                LayoutHeight = 320,
                Text = TrendText!,
                Variant = ButtonVariant.Secondary,
                AccentColor = trendColor,
                FontSize = 145,
                CornerRadius = 160,
                Padding = (90, 15)
            });
        }
        Add(topRow);

        // 2. Крупное значение KPI
        Add(new SvgTextBlock
        {
            LayoutHeight = LayoutSize.Auto,
            Text = Value,
            Color = "TextPrimary",
            FontSize = 440,
            IsBold = true,
            LineHeight = 1.05
        });

        // 3. Дополнительная подпись (если есть)
        if (!string.IsNullOrWhiteSpace(Subtitle))
        {
            Add(new SvgTextBlock
            {
                LayoutHeight = LayoutSize.Auto,
                Text = Subtitle!,
                Color = "TextSecondary",
                FontSize = 150
            });
        }

        // 4. Векторный мини-прогрессбар (если задан Progress 0..1)
        // 4. Векторный мини-прогрессбар (если задан Progress 0..1)
        if (Progress.HasValue)
        {
            double clamped = Math.Clamp(Progress.Value, 0.0, 1.0);
            var barGrid = new SvgGrid
            {
                LayoutHeight = 70,
                Margin = (0, 60, 0, 0),
                Columns = clamped is <= 0.001 or >= 0.999
                    ? [LayoutSize.Star(1)]
                    : [LayoutSize.Star(clamped), LayoutSize.Star(1.0 - clamped)]
            };

            // Фоновая дорожка на всю ширину
            barGrid.Add(new SvgBox
            {
                GridColumn = 0,
                GridColumnSpan = barGrid.Columns.Count,
                Fill = $"{AccentColor}/2",
                CornerRadius = 35,
                ZIndex = 0
            });

            if (clamped > 0.001)
            {
                barGrid.Add(new SvgBox
                {
                    GridColumn = 0,
                    Fill = AccentColor,
                    CornerRadius = 35,
                    ZIndex = 1
                });
            }

            Add(barGrid);
        }

    }
}
