using System;
using System.Collections.Generic;
using System.Linq;

namespace DeclarativeSvg.Core.Parsing;

public enum RecipeKind
{
    InsertSnippet,   // Вставка нового шаблона с комментариями
    WrapSelection,   // Оформление выделенных абзацев текста
    ApplyTheme,      // Установка палитры в шапку слайда
    ApplyTypography  // Установка типографики в шапку слайда
}

public sealed record SlideRecipe(
    string Id,
    string Category,
    string Title,
    string Description,
    RecipeKind Kind,
    string TemplateCode);

public static class RecipeCatalog
{
    public static IReadOnlyList<SlideRecipe> All { get; } =
    [
        // --- 1. РЕЦЕПТЫ ОФОРМЛЕНИЯ ВЫДЕЛЕННОГО ТЕКСТА (WrapSelection) ---
        new("wrap_section_card", "Оформить выделенное", "В карточку с шапкой (SectionCard)",
            "Оборачивает выделенные абзацы в карточку с заголовком, тенью и подвалом",
            RecipeKind.WrapSelection,
            "// Карточка с шапкой и тенью (высота подстроится под текст)\n::: SectionCard(header=\"Заголовок блока\", badge=\"INFO\", footer=\"Примечание\", shadow=true)\n{SELECTED}\n:::"),

        new("wrap_grid_cols", "Оформить выделенное", "Разложить по колонкам (Grid)",
            "Распределяет выделенные абзацы по равным колонкам в виде отдельных карточек",
            RecipeKind.WrapSelection,
            "GRID_COLUMNS"),

        new("wrap_callout_info", "Оформить выделенное", "В инфо-выноску (Callout)",
            "Оформляет выделенный текст как акцентную плашку с иконкой",
            RecipeKind.WrapSelection,
            "> [!INFO] Важное примечание\n{QUOTED_SELECTED}"),

        new("wrap_checklist", "Оформить выделенное", "В список с флажками (CheckBox)",
            "Превращает каждую выделенную строку в флажок",
            RecipeKind.WrapSelection,
            "CHECKLIST"),

        new("wrap_timeline", "Оформить выделенное", "В этапы таймлайна (Timeline)",
            "Превращает выделенные абзацы в последовательные шаги хронологии",
            RecipeKind.WrapSelection,
            "TIMELINE"),

        new("wrap_framed_cards", "Оформить выделенное", "В поток карточек (WrapFlow)",
            "Укладывает выделенные абзацы в адаптивные карточки с автопереносом",
            RecipeKind.WrapSelection,
            "WRAP_FLOW_CARDS"),
        // --- 2. ОБРАЗЦЫ КОМПОЗИТОРОВ С КОММЕНТАРИЯМИ (InsertSnippet) ---
        new("ins_grid_2col", "Композиторы", "Сетка 2 колонки (Grid 1* : 1*)",
            "Двухколоночная раскладка с равными долями и комментариями по настройке",
            RecipeKind.InsertSnippet,
            "// Grid делит ширину по долям (1*, 2*) или фиксированным числам (600)\n::: Grid(height=\"1*\", cols=\"1*, 1*\", spacing=450)\n  ::: Card(col=0, shadow=true)\n    ## Левая колонка\n    Содержимое первой колонки с автоматической высотой.\n  :::\n\n  ::: Card(col=1, shadow=true)\n    ## Правая колонка\n    Содержимое второй колонки.\n  :::\n:::"),

        new("ins_uniform_grid", "Композиторы", "Равномерная автосетка (UniformGrid)",
            "Одинаковые по размеру ячейки с автопереносом при достижении cols",
            RecipeKind.InsertSnippet,
            "// Все ячейки одинакового размера; при превышении cols=3 идет перенос на новую строку\n::: UniformGrid(height=2400, cols=3, spacing=240)\n  ::: Button(text=\"Элемент 1\", accent=Primary2)\n  ::: Button(text=\"Элемент 2\", variant=Secondary, accent=Accent1)\n  ::: Button(text=\"Элемент 3\", variant=Outline, accent=Accent2)\n  ::: Button(text=\"Элемент 4 (новая строка)\", accent=Accent4)\n:::"),

        new("ins_wrap_flow", "Композиторы", "Адаптивный поток тегов (WrapFlow)",
            "Горизонтальный ряд элементов одинаковой высоты с шириной по тексту",
            RecipeKind.InsertSnippet,
            "// Horizontal: одинаковая высота (itemHeight), ширина подстраивается под длину текста\n::: WrapFlow(orientation=Horizontal, itemHeight=500, spacing=180)\n  ::: Button(text=\"Архитектура\", icon=\"#\", variant=Outline, accent=Primary2)\n  ::: Button(text=\"Чистый вектор\", icon=\"✓\", variant=Secondary, accent=Accent1)\n  ::: Button(text=\"16000×9000\", icon=\"★\", variant=Outline, accent=Accent4)\n:::"),

        // --- 3. ОБРАЗЦЫ СЛОЖНЫХ КОМПОНЕНТОВ (InsertSnippet) ---
        new("ins_kpi_panel", "Компоненты", "Панель метрик (KpiPanel)",
            "Горизонтальный ряд KPI-карточек с бейджами динамики и прогрессбарами",
            RecipeKind.InsertSnippet,
            "// Панель KPI автоматически делит ширину поровну между карточками\n::: KpiPanel(height=1900, orientation=Horizontal, spacing=320)\n  - KPI: \"Выручка\" | \"14.8 млн ₽\" | trend=\"+24.5%\" | progress=0.85 | accent=Accent1\n  - KPI: \"Конверсия\" | \"6.4%\" | trend=\"+1.2%\" | progress=0.64 | accent=Primary2\n  - KPI: \"Отказы\" | \"1.8%\" | trend=\"+0.4%\" | positive=false | progress=0.18 | accent=Accent3\n:::"),

        new("ins_table", "Компоненты", "Markdown-таблица (SvgTable)",
            "Таблица с выравниванием колонок и автоматическим чередованием строк",
            RecipeKind.InsertSnippet,
            "// Выравнивание задается двоеточиями: :--- (лево), :---: (центр), ---: (право)\n\n| Компонент | Тип рендера | Статус |\n| :--- | :---: | ---: |\n| SvgScene | Вектор XML | Готово |\n| SvgLatex | Кривые Path | Готово |\n| SvgConnector | Ортогональный | Активно |"),

        new("ins_latex", "Компоненты", "Формула LaTeX (SvgLatex)",
            "Математическая формула, рендерится в векторные кривые без растра",
            RecipeKind.InsertSnippet,
            "// Высота блока задается в фигурных скобках {height=...}\n$$ \\nabla \\times \\mathbf{E} = -\\frac{\\partial \\mathbf{B}}{\\partial t}, \\quad \\int_{\\Omega} \\omega = \\int_{\\partial \\Omega} \\omega $$ {height=1200, color=Primary1}"),

        new("ins_connector", "Компоненты", "Умный соединитель (Connector)",
            "Ортогональная стрелка со скруглением углов между двумя блоками по их id",
            RecipeKind.InsertSnippet,
            "// Укажите id исходного и целевого блоков (from=\"...\" и to=\"...\")\n-> Connector(from=\"blockA\", to=\"blockB\", label=\"Связь\", color=Primary2, endArrow=true)")
    ];
    public static string ApplyWrapRecipe(SlideRecipe recipe, string selectedText)
    {
        var paragraphs = selectedText
            //.Replace("\r\n", "\n")
            .Replace("\r\n", "\n").Replace('\r', '\n')
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (paragraphs.Length == 0)
            paragraphs = ["Пример текста"];

        return recipe.Id switch
        {
            "wrap_grid_cols" => BuildGridColumns(paragraphs),
            "wrap_checklist" => BuildChecklist(selectedText),
            "wrap_timeline" => BuildTimeline(paragraphs),
            "wrap_framed_cards" => BuildWrapFlowCards(paragraphs),
            "wrap_callout_info" => "> [!INFO] Примечание\n" + string.Join("\n", selectedText.Replace("\r\n", "\n").Split('\n').Select(l => $"> {l}")),
            _ => recipe.TemplateCode.Replace("{SELECTED}", selectedText.Trim())
        };
    }

