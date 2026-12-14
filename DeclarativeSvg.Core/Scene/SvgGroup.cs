using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DeclarativeSvg.Core.Abstractions;

namespace DeclarativeSvg.Core.Scene;

public class SvgGroup : SvgElementBase
{
    private readonly List<ISvgElement> _children = new();
    public IReadOnlyList<ISvgElement> Children => _children;

    public void Add(ISvgElement element) => _children.Add(element);

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible) return null;

        // Смещаем группу на её (X, Y) + внутренний отступ Padding
        double finalX = X + Padding.Left;
        double finalY = Y + Padding.Top;

        var group = new XElement(SvgBuildContext.Ns + "g",
            new XAttribute("transform", $"translate({Fmt(finalX)}, {Fmt(finalY)})")
        );
        ApplyCommonAttributes(group);

        foreach (var child in _children.Where(c => c.Visible).OrderBy(c => c.ZIndex))
        {
            var node = child.BuildSvg(context);
            if (node is not null)
            {
                group.Add(node);
            }
        }

        return group;
    }
}
