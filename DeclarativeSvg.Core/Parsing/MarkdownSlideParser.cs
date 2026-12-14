using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Components;
using DeclarativeSvg.Core.Elements;
using DeclarativeSvg.Core.Layout;
using DeclarativeSvg.Core.Scene;
using DeclarativeSvg.Core.Styling;

namespace DeclarativeSvg.Core.Parsing;

public sealed partial class MarkdownSlideParser
{
    [GeneratedRegex(@"^(#{1,8})\s+(.+?)(?:\s*\{(.+)\})?$")]
    private static partial Regex HeadingRegex();

    [GeneratedRegex(@"^:::\s*([A-Za-z0-9_]+)(?:\((.*)\))?\s*$")]
    private static partial Regex DirectiveOpenRegex();

    [GeneratedRegex(@"^->\s*Connector\((.*)\)\s*$", RegexOptions.IgnoreCase)]
    private static partial Regex ConnectorRegex();

    [GeneratedRegex(@"^-\s*\[(x|X| )\]\s+(.+?)(?:\s*\{(.+)\})?$")]
    private static partial Regex CheckBoxRegex();

    [GeneratedRegex(@"^-\s*\((x|X| )\)\s+(.+?)(?:\s*\{(.+)\})?$")]
    private static partial Regex RadioRegex();

    [GeneratedRegex(@"^>\s*\[!([A-Za-z]+)\]\s*(.*)$")]
    private static partial Regex CalloutHeaderRegex();