    private static string BuildGridColumns(string[] paragraphs)
    {
        int cols = Math.Clamp(paragraphs.Length, 1, 4);
        string colSpec = string.Join(", ", Enumerable.Repeat("1*", cols));
        var lines = new List<string>
        {
            $"// Автоматическая сетка на {cols} кол. из выделенных абзацев",
            $"::: Grid(height=2800, cols=\"{colSpec}\", spacing=350)"
        };

        for (int i = 0; i < paragraphs.Length; i++)
        {
            lines.Add($"  ::: Card(col={i % cols}, shadow=true)");
            lines.Add($"    ### Блок {i + 1}");
            lines.Add($"    {paragraphs[i]}");
            lines.Add("  :::");
        }
        lines.Add(":::");
        return string.Join("\n", lines);
    }

    private static string BuildChecklist(string raw)
    {
        var lines = raw.
            // Replace("\r\n", "\n").
            Replace("\r\n", "\n").Replace('\r', '\n').
            Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return "// Список с флажками\n" + string.Join("\n", lines.Select((l, i) => $"- [{(i == 0 ? "x" : " ")}] {l.TrimStart('-', '*', ' ')}"));
    }

    private static string BuildTimeline(string[] paragraphs)
    {
        var lines = new List<string>
        {
            "// Хронология из выделенных абзацев",
            "::: Timeline(height=\"1*\", spacing=220)"
        };
        for (int i = 0; i < paragraphs.Length; i++)
        {
            string accent = i == paragraphs.Length - 1 ? "Accent1" : "Primary2";
            string hl = i == paragraphs.Length - 1 ? " | highlight=true" : "";
            lines.Add($"  - STEP: \"ЭТАП 0{i + 1}\" | \"Шаг {i + 1}\" | \"{paragraphs[i].Replace("\n", " ")}\" | accent={accent}{hl}");
        }
        lines.Add(":::");
        return string.Join("\n", lines);
    }

    private static string BuildWrapFlowCards(string[] paragraphs)
    {
        var lines = new List<string>
        {
            "// Вертикальный поток карточек с адаптивной высотой по объему текста",
            "::: WrapFlow(orientation=Vertical, itemWidth=4200, spacing=260)"
        };
        foreach (var p in paragraphs)
        {
            lines.Add($"  {p}");
            lines.Add("  {fill=\"Surface\", stroke=\"Primary2\", radius=120, shadow=true}");
        }
        lines.Add(":::");
        return string.Join("\n", lines);
    }
}
