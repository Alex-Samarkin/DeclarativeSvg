using System;
using System.Collections.Generic;
using System.Xml.Linq;
using SkiaSharp;
using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Scene;

namespace DeclarativeSvg.Core.Elements;

public enum TextHorizontalAlign { Left, Center, Right }
public enum TextVerticalAlign { Top, Center, Bottom }

public class SvgTextBlock : SvgElementBase
{
    public string Text { get; set; } = string.Empty;
    public string Color { get; set; } = "TextPrimary";
    public string FontFamily { get; set; } = "Segoe UI";
    public double FontSize { get; set; } = 160;
    public bool IsBold { get; set; } = false;
    public double LineHeight { get; set; } = 1.25;

    public TextHorizontalAlign HorizontalAlign { get; set; } = TextHorizontalAlign.Left;
    public TextVerticalAlign VerticalAlign { get; set; } = TextVerticalAlign.Top;
    public bool ClipToBounds { get; set; } = true;

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible || string.IsNullOrEmpty(Text) || ContentWidth <= 0) return null;

        var lines = WrapText(Text, ContentWidth);
        if (lines.Count == 0) return null;

        var ns = SvgBuildContext.Ns;
        double lineStep = FontSize * LineHeight;
        double totalTextHeight = lines.Count * lineStep;

        string textAnchor = HorizontalAlign switch
        {
            TextHorizontalAlign.Center => "middle",
            TextHorizontalAlign.Right => "end",
            _ => "start"
        };

        double anchorX = HorizontalAlign switch
        {
            TextHorizontalAlign.Center => X + Padding.Left + ContentWidth / 2.0,
            TextHorizontalAlign.Right => X + Padding.Left + ContentWidth,
            _ => X + Padding.Left
        };

        double startY = VerticalAlign switch
        {
            TextVerticalAlign.Center when ContentHeight > 0 =>
                Y + Padding.Top + (ContentHeight - totalTextHeight) / 2.0 + FontSize * 0.82,
            TextVerticalAlign.Bottom when ContentHeight > 0 =>
                Y + Padding.Top + (ContentHeight - totalTextHeight) + FontSize * 0.82,
            _ => Y + Padding.Top + FontSize * 0.85
        };

        var textEl = new XElement(ns + "text",
            new XAttribute("x", Fmt(anchorX)),
            new XAttribute("y", Fmt(startY)),
            new XAttribute("fill", context.ResolveColor(Color)),
            new XAttribute("font-family", $"{FontFamily}, sans-serif"),
            new XAttribute("font-size", Fmt(FontSize)),
            new XAttribute("text-anchor", textAnchor)
        );

        if (IsBold)
        {
            textEl.SetAttributeValue("font-weight", "bold");
        }

        for (int i = 0; i < lines.Count; i++)
        {
            var tspan = new XElement(ns + "tspan",
                new XAttribute("x", Fmt(anchorX)),
                lines[i]
            );

            if (i > 0)
            {
                tspan.SetAttributeValue("dy", Fmt(lineStep));
            }

            textEl.Add(tspan);
        }

        ApplyCommonAttributes(textEl);

        if (ClipToBounds && ContentHeight > 0)
        {
            string clipId = $"textClip_{Guid.NewGuid():N}";
            context.RegisterDef(clipId, new XElement(ns + "clipPath",
                new XAttribute("id", clipId),
                new XElement(ns + "rect",
                    new XAttribute("x", Fmt(X + Padding.Left)),
                    new XAttribute("y", Fmt(Y + Padding.Top)),
                    new XAttribute("width", Fmt(ContentWidth)),
                    new XAttribute("height", Fmt(ContentHeight))
                )
            ));

            return new XElement(ns + "g",
                new XAttribute("clip-path", $"url(#{clipId})"),
                textEl
            );
        }

        return textEl;
    }

    private List<string> WrapText(string rawText, double maxWidth)
    {
        var result = new List<string>();
        using var typeface = SKTypeface.FromFamilyName(
            FontFamily,
            IsBold ? SKFontStyle.Bold : SKFontStyle.Normal);
        using var font = new SKFont(typeface, (float)FontSize);

        var paragraphs = rawText.Replace("\r\n", "\n").Split('\n');

        foreach (var paragraph in paragraphs)
        {
            if (string.IsNullOrEmpty(paragraph))
            {
                result.Add(string.Empty);
                continue;
            }

            var words = paragraph.Split(' ');
            string currentLine = string.Empty;

            foreach (var word in words)
            {
                string candidate = string.IsNullOrEmpty(currentLine) ? word : $"{currentLine} {word}";
                float width = font.MeasureText(candidate);

                if (width <= maxWidth || string.IsNullOrEmpty(currentLine))
                {
                    currentLine = candidate;
                }
                else
                {
                    result.Add(currentLine);
                    currentLine = word;
                }
            }

            if (!string.IsNullOrEmpty(currentLine))
            {
                result.Add(currentLine);
            }
        }

        return result;
    }

    public override (double Width, double Height) MeasureDesiredSize(double availableWidth, double availableHeight)
    {
        if (string.IsNullOrEmpty(Text))
            return (Padding.Horizontal, Padding.Vertical);

        using var typeface = SKTypeface.FromFamilyName(
            FontFamily,
            IsBold ? SKFontStyle.Bold : SKFontStyle.Normal);
        using var font = new SKFont(typeface, (float)FontSize);

        double maxContentW = LayoutWidth.IsFixed
            ? Math.Max(0, LayoutWidth.Value - Padding.Horizontal)
            : Math.Max(0, availableWidth - Padding.Horizontal);

        // Если ширина не ограничена (например, горизонтальный поток) — считаем ширину самой длинной строки
        if (double.IsInfinity(maxContentW) || maxContentW <= 0)
        {
            var rawLines = Text.Replace("\r\n", "\n").Split('\n');
            double widest = 0;
            foreach (var l in rawLines)
            {
                widest = Math.Max(widest, font.MeasureText(l));
            }
            double totalH = rawLines.Length * FontSize * LineHeight;
            return (widest + Padding.Horizontal, totalH + Padding.Vertical);
        }

        var wrappedLines = WrapText(Text, maxContentW);
        double measuredW = 0;
        foreach (var l in wrappedLines)
        {
            measuredW = Math.Max(measuredW, font.MeasureText(l));
        }

        double height = Math.Max(1, wrappedLines.Count) * FontSize * LineHeight;
        return (Math.Min(maxContentW, measuredW) + Padding.Horizontal, height + Padding.Vertical);
    }

}
