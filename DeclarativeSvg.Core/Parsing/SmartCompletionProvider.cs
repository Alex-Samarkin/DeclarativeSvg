using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using DeclarativeSvg.Core.Styling;

namespace DeclarativeSvg.Core.Parsing;

public sealed record CompletionItem(
    string Label,       // Что отображается в списке (например, "SectionCard")
    string InsertText,  // Что вставляется в текст
    string Description, // Пояснение справа/снизу
    int CaretBackOffset = 0); // На сколько символов сдвинуть курсор назад после вставки (например, внутрь кавычек)

public static partial class SmartCompletionProvider
{
    [GeneratedRegex(@"\bid\s*=\s*[""']?([A-Za-z0-9_-]+)[""']?")]
    private static partial Regex IdFinderRegex();
    

    private static readonly CompletionItem[] Directives =
    [
        new("VStack", "VStack(spacing=240)\n  \n:::", "Вертикальный стек элементов", 4),
        new("HStack", "HStack(spacing=240)\n  \n:::", "Горизонтальный ряд элементов", 4),
        new("Grid", "Grid(height=\"1*\", cols=\"1*, 1*\", spacing=400)\n  \n:::", "Модульная сетка по колонкам и строкам", 4),
        new("UniformGrid", "UniformGrid(height=2400, cols=3, spacing=220)\n  \n:::", "Равномерная автосетка одинаковых ячеек", 4),
        new("WrapFlow", "WrapFlow(orientation=Horizontal, itemHeight=500, spacing=180)\n  \n:::", "Адаптивный поток с автопереносом", 4),
        new("Card", "Card(shadow=true)\n  \n:::", "Универсальная карточка-контейнер", 4),
        new("SectionCard", "SectionCard(header=\"Заголовок\", badge=\"INFO\", shadow=true)\n  \n:::", "Карточка с шапкой, бейджем и подвалом", 4),
        new("KpiPanel", "KpiPanel(height=1850, orientation=Horizontal, spacing=320)\n  - KPI: \"Метрика\" | \"100\" | trend=\"+12%\" | progress=0.8 | accent=Accent1\n:::", "Панель карточек показателей KPI", 4),
        new("Timeline", "Timeline(height=\"1*\", spacing=220)\n  - STEP: \"ШАГ 01\" | \"Название\" | \"Описание этапа\" | accent=Primary2\n:::", "Вертикальный или горизонтальный таймлайн", 4),
        new("Button", "Button(text=\"Кнопка\", variant=Primary, accent=Primary2)", "Кнопка или акцентный бейдж", 0),
        new("Box", "Box(fill=\"Surface\", stroke=\"Border\", radius=120)", "Прямоугольный блок", 0),
        new("Ellipse", "Ellipse(fill=\"Primary2\")", "Круг или эллипс", 0)
    ];

    private static readonly CompletionItem[] CommonProperties =
    [
        new("id=", "id=\"\"", "Уникальный идентификатор для связей Connector", 1),
        new("height=", "height=\"1*\"", "Высота: число, доля \"1*\" или \"Auto\"", 0),
        new("width=", "width=\"1*\"", "Ширина: число, доля \"1*\" или \"Auto\"", 0),
        new("cols=", "cols=\"1*, 1*\"", "Колонки сетки или число столбцов", 1),
        new("rows=", "rows=\"1*, 1*\"", "Строки сетки", 1),
        new("col=", "col=0", "Индекс колонки в Grid (с 0)", 0),
        new("row=", "row=0", "Индекс строки в Grid (с 0)", 0),
        new("spacing=", "spacing=300", "Интервал между вложенными элементами", 0),
        new("padding=", "padding=240", "Внутренние отступы (число или (гор, верт))", 0),
        new("margin=", "margin=100", "Внешние отступы вокруг блока", 0),
        new("accent=", "accent=Primary2", "Акцентный цвет из палитры", 0),
        new("fill=", "fill=\"Surface\"", "Цвет заливки (токен палитры или HEX)", 0),
        new("stroke=", "stroke=\"Border\"", "Цвет рамки / линии", 0),
        new("shadow=", "shadow=true", "Чисто векторная многослойная тень", 0),
        new("glow=", "glow=true", "Чисто векторное свечение по контуру", 0),
        new("orientation=", "orientation=Horizontal", "Направление: Horizontal или Vertical", 0)
    ];

