using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Elements;
using DeclarativeSvg.Core.Layout;
using DeclarativeSvg.Core.Scene;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;

namespace DeclarativeSvg.Core.Components;

public class SvgSectionCard : SvgCard
{
    public string? HeaderText { get; set; }
    public string? HeaderBadge { get; set; }
    public string HeaderFill { get; set; } = "Primary1";
    public string HeaderTextColor { get; set; } = "Surface";
    public double HeaderFontSize { get; set; } = 220;

    public string? FooterText { get; set; }
    public string FooterFill { get; set; } = "SurfaceAlt";
    public string FooterTextColor { get; set; } = "TextSecondary";
    public double FooterFontSize { get; set; } = 155;

    public double BodySpacing { get; set; } = 160;
    public Styling.Thickness BodyPadding { get; set; } = 240;

    private readonly List<ISvgElement> _bodyItems = [];
    public void AddBody(ISvgElement element) => _bodyItems.Add(element);

    public SvgSectionCard()
    {
        // Внешний Padding самой карточки обнуляем, чтобы шапка и подвал прилегали к краям
        Padding = Styling.Thickness.Zero;
        Spacing = 0;
        CornerRadius = 160;
    }

    public override (double Width, double Height) MeasureDesiredSize(double availableWidth, double availableHeight)
    {
        SyncStructure();
        return base.MeasureDesiredSize(availableWidth, availableHeight);
    }

    protected override void ArrangeChildren()
    {
        SyncStructure();
        base.ArrangeChildren();
    }

    private void SyncStructure()
    {
        var list = (System.Collections.IList)Children;
        list.Clear();

        bool hasHeader = !string.IsNullOrWhiteSpace(HeaderText);
        bool hasFooter = !string.IsNullOrWhiteSpace(FooterText);

        // 1. Шапка карточки
        if (hasHeader)
        {
            var headerRadii = (hasFooter || _bodyItems.Count > 0)
                ? CornerRadii.TopOnly(CornerRadius)
                : new CornerRadii(CornerRadius, CornerRadius, CornerRadius, CornerRadius);

            if (string.IsNullOrWhiteSpace(HeaderBadge))
            {
                Add(new SvgFramedTextBox
                {
                    LayoutHeight = LayoutSize.Auto,
                    Text = HeaderText!,
                    Color = HeaderTextColor,
                    FontSize = HeaderFontSize,
                    IsBold = true,
                    Fill = HeaderFill,
                    StrokeWidth = 0,
                    CustomRadii = headerRadii,
                    Padding = (240, 150)
                });
            }
            else
            {
                var headerContainer = new SvgCard
                {
                    LayoutHeight = LayoutSize.Auto,
                    Fill = HeaderFill,
                    StrokeWidth = 0,
                    Padding = (240, 140),
                    CustomRadii = headerRadii
                };

                var headerGrid = new SvgGrid
                {
                    LayoutHeight = LayoutSize.Auto,
                    Columns = ["1*", 950],
                    Rows = [LayoutSize.Auto],
                    ColumnSpacing = 120
                };

                headerGrid.Add(new SvgTextBlock
                {
                    GridColumn = 0,
                    LayoutHeight = LayoutSize.Auto,
                    Text = HeaderText!,
                    Color = HeaderTextColor,
                    FontSize = HeaderFontSize,
                    IsBold = true,
                    VerticalAlign = TextVerticalAlign.Center
                });

                headerGrid.Add(new SvgButton
                {
                    GridColumn = 1,
                    LayoutHeight = 360,
                    Text = HeaderBadge!,
                    Variant = ButtonVariant.Secondary,
                    AccentColor = HeaderTextColor,
                    FontSize = HeaderFontSize * 0.68,
                    Padding = (60, 10)
                });

                headerContainer.Add(headerGrid);
                Add(headerContainer);
            }
        }

        // 2. Тело карточки
        if (_bodyItems.Count > 0)
        {
            var bodyStack = new SvgVStack
            {
                LayoutHeight = LayoutSize.Auto,
                Padding = BodyPadding,
                Spacing = BodySpacing
            };
            foreach (var item in _bodyItems)
            {
                bodyStack.Add(item);
            }
            Add(bodyStack);
        }

        // 3. Подвал карточки
        if (hasFooter)
        {
            Add(new SvgFramedTextBox
            {
                LayoutHeight = LayoutSize.Auto,
                Text = FooterText!,
                Color = FooterTextColor,
                FontSize = FooterFontSize,
                Fill = FooterFill,
                Stroke = "Border",
                StrokeWidth = 0,
                CustomRadii = CornerRadii.BottomOnly(CornerRadius),
                Padding = (240, 120)
            });
        }
    }

}
