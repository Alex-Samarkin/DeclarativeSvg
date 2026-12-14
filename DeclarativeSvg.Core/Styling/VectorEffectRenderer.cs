using System;
using System.Globalization;
using System.Xml.Linq;
using DeclarativeSvg.Core.Scene;

namespace DeclarativeSvg.Core.Styling;

internal static class VectorEffectRenderer
{
    // Оборачивает основной элемент и его векторные слои тени/свечения в единую группу <g>
    public static XElement WrapWithBoxEffect(
        XElement mainElement,
        VectorEffect? effect,
        SvgBuildContext context,
        double x, double y, double width, double height, double cornerRadius,
        string? elementId)
    {
        if (effect is null || effect.Type == VectorEffectType.None || effect.Layers <= 0 || effect.MaxOpacity <= 0)
        {
            return mainElement;
        }

        var ns = SvgBuildContext.Ns;
        var wrapper = new XElement(ns + "g");
        if (!string.IsNullOrWhiteSpace(elementId))
        {
            mainElement.SetAttributeValue("id", null);
            wrapper.SetAttributeValue("id", elementId);
        }

        string baseHex = StripAlpha(context.ResolveColor(effect.Color));
        int count = Math.Clamp(effect.Layers, 1, 20);

        // Рисуем от самого дальнего (широкого и прозрачного) слоя к ближнему
        for (int i = count; i >= 1; i--)
        {
            double t = (double)i / count; // от 1.0 (край) до 1/count (вплотную к фигуре)
            double expand = effect.Spread * t;
            double dx = effect.Type == VectorEffectType.Shadow ? effect.OffsetX * t : 0;
            double dy = effect.Type == VectorEffectType.Shadow ? effect.OffsetY * t : 0;

            // Квадратичное затухание прозрачности для мягкого визуального перехода
            double falloff = Math.Pow(1.0 - (t - 1.0 / count), 1.6);
            double alpha = Math.Clamp(effect.MaxOpacity * falloff / Math.Sqrt(count), 0.005, 1.0);

            var layer = new XElement(ns + "rect",
                new XAttribute("x", Fmt(x - expand + dx)),
                new XAttribute("y", Fmt(y - expand + dy)),
                new XAttribute("width", Fmt(width + expand * 2)),
                new XAttribute("height", Fmt(height + expand * 2)),
                new XAttribute("fill", baseHex),
                new XAttribute("fill-opacity", Fmt(alpha))
            );

            if (cornerRadius > 0 || expand > 0)
            {
                double r = cornerRadius > 0 ? cornerRadius + expand : expand * 0.5;
                layer.SetAttributeValue("rx", Fmt(r));
                layer.SetAttributeValue("ry", Fmt(r));
            }

            wrapper.Add(layer);
        }

        wrapper.Add(mainElement);
        return wrapper;
    }

    public static XElement WrapWithEllipseEffect(
        XElement mainElement,
        VectorEffect? effect,
        SvgBuildContext context,
        double cx, double cy, double rx, double ry,
        string? elementId)
    {
        if (effect is null || effect.Type == VectorEffectType.None || effect.Layers <= 0 || effect.MaxOpacity <= 0)
        {
            return mainElement;
        }

        var ns = SvgBuildContext.Ns;
        var wrapper = new XElement(ns + "g");
        if (!string.IsNullOrWhiteSpace(elementId))
        {
            mainElement.SetAttributeValue("id", null);
            wrapper.SetAttributeValue("id", elementId);
        }

        string baseHex = StripAlpha(context.ResolveColor(effect.Color));
        int count = Math.Clamp(effect.Layers, 1, 20);

        for (int i = count; i >= 1; i--)
        {
            double t = (double)i / count;
            double expand = effect.Spread * t;
            double dx = effect.Type == VectorEffectType.Shadow ? effect.OffsetX * t : 0;
            double dy = effect.Type == VectorEffectType.Shadow ? effect.OffsetY * t : 0;

            double falloff = Math.Pow(1.0 - (t - 1.0 / count), 1.6);
            double alpha = Math.Clamp(effect.MaxOpacity * falloff / Math.Sqrt(count), 0.005, 1.0);

            var layer = new XElement(ns + "ellipse",
                new XAttribute("cx", Fmt(cx + dx)),
                new XAttribute("cy", Fmt(cy + dy)),
                new XAttribute("rx", Fmt(rx + expand)),
                new XAttribute("ry", Fmt(ry + expand)),
                new XAttribute("fill", baseHex),
                new XAttribute("fill-opacity", Fmt(alpha))
            );

            wrapper.Add(layer);
        }

        wrapper.Add(mainElement);
        return wrapper;
    }

    public static XElement WrapWithLineEffect(
        XElement mainElement,
        VectorEffect? effect,
        SvgBuildContext context,
        double x1, double y1, double x2, double y2, double baseStrokeWidth, bool roundCaps,
        string? elementId)
    {
        if (effect is null || effect.Type == VectorEffectType.None || effect.Layers <= 0 || effect.MaxOpacity <= 0)
        {
            return mainElement;
        }

        var ns = SvgBuildContext.Ns;
        var wrapper = new XElement(ns + "g");
        if (!string.IsNullOrWhiteSpace(elementId))
        {
            mainElement.SetAttributeValue("id", null);
            wrapper.SetAttributeValue("id", elementId);
        }

        string baseHex = StripAlpha(context.ResolveColor(effect.Color));
        int count = Math.Clamp(effect.Layers, 1, 20);

        for (int i = count; i >= 1; i--)
        {
            double t = (double)i / count;
            double expand = effect.Spread * t;
            double dx = effect.Type == VectorEffectType.Shadow ? effect.OffsetX * t : 0;
            double dy = effect.Type == VectorEffectType.Shadow ? effect.OffsetY * t : 0;

            double falloff = Math.Pow(1.0 - (t - 1.0 / count), 1.6);
            double alpha = Math.Clamp(effect.MaxOpacity * falloff / Math.Sqrt(count), 0.005, 1.0);

            var layer = new XElement(ns + "line",
                new XAttribute("x1", Fmt(x1 + dx)),
                new XAttribute("y1", Fmt(y1 + dy)),
                new XAttribute("x2", Fmt(x2 + dx)),
                new XAttribute("y2", Fmt(y2 + dy)),
                new XAttribute("stroke", baseHex),
                new XAttribute("stroke-opacity", Fmt(alpha)),
                new XAttribute("stroke-width", Fmt(baseStrokeWidth + expand * 2))
            );

            if (roundCaps)
            {
                layer.SetAttributeValue("stroke-linecap", "round");
            }

            wrapper.Add(layer);
        }

        wrapper.Add(mainElement);
        return wrapper;
    }

    private static string StripAlpha(string hex)
    {
        if (hex.StartsWith('#') && hex.Length == 9)
        {
            return hex[..7];
        }
        return hex;
    }

    private static string Fmt(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);
}
