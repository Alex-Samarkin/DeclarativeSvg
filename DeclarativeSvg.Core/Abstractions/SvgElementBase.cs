using System;
using System.Globalization;
using System.Xml.Linq;
using DeclarativeSvg.Core.Scene;
using DeclarativeSvg.Core.Styling;

namespace DeclarativeSvg.Core.Abstractions;

using DeclarativeSvg.Core.Layout;

public abstract class SvgElementBase : ISvgElement
{
    public string? Id { get; init; }

    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }

    public double CornerRadius { get; set; } =  0;
 
    public Thickness Margin { get; set; } = Thickness.Zero;
    public Thickness Padding { get; set; } = Thickness.Zero;

    public int ZIndex { get; set; } = 0;
    public bool Visible { get; set; } = true;

    // Внутренняя рабочая область в локальных координатах элемента (с учетом Padding)
    protected double ContentX => Padding.Left;
    protected double ContentY => Padding.Top;
    protected double ContentWidth => Math.Max(0, Width - Padding.Horizontal);
    protected double ContentHeight => Math.Max(0, Height - Padding.Vertical);

    public abstract XElement? BuildSvg(SvgBuildContext context);

    public VectorEffect? Effect { get; set; }

    public LayoutSize LayoutWidth { get; set; } = LayoutSize.Stretch;
    public LayoutSize LayoutHeight { get; set; } = LayoutSize.Stretch;
    public int GridRow { get; set; } = 0;
    public int GridColumn { get; set; } = 0;
    public int GridRowSpan { get; set; } = 1;
    public int GridColumnSpan { get; set; } = 1;

    public virtual (double Width, double Height) MeasureDesiredSize(double availableWidth, double availableHeight)
    {
        double w = LayoutWidth.IsFixed ? LayoutWidth.Value : Width;
        double h = LayoutHeight.IsFixed ? LayoutHeight.Value : Height;
        return (Math.Max(0, w), Math.Max(0, h));
    }

    public virtual void ArrangeLayout()
    {
        // Для листовых примитивов раскладка не требуется
    }



    protected void ApplyCommonAttributes(XElement element)
    {
        if (!string.IsNullOrWhiteSpace(Id))
        {
            element.SetAttributeValue("id", Id);
        }
    }

    protected static string Fmt(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);
}