    public SvgScene Parse(string markdown)
    {
        var scene = new SvgScene { Width = 16000, Height = 9000 };
        var warnings = new List<string>();

        if (string.IsNullOrWhiteSpace(markdown))
            return scene;

        markdown = Regex.Replace(markdown, @"<!--[\s\S]*?-->",
            m => new string('\n', m.Value.Count(c => c == '\n')));

        // var lines = markdown.Replace("\r\n", "\n").Split('\n');
        var lines = markdown.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

        int index = 0;

        SvgGroup rootContainer = ParseFrontmatter(lines, ref index, scene);
        scene.Add(rootContainer);

        var containerStack = new Stack<SvgGroup>();
        containerStack.Push(rootContainer);

        var pendingConnectors = new List<SvgConnector>();

        while (index < lines.Length)
        {
            string trimmed = lines[index].Trim();

            if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("//") || trimmed.StartsWith("%%"))
            {
                index++;
                continue;
            }

            if (trimmed == ":::")
            {
                if (containerStack.Count > 1)
                    containerStack.Pop();
                else
                    warnings.Add($"Строка {index + 1}: лишний закрывающий тег ':::'");
                index++;
                continue;
            }

            var openMatch = DirectiveOpenRegex().Match(trimmed);
            if (openMatch.Success)
            {
                string typeName = openMatch.Groups[1].Value;
                var props = PropertyBag.Parse(openMatch.Groups[2].Value);

                if (IsSelfClosingDirective(typeName))
                {
                    var leaf = CreateLeafDirective(typeName, props);
                    if (leaf is not null) AddToCurrentContainer(containerStack.Peek(), leaf);
                    index++;
                    continue;
                }

                var newContainer = CreateContainerDirective(typeName, props, warnings, index + 1);
                if (newContainer is not null)
                {
                    AddToCurrentContainer(containerStack.Peek(), newContainer);
                    containerStack.Push(newContainer);
                }
                index++;
                continue;
            }

            var connMatch = ConnectorRegex().Match(trimmed);
            if (connMatch.Success)
            {
                var props = PropertyBag.Parse(connMatch.Groups[1].Value);
                pendingConnectors.Add(CreateConnector(props));
                index++;
                continue;
            }

            var hMatch = HeadingRegex().Match(trimmed);
            if (hMatch.Success)
            {
                int level = hMatch.Groups[1].Value.Length;
                string text = hMatch.Groups[2].Value.Trim();
                var props = PropertyBag.Parse(hMatch.Groups[3].Value);
                AddToCurrentContainer(containerStack.Peek(), CreateHeading(level, text, props, scene.Typography));
                index++;
                continue;
            }

            if (trimmed.StartsWith("$$"))
            {
                var latexEl = ParseLatexBlock(lines, ref index);
                if (latexEl is not null) AddToCurrentContainer(containerStack.Peek(), latexEl);
                continue;
            }

            var calloutMatch = CalloutHeaderRegex().Match(trimmed);
            if (calloutMatch.Success)
            {
                var callout = ParseCalloutBlock(lines, ref index, calloutMatch);
                AddToCurrentContainer(containerStack.Peek(), callout);
                continue;
            }

            if (trimmed.StartsWith('|') && trimmed.EndsWith('|'))
            {
                var table = ParseTableBlock(lines, ref index);
                AddToCurrentContainer(containerStack.Peek(), table);
                continue;
            }

            if (containerStack.Peek() is SvgKpiPanel kpiPanel && trimmed.StartsWith("- KPI:", StringComparison.OrdinalIgnoreCase))
            {
                kpiPanel.AddCard(ParseKpiItem(trimmed[6..]));
                index++;
                continue;
            }

            if (containerStack.Peek() is SvgTimeline timeline && trimmed.StartsWith("- STEP:", StringComparison.OrdinalIgnoreCase))
            {
                timeline.Items.Add(ParseTimelineItem(trimmed[7..]));
                index++;
                continue;
            }

            var cbMatch = CheckBoxRegex().Match(trimmed);
            if (cbMatch.Success)
            {
                bool isChecked = cbMatch.Groups[1].Value.Equals("x", StringComparison.OrdinalIgnoreCase);
                var props = PropertyBag.Parse(cbMatch.Groups[3].Value);
                AddToCurrentContainer(containerStack.Peek(), CreateCheckBox(cbMatch.Groups[2].Value, isChecked, false, props));
                index++;
                continue;
            }

            var radioMatch = RadioRegex().Match(trimmed);
            if (radioMatch.Success)
            {
                bool isChecked = radioMatch.Groups[1].Value.Equals("x", StringComparison.OrdinalIgnoreCase);
                var props = PropertyBag.Parse(radioMatch.Groups[3].Value);
                AddToCurrentContainer(containerStack.Peek(), CreateCheckBox(radioMatch.Groups[2].Value, isChecked, true, props));
                index++;
                continue;
            }

            var paragraph = ParseParagraphBlock(lines, ref index, scene.Typography);
            if (paragraph is not null)
            {
                AddToCurrentContainer(containerStack.Peek(), paragraph);
            }
        }

        foreach (var conn in pendingConnectors)
        {
            scene.Add(conn);
        }

        if (warnings.Count > 0)
        {
            scene.Add(new SvgCallout
            {
                X = 600,
                Y = scene.Height - 1300,
                Width = scene.Width - 1200,
                Height = 900,
                Variant = CalloutVariant.Warning,
                Title = "Подсказка синтаксиса",
                Text = string.Join("\n", warnings.Take(3)),
                ZIndex = 100
            });
        }

