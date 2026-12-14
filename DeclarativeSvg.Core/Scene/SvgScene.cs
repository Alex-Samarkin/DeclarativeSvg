using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Styling;

namespace DeclarativeSvg.Core.Scene;

public class SvgScene
{
    private readonly List<ISvgElement> _elements = new();
    private readonly Dictionary<string, ISvgElement> _byId = new();

    public int Width { get; set; } = 16000;
    public int Height { get; set; } = 9000;
    public ColorPalette Palette { get; set; } = new();

    public TypographyTheme Typography { get; set; } = TypographyTheme.GetPreset("ModernUI");

    public void Add(ISvgElement element)
    {
        _elements.Add(element);
        if (!string.IsNullOrWhiteSpace(element.Id))
        {
            _byId[element.Id] = element;
        }
    }

    public ISvgElement? FindById(string id) => _byId.GetValueOrDefault(id);

    public void Clear()
    {
        _elements.Clear();
        _byId.Clear();
    }

    public string DrawAll()
    {
        var context = new SvgBuildContext(Palette);
        var ns = SvgBuildContext.Ns;

        // Маска обрезки по краям холста 16000x9000
        context.RegisterDef("canvasClip", new XElement(ns + "clipPath",
            new XAttribute("id", "canvasClip"),
            new XElement(ns + "rect",
                new XAttribute("x", 0),
                new XAttribute("y", 0),
                new XAttribute("width", Width),
                new XAttribute("height", Height)
            )
        ));

        var contentGroup = new XElement(ns + "g",
            new XAttribute("clip-path", "url(#canvasClip)"),
            // Первый элемент: холст с фоновым цветом из палитры
            new XElement(ns + "rect",
                new XAttribute("x", 0),
                new XAttribute("y", 0),
                new XAttribute("width", Width),
                new XAttribute("height", Height),
                new XAttribute("fill", Palette.CanvasBackground)
            )
        );


        // Перед циклом foreach (var element in _elements...):
        foreach (var element in _elements.Where(e => e.Visible))
        {
            element.ArrangeLayout();
        }

        foreach (var element in _elements.Where(e => e.Visible))
        {
            element.ArrangeLayout();
            RegisterElementBoundsRecursive(element, 0, 0, context);
        }

        // Отрисовка по ZIndex (при равном Z — в порядке поступления)
        foreach (var element in _elements.Where(e => e.Visible).OrderBy(e => e.ZIndex))
        {
            var node = element.BuildSvg(context);
            if (node is not null)
            {
                contentGroup.Add(node);
            }
        }

        var svg = new XElement(ns + "svg",
            new XAttribute("width", Width),
            new XAttribute("height", Height),
            new XAttribute("viewBox", $"0 0 {Width} {Height}"),
            new XElement(ns + "defs", context.GetDefs()),
            contentGroup
        );

        return svg.ToString();
    }

    private static void RegisterElementBoundsRecursive(ISvgElement element, double parentOffsetX, double parentOffsetY, SvgBuildContext context)
    {
        if (!element.Visible) return;

        double absX = parentOffsetX + element.X;
        double absY = parentOffsetY + element.Y;

        if (!string.IsNullOrWhiteSpace(element.Id))
        {
            context.RegisterBounds(element.Id, absX, absY, element.Width, element.Height);
        }

        if (element is SvgGroup group)
        {
            double innerOffsetX = absX + group.Padding.Left;
            double innerOffsetY = absY + group.Padding.Top;
            foreach (var child in group.Children)
            {
                RegisterElementBoundsRecursive(child, innerOffsetX, innerOffsetY, context);
            }
        }
    }

}
