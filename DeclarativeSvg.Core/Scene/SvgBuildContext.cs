using System.Collections.Generic;
using System.Xml.Linq;
using DeclarativeSvg.Core.Styling;

namespace DeclarativeSvg.Core.Scene;

public sealed class SvgBuildContext
{
    public static readonly XNamespace Ns = "http://" + "www.w3.org" + "/2000/svg";
    private readonly Dictionary<string, XElement> _defs = new();

    public ColorPalette Palette { get; }

    public SvgBuildContext(ColorPalette palette)
    {
        Palette = palette;
    }

    public void RegisterDef(string id, XElement defElement)
    {
        _defs.TryAdd(id, defElement);
    }

    public IEnumerable<XElement> GetDefs() => _defs.Values;

    // Удобный шорткат для элементов
    public string ResolveColor(string colorOrToken) => Palette.Resolve(colorOrToken);

    private readonly Dictionary<string, (double X, double Y, double Width, double Height)> _absoluteBounds = new();

    public void RegisterBounds(string id, double x, double y, double width, double height)
    {
        if (!string.IsNullOrWhiteSpace(id))
            _absoluteBounds[id] = (x, y, width, height);
    }

    public bool TryGetBounds(string id, out (double X, double Y, double Width, double Height) bounds)
        => _absoluteBounds.TryGetValue(id, out bounds);

}