    private static readonly CompletionItem[] ColorTokens =
    [
        new("Primary1", "Primary1", "Основной темный акцент палитры"),
        new("Primary2", "Primary2", "Основной яркий акцент палитры"),
        new("Accent1", "Accent1", "Семантический акцент 1 (успех / бирюза)"),
        new("Accent2", "Accent2", "Семантический акцент 2 (внимание / янтарь)"),
        new("Accent3", "Accent3", "Семантический акцент 3 (ошибка / красный)"),
        new("Accent4", "Accent4", "Семантический акцент 4 (фиолетовый)"),
        new("Surface", "Surface", "Поверхность карточек"),
        new("SurfaceAlt", "SurfaceAlt", "Альтернативная поверхность"),
        new("TextPrimary", "TextPrimary", "Основной цвет текста"),
        new("TextSecondary", "TextSecondary", "Второстепенный цвет текста"),
        new("Border", "Border", "Цвет границ и разделителей")
    ];
    public static List<CompletionItem> GetCompletions(string fullText, int caretIndex)
    {
        if (string.IsNullOrEmpty(fullText) || caretIndex < 0)
            return [];

        caretIndex = Math.Min(caretIndex, fullText.Length);
        string normalized = fullText.Replace("\r\n", "\n").Replace('\r', '\n');
        int safeCaret = Math.Min(caretIndex, normalized.Length);

        int lineStart = normalized.LastIndexOf('\n', Math.Max(0, safeCaret - 1)) + 1;
        string currentLinePrefix = normalized[lineStart..safeCaret];
        string trimmedPrefix = currentLinePrefix.TrimStart();

        // 1. Ввод директивы после ":::"
        if (trimmedPrefix.StartsWith(":::") && !trimmedPrefix.Contains('('))
        {
            string query = trimmedPrefix[3..].Trim();
            return Directives
                .Where(d => d.Label.StartsWith(query, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // 2. Ввод выноски "> [!"
        if (trimmedPrefix.StartsWith("> [!"))
        {
            string query = trimmedPrefix[4..];
            CompletionItem[] callouts =
            [
                new("INFO]", "INFO] Заголовок\n> Текст информационной выноски", "Синяя информационная плашка"),
                new("SUCCESS]", "SUCCESS] Успех\n> Текст подтверждения", "Зеленая плашка успеха"),
                new("WARNING]", "WARNING] Внимание\n> Текст предупреждения", "Янтарная плашка предупреждения"),
                new("DANGER]", "DANGER] Критично\n> Текст важного предупреждения", "Красная плашка ошибки")
            ];
            return callouts.Where(c => c.Label.StartsWith(query, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        // 3. Ввод стрелки-соединителя "->"
        if (trimmedPrefix.StartsWith("->") && !trimmedPrefix.Contains('('))
        {
            return [new("Connector", "Connector(from=\"\", to=\"\", label=\"Связь\", color=Primary2)", "Умный соединитель блоков по Id", 38)];
        }

        // 4. Модификатор прозрачности после "/" (например, Primary1/2)
        int slashIdx = trimmedPrefix.LastIndexOf('/');
        if (slashIdx > 0 && slashIdx == trimmedPrefix.Length - 1)
        {
            return
            [
                new("/1 (8%)", "1", "Едва заметный фон (8% непрозрачности)"),
                new("/2 (15%)", "2", "Мягкая подложка (15% непрозрачности)"),
                new("/3 (30%)", "3", "Легкое выделение (30% непрозрачности)"),
                new("/4 (50%)", "4", "Полупрозрачный слой (50% непрозрачности)"),
                new("/5 (75%)", "5", "Плотный полупрозрачный (75%)"),
                new("/6 (90%)", "6", "Почти сплошной (90%)")
            ];
        }

        // 5. Внутри круглых скобок (...) или фигурных {...}
        int lastOpenParen = Math.Max(trimmedPrefix.LastIndexOf('('), trimmedPrefix.LastIndexOf('{'));
        int lastCloseParen = Math.Max(trimmedPrefix.LastIndexOf(')'), trimmedPrefix.LastIndexOf('}'));

        if (lastOpenParen > lastCloseParen)
        {
            string inside = trimmedPrefix[(lastOpenParen + 1)..];
            int lastComma = inside.LastIndexOf(',');
            string currentToken = (lastComma >= 0 ? inside[(lastComma + 1)..] : inside).TrimStart();

            int eqIdx = currentToken.IndexOf('=');
            if (eqIdx > 0)
            {
                string propName = currentToken[..eqIdx].Trim().ToLowerInvariant();
                string valPrefix = currentToken[(eqIdx + 1)..].Trim().Trim('"', '\'');

                // Подсказка существующих Id для from= и to=
                if (propName is "from" or "to")
                {
                    return ExtractExistingIds(normalized)
                        .Where(id => id.StartsWith(valPrefix, StringComparison.OrdinalIgnoreCase))
                        .Select(id => new CompletionItem(id, $"\"{id}\"", "Существующий блок на слайде"))
                        .ToList();
                }

                // Подсказка цветов палитры
                if (propName is "color" or "accent" or "fill" or "stroke" or "headerfill" or "shadowcolor" or "glowcolor")
                {
                    return ColorTokens
                        .Where(c => c.Label.StartsWith(valPrefix, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                // Подсказка ориентации
                if (propName == "orientation")
                {
                    return
                    [
                        new("Horizontal", "Horizontal", "Слева направо"),
                        new("Vertical", "Vertical", "Сверху вниз")
                    ];
                }

                // Подсказка вариантов кнопки
                if (propName == "variant")
                {
                    return
                    [
                        new("Primary", "Primary", "Сплошная акцентная заливка"),
                        new("Secondary", "Secondary", "Мягкая полупрозрачная заливка"),
                        new("Outline", "Outline", "Контурная кнопка с рамкой")
                    ];
                }

                return [];
            }

            // Иначе подсказываем имена свойств внутри скобок
            return CommonProperties
                .Where(p => p.Label.StartsWith(currentToken, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // 6. Настройка темы/типографики в Frontmatter
        if (trimmedPrefix.StartsWith("theme:", StringComparison.OrdinalIgnoreCase))
        {
            string q = trimmedPrefix[6..].Trim().Trim('"', '\'');
            return PalettePresets.All
                .Where(p => p.Name.StartsWith(q, StringComparison.OrdinalIgnoreCase))
                .Select(p => new CompletionItem(p.Name, $" \"{p.Name}\"", $"{p.Category}: {p.Description}"))
                .ToList();
        }

        if (trimmedPrefix.StartsWith("typography:", StringComparison.OrdinalIgnoreCase))
        {
            string q = trimmedPrefix[11..].Trim().Trim('"', '\'');
            return TypographyTheme.All
                .Where(t => t.Name.StartsWith(q, StringComparison.OrdinalIgnoreCase))
                .Select(t => new CompletionItem(t.Name, $" \"{t.Name}\"", t.Description))
                .ToList();
        }

        return [];
    }

    private static IEnumerable<string> ExtractExistingIds(string text)
    {
        var matches = IdFinderRegex().Matches(text);
        return matches.Select(m => m.Groups[1].Value).Distinct(StringComparer.OrdinalIgnoreCase);
    }
}
