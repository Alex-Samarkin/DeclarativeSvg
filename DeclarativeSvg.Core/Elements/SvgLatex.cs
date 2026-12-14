using System;
using System.IO;
using System.Text;
using System.Xml.Linq;
using CSharpMath.Atom;
using CSharpMath.SkiaSharp;
using SkiaSharp;
using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Scene;

namespace DeclarativeSvg.Core.Elements;

public class SvgLatex : SvgElementBase
{
    public string LaTeX { get; set; } = string.Empty;
    public string Color { get; set; } = "TextPrimary";

    // Базовый размер шрифта формулы (если AutoFit = false)
    public double FontSize { get; set; } = 220;

    // Автоматически масштабировать формулу под размер прямоугольника
    public bool AutoFit { get; set; } = true;

    public TextHorizontalAlign HorizontalAlign { get; set; } = TextHorizontalAlign.Center;
    public TextVerticalAlign VerticalAlign { get; set; } = TextVerticalAlign.Center;

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible || string.IsNullOrWhiteSpace(LaTeX) || ContentWidth <= 0 || ContentHeight <= 0)
            return null;

        string resolvedHex = context.ResolveColor(Color);
        var skColor = SKColor.TryParse(resolvedHex, out var parsed) ? parsed : SKColors.Black;

        var painter = new MathPainter
        {
            LaTeX = LaTeX,
            FontSize = (float)FontSize,
            TextColor = skColor,
            LineStyle = LineStyle.Display
        };

        var measure = painter.Measure();
        if (measure.Width <= 0 || measure.Height <= 0) return null;

        // Определяем масштаб: либо подгоняем под ContentWidth/Height, либо берем 1:1 от FontSize
        float scale = 1.0f;
        if (AutoFit)
        {
            float scaleX = (float)ContentWidth / measure.Width;
            float scaleY = (float)ContentHeight / measure.Height;
            scale = Math.Min(scaleX, scaleY);
        }

        double finalWidth = measure.Width * scale;
        double finalHeight = measure.Height * scale;

        double offsetX = HorizontalAlign switch
        {
            TextHorizontalAlign.Center => X + Padding.Left + (ContentWidth - finalWidth) / 2.0,
            TextHorizontalAlign.Right => X + Padding.Left + (ContentWidth - finalWidth),
            _ => X + Padding.Left
        };

        double offsetY = VerticalAlign switch
        {
            TextVerticalAlign.Center => Y + Padding.Top + (ContentHeight - finalHeight) / 2.0,
            TextVerticalAlign.Bottom => Y + Padding.Top + (ContentHeight - finalHeight),
            _ => Y + Padding.Top
        };

        // Генерируем чистый векторный SVG через SKSvgCanvas
        using var stream = new MemoryStream();
        var bounds = SKRect.Create(0, 0, measure.Width + 4, measure.Height + 4);
        using (var svgCanvas = SKSvgCanvas.Create(bounds, stream))
        {
            // Сдвигаем на -measure.Left и -measure.Top, чтобы верхний левый угол формулы попал ровно в (0,0)
            painter.Draw(svgCanvas, -measure.Left, -measure.Top);
        }

        string rawSvg = Encoding.UTF8.GetString(stream.ToArray());
        var parsedDoc = XDocument.Parse(rawSvg);
        if (parsedDoc.Root is null) return null;

        var ns = SvgBuildContext.Ns;
        var container = new XElement(ns + "g",
            new XAttribute("transform", $"translate({Fmt(offsetX)}, {Fmt(offsetY)}) scale({Fmt(scale)})")
        );

        // Переносим сгенерированные векторные элементы в нашу сцену с правильным пространством имен
        foreach (var child in parsedDoc.Root.Elements())
        {
            container.Add(NormalizeNamespace(child, ns));
        }

        ApplyCommonAttributes(container);
        return container;
    }

    private static XElement NormalizeNamespace(XElement source, XNamespace targetNs)
    {
        var copy = new XElement(targetNs + source.Name.LocalName, source.Attributes());
        foreach (var node in source.Nodes())
        {
            if (node is XElement el)
                copy.Add(NormalizeNamespace(el, targetNs));
            else
                copy.Add(node);
        }
        return copy;
    }
}