        return scene;
    }
    private static SvgGroup ParseFrontmatter(string[] lines, ref int index, SvgScene scene)
    {
        var rootProps = new PropertyBag();
        string rootLayoutSpec = "VStack(padding=600, spacing=400)";

        if (index < lines.Length && lines[index].Trim() == "---")
        {
            index++;
            bool inPalette = false;

            while (index < lines.Length)
            {
                string line = lines[index];
                string trimmed = line.Trim();
                index++;

                if (trimmed == "---") break;
                if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith('#') || trimmed.StartsWith("//") || trimmed.StartsWith("%%"))
                    continue;

                if (trimmed.Equals("palette:", StringComparison.OrdinalIgnoreCase))
                {
                    inPalette = true;
                    continue;
                }

                if (inPalette && !char.IsWhiteSpace(line[0]))
                {
                    inPalette = false;
                }

                int colonIdx = trimmed.IndexOf(':');
                if (colonIdx <= 0) continue;

                string key = trimmed[..colonIdx].Trim();
                string val = trimmed[(colonIdx + 1)..].Trim().Trim('"', '\'');

                if (inPalette)
                    scene.Palette.Set(key, val);
                else if (key.Equals("theme", StringComparison.OrdinalIgnoreCase))
                    scene.Palette = PalettePresets.Create(val);
                else if (key.Equals("typography", StringComparison.OrdinalIgnoreCase))
                    scene.Typography = TypographyTheme.GetPreset(val);
                else if (key.Equals("width", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out int w))
                    scene.Width = w;
                else if (key.Equals("height", StringComparison.OrdinalIgnoreCase) && int.TryParse(val, out int h))
                    scene.Height = h;
                else if (key.Equals("background", StringComparison.OrdinalIgnoreCase))
                    scene.Palette.CanvasBackground = val;
                else if (key.Equals("layout", StringComparison.OrdinalIgnoreCase))
                    rootLayoutSpec = val;
            }
        }

        var m = Regex.Match(rootLayoutSpec, @"^([A-Za-z0-9_]+)(?:\((.*)\))?$");
        string rootType = m.Success ? m.Groups[1].Value : "VStack";
        var props = m.Success ? PropertyBag.Parse(m.Groups[2].Value) : rootProps;

        var root = CreateContainerDirective(rootType, props, [], 0) ?? new SvgVStack { Padding = 600, Spacing = 400 };
        root.X = 0;
        root.Y = 0;
        root.Width = scene.Width;
        root.Height = scene.Height;
        return root;
    }

    private static void AddToCurrentContainer(SvgGroup container, ISvgElement child)
    {
        if (container is SvgSectionCard sectionCard)
            sectionCard.AddBody(child);
        else
            container.Add(child);
    }

    private static bool IsSelfClosingDirective(string typeName) =>
        typeName.Equals("Button", StringComparison.OrdinalIgnoreCase) ||
        typeName.Equals("Box", StringComparison.OrdinalIgnoreCase) ||
        typeName.Equals("Ellipse", StringComparison.OrdinalIgnoreCase);

    private static ISvgElement? CreateLeafDirective(string typeName, PropertyBag p)
    {
        if (typeName.Equals("Button", StringComparison.OrdinalIgnoreCase))
        {
            var btn = new SvgButton
            {
                Text = p.GetString("text", "Кнопка")!,
                LeadingSymbol = p.GetString("icon"),
                Variant = p.GetEnum("variant", ButtonVariant.Primary),
                AccentColor = p.GetString("accent", "Primary2")!,
                FontSize = p.GetDouble("fontSize", 170),
                LayoutHeight = p.GetLayoutSize("height", LayoutSize.Auto),
                LayoutWidth = p.GetLayoutSize("width", LayoutSize.Auto)
            };
            ApplyCommonProps(btn, p);
            return btn;
        }

        if (typeName.Equals("Box", StringComparison.OrdinalIgnoreCase))
        {
            var box = new SvgBox
            {
                Fill = p.GetString("fill", "Surface")!,
                Stroke = p.GetString("stroke", "Border")!,
                StrokeWidth = p.GetDouble("strokeWidth", 20),
                CornerRadius = p.GetDouble("radius", 120)
            };
            ApplyCommonProps(box, p);
            return box;
        }

        if (typeName.Equals("Ellipse", StringComparison.OrdinalIgnoreCase))
        {
            var el = new SvgEllipse
            {
                Fill = p.GetString("fill", "Primary2")!,
                Stroke = p.GetString("stroke", "none")!,
                StrokeWidth = p.GetDouble("strokeWidth", 0)
            };
            ApplyCommonProps(el, p);
            return el;
        }

        return null;
    }

    private static SvgGroup? CreateContainerDirective(string typeName, PropertyBag p, List<string> warnings, int lineNum)
    {
        SvgGroup? group = typeName.ToLowerInvariant() switch
        {
            "vstack" => new SvgVStack
            {
                Spacing = p.GetDouble("spacing", 240),
                ItemHorizontalAlign = p.GetEnum("align", HorizontalAlignment.Stretch)
            },
            "hstack" => new SvgHStack
            {
                Spacing = p.GetDouble("spacing", 240),
                ItemVerticalAlign = p.GetEnum("align", VerticalAlignment.Stretch)
            },
            "grid" => new SvgGrid
            {
                Columns = p.GetLayoutSizeList("cols"),
                Rows = p.GetLayoutSizeList("rows"),
                ColumnSpacing = p.GetDouble("colSpacing", p.GetDouble("spacing", 300)),
                RowSpacing = p.GetDouble("rowSpacing", p.GetDouble("spacing", 300))
            },
            "uniformgrid" => new SvgUniformGrid
            {
                Columns = p.GetNullableInt("cols"),
                Rows = p.GetNullableInt("rows"),
                Orientation = p.GetEnum("orientation", FlowOrientation.Horizontal),
                ColumnSpacing = p.GetDouble("colSpacing", p.GetDouble("spacing", 220)),
                RowSpacing = p.GetDouble("rowSpacing", p.GetDouble("spacing", 220)),
                FixedCellWidth = p.GetNullableDouble("cellWidth"),
                FixedCellHeight = p.GetNullableDouble("cellHeight")
            },
            "wrapflow" => new SvgWrapFlow
            {
                Orientation = p.GetEnum("orientation", FlowOrientation.Horizontal),
                HorizontalSpacing = p.GetDouble("hSpacing", p.GetDouble("spacing", 180)),
                VerticalSpacing = p.GetDouble("vSpacing", p.GetDouble("spacing", 180)),
                ItemHeight = p.GetNullableDouble("itemHeight"),
                ItemWidth = p.GetNullableDouble("itemWidth")
            },
            "card" => new SvgCard
            {
                Fill = p.GetString("fill", "Surface")!,
                Stroke = p.GetString("stroke", "Border")!,
                StrokeWidth = p.GetDouble("strokeWidth", 20),
                Spacing = p.GetDouble("spacing", 160),
                CornerRadius = p.GetDouble("radius", 160)
            },
            "sectioncard" => new SvgSectionCard
            {
                HeaderText = p.GetString("header"),
                HeaderBadge = p.GetString("badge"),
                HeaderFill = p.GetString("headerFill", p.GetString("accent", "Primary1")!)!,
                FooterText = p.GetString("footer"),
                Fill = p.GetString("fill", "Surface")!,
                Stroke = p.GetString("stroke", "Border")!,
                BodySpacing = p.GetDouble("spacing", 150)
            },
            "kpipanel" => new SvgKpiPanel
            {
                Orientation = p.GetEnum("orientation", FlowOrientation.Horizontal),
                Spacing = p.GetDouble("spacing", 320)
            },
            "timeline" => new SvgTimeline
            {
                Orientation = p.GetEnum("orientation", FlowOrientation.Vertical),
                ItemSpacing = p.GetDouble("spacing", 240)
            },
            _ => null
        };

        if (group is null)
        {
            warnings.Add($"Строка {lineNum}: неизвестный контейнер '{typeName}'");
            return null;
        }

        ApplyCommonProps(group, p);
        return group;
    }
    private static void ApplyCommonProps(SvgElementBase el, PropertyBag p)
    {
        if (p.Has("id"))
        {
            typeof(SvgElementBase).GetProperty(nameof(SvgElementBase.Id))?.SetValue(el, p.GetString("id"));
        }

        if (p.Has("x")) el.X = p.GetDouble("x");
        if (p.Has("y")) el.Y = p.GetDouble("y");
        if (p.Has("width")) el.LayoutWidth = p.GetLayoutSize("width", el.LayoutWidth);
        if (p.Has("height")) el.LayoutHeight = p.GetLayoutSize("height", el.LayoutHeight);
        if (p.Has("padding")) el.Padding = p.GetThickness("padding", el.Padding);
        if (p.Has("margin")) el.Margin = p.GetThickness("margin", el.Margin);
        if (p.Has("radius")) el.CornerRadius = p.GetDouble("radius", el.CornerRadius);
        if (p.Has("z")) el.ZIndex = p.GetInt("z", el.ZIndex);

        el.GridRow = p.GetInt("row", el.GridRow);
        el.GridColumn = p.GetInt("col", el.GridColumn);
        el.GridRowSpan = p.GetInt("rowSpan", el.GridRowSpan);
        el.GridColumnSpan = p.GetInt("colSpan", el.GridColumnSpan);

        var eff = p.GetVectorEffect();
        if (eff is not null) el.Effect = eff;
    }

    private static SvgHeading CreateHeading(int level, string text, PropertyBag p, TypographyTheme typo)
    {
        var h = new SvgHeading
        {
            Level = level,
            Text = text,
            FontFamily = p.GetString("font", typo.HeadingFont)!,
            Color = p.GetString("color", "TextPrimary")!,
            AccentColor = p.GetString("accent", "Primary2")!,
            ShowUnderline = p.GetBool("underline", level == 1),
            ShowAccentBar = p.GetBool("bar", false),
            HorizontalAlign = p.GetEnum("align", TextHorizontalAlign.Left),
            LayoutHeight = p.GetLayoutSize("height", LayoutSize.Auto)
        };
        ApplyCommonProps(h, p);
        return h;
    }

    private static SvgCheckBox CreateCheckBox(string label, bool isChecked, bool isRadio, PropertyBag p)
    {
        var cb = new SvgCheckBox
        {
            Label = label,
            IsChecked = isChecked,
            IsRadio = isRadio,
            AccentColor = p.GetString("accent", "Primary2")!,
            FontSize = p.GetDouble("fontSize", 175),
            LayoutHeight = p.GetLayoutSize("height", LayoutSize.Auto)
        };
        ApplyCommonProps(cb, p);
        return cb;
    }

    private static SvgConnector CreateConnector(PropertyBag p)
    {
        var conn = new SvgConnector
        {
            FromId = p.GetString("from", string.Empty)!,
            ToId = p.GetString("to", string.Empty)!,
            FromSide = p.GetEnum("fromSide", AnchorSide.Auto),
            ToSide = p.GetEnum("toSide", AnchorSide.Auto),
            Stroke = p.GetString("color", p.GetString("stroke", "Primary2")!)!,
            StrokeWidth = p.GetDouble("strokeWidth", 26),
            StrokeDashArray = p.GetString("style", "")!.Equals("dashed", StringComparison.OrdinalIgnoreCase) ? "90,60" : p.GetString("dash"),
            StartArrow = p.GetBool("startArrow", false),
            EndArrow = p.GetBool("endArrow", true),
            Label = p.GetString("label")
        };
        ApplyCommonProps(conn, p);
        return conn;
    }

    private static SvgLatex? ParseLatexBlock(string[] lines, ref int index)
    {
        string first = lines[index].Trim();
        var formulaLines = new List<string>();
        PropertyBag props = new();

        if (first.Length > 4 && first[2..].Contains("$$"))
        {
            int endIdx = first.IndexOf("$$", 2, StringComparison.Ordinal);
            formulaLines.Add(first[2..endIdx].Trim());
            string tail = first[(endIdx + 2)..].Trim();
            if (tail.StartsWith('{') && tail.EndsWith('}'))
                props = PropertyBag.Parse(tail[1..^1]);
            index++;
        }
        else
        {
            string firstRest = first[2..].Trim();
            if (!string.IsNullOrEmpty(firstRest)) formulaLines.Add(firstRest);
            index++;

            while (index < lines.Length)
            {
                string line = lines[index].Trim();
                index++;
                if (line.StartsWith("$$"))
                {
                    string tail = line[2..].Trim();
                    if (tail.StartsWith('{') && tail.EndsWith('}'))
                        props = PropertyBag.Parse(tail[1..^1]);
                    break;
                }
                formulaLines.Add(line);
            }
        }

        string latex = string.Join(" ", formulaLines).Trim();
        if (string.IsNullOrEmpty(latex)) return null;

        var el = new SvgLatex
        {
            LaTeX = latex,
            Color = props.GetString("color", "Primary1")!,
            LayoutHeight = props.GetLayoutSize("height", LayoutSize.Fixed(900)),
            Padding = props.GetThickness("padding", 80)
        };
        ApplyCommonProps(el, props);
        return el;
    }

    private static SvgCallout ParseCalloutBlock(string[] lines, ref int index, Match headerMatch)
    {
        string kind = headerMatch.Groups[1].Value.ToUpperInvariant();
        string title = headerMatch.Groups[2].Value.Trim();
        index++;

        var bodyLines = new List<string>();
        while (index < lines.Length && lines[index].TrimStart().StartsWith('>'))
        {
            string bodyLine = lines[index].TrimStart()[1..].Trim();
            bodyLines.Add(bodyLine);
            index++;
        }

        var variant = kind switch
        {
            "SUCCESS" or "TIP" or "DONE" => CalloutVariant.Success,
            "WARNING" or "WARN" or "CAUTION" => CalloutVariant.Warning,
            "DANGER" or "ERROR" or "IMPORTANT" => CalloutVariant.Danger,
            _ => CalloutVariant.Info
        };

        return new SvgCallout
        {
            Variant = variant,
            Title = string.IsNullOrEmpty(title) ? null : title,
            Text = string.Join("\n", bodyLines),
            LayoutHeight = LayoutSize.Auto
        };
    }
    private static SvgTable ParseTableBlock(string[] lines, ref int index)
    {
        var tableLines = new List<string>();
        while (index < lines.Length)
        {
            string t = lines[index].Trim();
            if (t.StartsWith('|') && t.EndsWith('|'))
            {
                tableLines.Add(t);
                index++;
            }
            else break;
        }

        var table = new SvgTable { LayoutHeight = LayoutSize.Auto };
        if (tableLines.Count == 0) return table;

        static string[] SplitRow(string rowLine) =>
            rowLine.Trim('|').Split('|').Select(c => c.Trim()).ToArray();

        var headers = SplitRow(tableLines[0]);
        table.SetSimpleHeaders(headers);

        for (int i = 1; i < tableLines.Count; i++)
        {
            var cells = SplitRow(tableLines[i]);
            if (cells.All(c => c.All(ch => ch is '-' or ':' or ' ')))
                continue;

            table.Rows.Add(cells);
        }

        return table;
    }

    private static SvgKpiCard ParseKpiItem(string rawItem)
    {
        var parts = rawItem.Split('|').Select(s => s.Trim()).ToArray();
        string title = parts.Length > 0 ? parts[0].Trim('"', '\'') : "KPI";
        string value = parts.Length > 1 ? parts[1].Trim('"', '\'') : "0";

        string propsRaw = parts.Length > 2 ? string.Join(", ", parts.Skip(2)) : string.Empty;
        var p = PropertyBag.Parse(propsRaw);

        string? trend = p.GetString("trend");
        bool positive = p.Has("positive")
            ? p.GetBool("positive", true)
            : (trend is null || !trend.TrimStart().StartsWith('-'));

        var card = new SvgKpiCard
        {
            Title = title,
            Value = value,
            Subtitle = p.GetString("subtitle"),
            TrendText = trend,
            IsPositiveTrend = positive,
            Progress = p.GetNullableDouble("progress"),
            AccentColor = p.GetString("accent", "Primary2")!,
            Effect = VectorEffect.CreateShadow(offsetY: 30, spread: 70, maxOpacity: 0.12)
        };
        ApplyCommonProps(card, p);
        return card;
    }

    private static TimelineItem ParseTimelineItem(string rawItem)
    {
        var parts = rawItem.Split('|').Select(s => s.Trim()).ToArray();
        string step = parts.Length > 0 ? parts[0].Trim('"', '\'') : string.Empty;
        string title = parts.Length > 1 ? parts[1].Trim('"', '\'') : string.Empty;
        string desc = parts.Length > 2 ? parts[2].Trim('"', '\'') : string.Empty;

        string propsRaw = parts.Length > 3 ? string.Join(", ", parts.Skip(3)) : string.Empty;
        var p = PropertyBag.Parse(propsRaw);

        return new TimelineItem
        {
            DateOrStep = step,
            Title = title,
            Description = desc,
            AccentColor = p.GetString("accent", "Primary2")!,
            IsHighlighted = p.GetBool("highlight", false)
        };
    }

    private static SvgElementBase? ParseParagraphBlock(string[] lines, ref int index, TypographyTheme typo)
    {
        var textLines = new List<string>();
        PropertyBag props = new();

        while (index < lines.Length)
        {
            string t = lines[index].Trim();
            if (string.IsNullOrWhiteSpace(t) ||
                t == ":::" ||
                t.StartsWith(":::") ||
                t.StartsWith("//") ||
                t.StartsWith("%%") ||
                t.StartsWith('#') ||
                t.StartsWith("$$") ||
                t.StartsWith('>') ||
                t.StartsWith('|') ||
                t.StartsWith("->") ||
                CheckBoxRegex().IsMatch(t) ||
                RadioRegex().IsMatch(t))
            {
                break;
            }

            if (t.StartsWith('{') && t.EndsWith('}'))
            {
                props = PropertyBag.Parse(t[1..^1]);
                index++;
                break;
            }

            textLines.Add(t);
            index++;
        }

        if (textLines.Count == 0) return null;
        string fullText = string.Join("\n", textLines);
        double defaultFontSize = 170 * typo.ScaleFactor;

        if (props.Has("fill") || props.Has("stroke") || props.GetBool("framed"))
        {
            var framed = new SvgFramedTextBox
            {
                Text = fullText,
                FontFamily = props.GetString("font", typo.BodyFont)!,
                Fill = props.GetString("fill", "Surface")!,
                Stroke = props.GetString("stroke", "Border")!,
                StrokeWidth = props.GetDouble("strokeWidth", 18),
                Color = props.GetString("color", "TextPrimary")!,
                FontSize = props.GetDouble("fontSize", defaultFontSize),
                LineHeight = props.GetDouble("lineHeight", typo.LineHeight),
                IsBold = props.GetBool("bold", false),
                HorizontalAlign = props.GetEnum("align", TextHorizontalAlign.Left),
                LayoutHeight = props.GetLayoutSize("height", LayoutSize.Auto)
            };
            ApplyCommonProps(framed, props);
            return framed;
        }

        var tb = new SvgTextBlock
        {
            Text = fullText,
            FontFamily = props.GetString("font", typo.BodyFont)!,
            Color = props.GetString("color", "TextPrimary")!,
            FontSize = props.GetDouble("fontSize", defaultFontSize),
            LineHeight = props.GetDouble("lineHeight", typo.LineHeight),
            IsBold = props.GetBool("bold", false),
            HorizontalAlign = props.GetEnum("align", TextHorizontalAlign.Left),
            LayoutHeight = props.GetLayoutSize("height", LayoutSize.Auto)
        };
        ApplyCommonProps(tb, props);
        return tb;
    }
}
