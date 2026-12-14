using System;
using System.Collections.Generic;
using System.Xml.Linq;
using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Elements;
using DeclarativeSvg.Core.Layout;
using DeclarativeSvg.Core.Scene;
using DeclarativeSvg.Core.Styling;

namespace DeclarativeSvg.Core.Components;

public sealed class TimelineItem
{
    public string DateOrStep { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AccentColor { get; set; } = "Primary2";
    public bool IsHighlighted { get; set; } = false;
}

public class SvgTimeline : SvgLayoutContainer
{
    public FlowOrientation Orientation { get; set; } = FlowOrientation.Vertical;
    public List<TimelineItem> Items { get; set; } = [];

    public string TrackColor { get; set; } = "Secondary3";
    public double TrackThickness { get; set; } = 24;
    public double NodeSize { get; set; } = 240;
    public double ItemSpacing { get; set; } = 260;

    protected override void ArrangeChildren()
    {
        var list = (System.Collections.IList)Children;
        list.Clear();

        if (Items.Count == 0) return;

        if (Orientation == FlowOrientation.Vertical)
            BuildVerticalTimeline();
        else
            BuildHorizontalTimeline();
    }

    private void BuildVerticalTimeline()
    {
        double trackCenterX = NodeSize / 2.0 + 40;
        double currentY = 0;
        double firstNodeCenterY = 0;
        double lastNodeCenterY = 0;

        for (int i = 0; i < Items.Count; i++)
        {
            var item = Items[i];
            double cardX = NodeSize + 240;
            double cardW = Math.Max(400, ContentWidth - cardX);

            // Собираем карточку события
            var card = new SvgCard
            {
                X = cardX,
                Y = currentY,
                Width = cardW,
                Padding = 180,
                Spacing = 80,
                CornerRadius = 130,
                Fill = item.IsHighlighted ? $"{item.AccentColor}/1" : "Surface",
                Stroke = item.IsHighlighted ? item.AccentColor : "Border",
                StrokeWidth = item.IsHighlighted ? 26 : 18,
                Effect = VectorEffect.CreateShadow(offsetY: 35, spread: 80, maxOpacity: 0.14)
            };

            if (!string.IsNullOrWhiteSpace(item.DateOrStep))
            {
                card.Add(new SvgTextBlock
                {
                    LayoutHeight = LayoutSize.Auto,
                    Text = item.DateOrStep,
                    Color = item.AccentColor,
                    FontSize = 150,
                    IsBold = true
                });
            }

            if (!string.IsNullOrWhiteSpace(item.Title))
            {
                card.Add(new SvgHeading
                {
                    LayoutHeight = LayoutSize.Auto,
                    Level = 4,
                    Text = item.Title
                });
            }

            if (!string.IsNullOrWhiteSpace(item.Description))
            {
                card.Add(new SvgTextBlock
                {
                    LayoutHeight = LayoutSize.Auto,
                    Text = item.Description,
                    Color = "TextSecondary",
                    FontSize = 155,
                    LineHeight = 1.3
                });
            }

            var (_, cardH) = card.MeasureDesiredSize(cardW, double.PositiveInfinity);
            card.Height = cardH;
            card.ArrangeLayout();
            Add(card);

            double nodeCenterY = currentY + Math.Min(cardH / 2.0, 260);
            if (i == 0) firstNodeCenterY = nodeCenterY;
            lastNodeCenterY = nodeCenterY;

            // Узел-кружок на оси таймлайна
            Add(new SvgEllipse
            {
                X = trackCenterX - NodeSize / 2.0,
                Y = nodeCenterY - NodeSize / 2.0,
                Width = NodeSize,
                Height = NodeSize,
                Fill = item.AccentColor,
                Stroke = "Surface",
                StrokeWidth = 30,
                ZIndex = 2,
                Effect = item.IsHighlighted
                    ? VectorEffect.CreateGlow(color: item.AccentColor, spread: 110, maxOpacity: 0.35)
                    : null
            });

            // Горизонтальная перемычка от узла к карточке
            Add(new SvgLine
            {
                X = trackCenterX + NodeSize / 2.0,
                Y = nodeCenterY,
                X2 = cardX,
                Y2 = nodeCenterY,
                Stroke = item.AccentColor,
                StrokeWidth = 18,
                ZIndex = 1
            });

            currentY += cardH + ItemSpacing;
        }

        // Непрерывная вертикальная ось от первого до последнего узла (ZIndex = 0, под узлами)
        if (Items.Count > 1)
        {
            Add(new SvgLine
            {
                X = trackCenterX,
                Y = firstNodeCenterY,
                X2 = trackCenterX,
                Y2 = lastNodeCenterY,
                Stroke = TrackColor,
                StrokeWidth = TrackThickness,
                ZIndex = 0
            });
        }
    }

    private void BuildHorizontalTimeline()
    {
        int count = Items.Count;
        double colW = (ContentWidth - ItemSpacing * (count - 1)) / count;
        double trackY = NodeSize / 2.0 + 40;
        double cardTopY = NodeSize + 220;

        for (int i = 0; i < count; i++)
        {
            var item = Items[i];
            double colX = i * (colW + ItemSpacing);
            double nodeCenterX = colX + colW / 2.0;

            Add(new SvgEllipse
            {
                X = nodeCenterX - NodeSize / 2.0,
                Y = trackY - NodeSize / 2.0,
                Width = NodeSize,
                Height = NodeSize,
                Fill = item.AccentColor,
                Stroke = "Surface",
                StrokeWidth = 30,
                ZIndex = 2,
                Effect = item.IsHighlighted
                    ? VectorEffect.CreateGlow(color: item.AccentColor, spread: 100, maxOpacity: 0.35)
                    : null
            });

            Add(new SvgLine
            {
                X = nodeCenterX,
                Y = trackY + NodeSize / 2.0,
                X2 = nodeCenterX,
                Y2 = cardTopY,
                Stroke = item.AccentColor,
                StrokeWidth = 18,
                ZIndex = 1
            });

            var card = new SvgCard
            {
                X = colX,
                Y = cardTopY,
                Width = colW,
                Padding = 160,
                Spacing = 80,
                CornerRadius = 130,
                Fill = item.IsHighlighted ? $"{item.AccentColor}/1" : "Surface",
                Stroke = item.IsHighlighted ? item.AccentColor : "Border",
                StrokeWidth = item.IsHighlighted ? 26 : 18
            };

            if (!string.IsNullOrWhiteSpace(item.DateOrStep))
                card.Add(new SvgTextBlock { LayoutHeight = LayoutSize.Auto, Text = item.DateOrStep, Color = item.AccentColor, FontSize = 145, IsBold = true });

            if (!string.IsNullOrWhiteSpace(item.Title))
                card.Add(new SvgHeading { LayoutHeight = LayoutSize.Auto, Level = 5, Text = item.Title });

            if (!string.IsNullOrWhiteSpace(item.Description))
                card.Add(new SvgTextBlock { LayoutHeight = LayoutSize.Auto, Text = item.Description, Color = "TextSecondary", FontSize = 145 });

            var (_, cardH) = card.MeasureDesiredSize(colW, double.PositiveInfinity);
            card.Height = cardH;
            card.ArrangeLayout();
            Add(card);
        }

        if (count > 1)
        {
            Add(new SvgLine
            {
                X = colW / 2.0,
                Y = trackY,
                X2 = ContentWidth - colW / 2.0,
                Y2 = trackY,
                Stroke = TrackColor,
                StrokeWidth = TrackThickness,
                ZIndex = 0
            });
        }
    }
}
