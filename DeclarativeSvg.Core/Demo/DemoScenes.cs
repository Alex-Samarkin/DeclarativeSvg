using DeclarativeSvg.Core.Components;
using DeclarativeSvg.Core.Elements;
using DeclarativeSvg.Core.Layout;
using DeclarativeSvg.Core.Scene;
using DeclarativeSvg.Core.Styling;

namespace DeclarativeSvg.Core.Demo;

public static class DemoScenes
{
    // Тест 01: Базовые примитивы, палитра с прозрачностью, векторные тень и свечение
    public static string Test01(string? customTitle = null)
    {
        var scene = new SvgScene { Width = 16000, Height = 9000 };

        scene.Add(new SvgBox
        {
            X = 800,
            Y = 600,
            Width = 14400,
            Height = 1100,
            CornerRadius = 140,
            Fill = "Primary1/2",
            Stroke = "Primary2",
            StrokeWidth = 24
        });

        scene.Add(new SvgTextBlock
        {
            X = 800,
            Y = 600,
            Width = 14400,
            Height = 1100,
            Padding = (160, 40),
            Text = string.IsNullOrWhiteSpace(customTitle) ? "Test01: Базовые элементы, тени и свечение" : customTitle,
            Color = "Primary1",
            FontSize = 340,
            IsBold = true,
            HorizontalAlign = TextHorizontalAlign.Center,
            VerticalAlign = TextVerticalAlign.Center
        });

        var card = new SvgGroup { X = 800, Y = 2300, Width = 5200, Height = 3600 };
        card.Add(new SvgBox
        {
            X = 0,
            Y = 0,
            Width = 5200,
            Height = 3600,
            CornerRadius = 160,
            Fill = "Surface",
            Stroke = "Border",
            StrokeWidth = 20,
            Effect = VectorEffect.CreateShadow(offsetX: 30, offsetY: 60, spread: 140, maxOpacity: 0.24, layers: 8)
        });
        card.Add(new SvgTextBlock
        {
            X = 0,
            Y = 0,
            Width = 5200,
            Height = 800,
            Padding = (240, 180, 240, 0),
            Text = "Карточка с векторной тенью",
            Color = "TextPrimary",
            FontSize = 260,
            IsBold = true
        });
        card.Add(new SvgLine
        {
            X = 240,
            Y = 820,
            Width = 4720,
            Height = 40,
            Direction = BoxLineDirection.HorizontalCenter,
            Stroke = "Primary2/4",
            StrokeWidth = 18
        });
        card.Add(new SvgTextBlock
        {
            X = 0,
            Y = 920,
            Width = 5200,
            Height = 2400,
            Padding = (240, 120),
            Text = "Многострочный текст с переносом по ширине и чисто векторная 8-слойная тень без растровых фильтров.",
            Color = "TextSecondary",
            FontSize = 190,
            LineHeight = 1.35
        });
        scene.Add(card);

        scene.Add(new SvgLine
        {
            X = 6150,
            Y = 4100,
            X2 = 8250,
            Y2 = 4100,
            Stroke = "Accent1",
            StrokeWidth = 36,
            EndArrow = true,
            Effect = VectorEffect.CreateGlow(color: "Accent1", spread: 120, maxOpacity: 0.35, layers: 7)
        });

        scene.Add(new SvgEllipse
        {
            X = 8500,
            Y = 2700,
            Width = 2800,
            Height = 2800,
            Fill = "Accent1",
            Stroke = "Surface",
            StrokeWidth = 40,
            Effect = VectorEffect.CreateGlow(color: "Accent1", spread: 220, maxOpacity: 0.40, layers: 8)
        });
        scene.Add(new SvgTextBlock
        {
            X = 8500,
            Y = 2700,
            Width = 2800,
            Height = 2800,
            Padding = 200,
            Text = "Свечение\n(SvgEllipse)",
            Color = "Surface",
            FontSize = 230,
            IsBold = true,
            HorizontalAlign = TextHorizontalAlign.Center,
            VerticalAlign = TextVerticalAlign.Center
        });

        scene.Add(new SvgEllipse
        {
            X = 12000,
            Y = 2900,
            Width = 3200,
            Height = 2400,
            Fill = "Accent2/2",
            Stroke = "Accent2",
            StrokeWidth = 32,
            StrokeDashArray = "120,80",
            Effect = VectorEffect.CreateShadow(color: "Accent2", offsetY: 50, spread: 110, maxOpacity: 0.25)
        });
        scene.Add(new SvgTextBlock
        {
            X = 12000,
            Y = 2900,
            Width = 3200,
            Height = 2400,
            Padding = 250,
            Text = "Эллипс\n(пунктир + прозрачность)",
            Color = "Accent2",
            FontSize = 200,
            IsBold = true,
            HorizontalAlign = TextHorizontalAlign.Center,
            VerticalAlign = TextVerticalAlign.Center
        });

        scene.Add(new SvgEllipse
        {
            X = 6800,
            Y = 7600,
            Width = 2400,
            Height = 2400,
            Fill = "Accent4/3",
            Stroke = "Accent4",
            StrokeWidth = 28
        });

        return scene.DrawAll();
    }

    // Заготовка для следующего стенда
    public static string Test02()
    {
        var scene = new SvgScene { Width = 16000, Height = 9000 };

        // 1. Карточка с крупной векторной формулой LaTeX
        scene.Add(new SvgBox
        {
            X = 800,
            Y = 600,
            Width = 8400,
            Height = 3600,
            CornerRadius = 160,
            Fill = "Surface",
            Stroke = "Primary2",
            StrokeWidth = 24,
            Effect = VectorEffect.CreateShadow(offsetY: 50, spread: 120, maxOpacity: 0.2)
        });

        scene.Add(new SvgLatex
        {
            X = 800,
            Y = 600,
            Width = 8400,
            Height = 3600,
            Padding = 300,
            Color = "Primary1",
            LaTeX = @"f(x) = \int_{-\infty}^{\infty} \hat{f}(\xi)\,e^{2 \pi i \xi x} \,d\xi = \sum_{n=0}^{\infty} \frac{f^{(n)}(a)}{n!}(x-a)^n"
        });

        // 2. Типовые фигуры по ограничивающему прямоугольнику
        scene.Add(new SvgPolygon
        {
            X = 10200,
            Y = 600,
            Width = 2400,
            Height = 1800,
            Shape = PolygonShape.Diamond,
            Fill = "Accent1/2",
            Stroke = "Accent1",
            StrokeWidth = 28
        });

        scene.Add(new SvgPolygon
        {
            X = 13000,
            Y = 600,
            Width = 2200,
            Height = 2200,
            Shape = PolygonShape.Hexagon,
            Fill = "Accent4/2",
            Stroke = "Accent4",
            StrokeWidth = 28
        });

        scene.Add(new SvgPolygon
        {
            X = 10400,
            Y = 2800,
            Width = 2000,
            Height = 2000,
            Shape = PolygonShape.Star5,
            Fill = "Accent2/3",
            Stroke = "Accent2",
            StrokeWidth = 24
        });

        // 3. Ортогональная соединительная линия со скруглением поворотов (CornerRadius = 180)
        scene.Add(new SvgPolyline
        {
            CornerRadius = 180,
            Stroke = "Primary2",
            StrokeWidth = 32,
            EndArrow = true,
            Points =
            [
                (5000, 4200),
                (5000, 6200),
                (11400, 6200),
                (11400, 4850)
            ]
        });

        return scene.DrawAll();
    }


    public static string Test03()
    {
        var scene = new SvgScene { Width = 16000, Height = 9000 };

        // 1. Заголовки разных уровней (1..6) с акцентной полосой и подчеркиванием
        scene.Add(new SvgHeading
        {
            X = 800,
            Y = 500,
            Width = 14400,
            Height = 700,
            Level = 1,
            Text = "Test03: Специализированные элементы UI и схем",
            ShowUnderline = true,
            AccentColor = "Primary2"
        });

        scene.Add(new SvgHeading
        {
            X = 800,
            Y = 1400,
            Width = 6800,
            Height = 500,
            Level = 3,
            Text = "Заголовок 3 уровня с акцентной полосой",
            ShowAccentBar = true,
            AccentColor = "Accent1"
        });

        scene.Add(new SvgHeading
        {
            X = 800,
            Y = 2000,
            Width = 6800,
            Height = 400,
            Level = 6,
            Text = "Подзаголовок 6 уровня (компактная типографика)",
            Color = "TextSecondary"
        });

        // 2. Карточка со скругленными ТОЛЬКО верхними углами (шапка) и ТОЛЬКО нижними (тело)
        scene.Add(new SvgRoundedBox
        {
            X = 800,
            Y = 2700,
            Width = 5400,
            Height = 900,
            Radii = CornerRadii.TopOnly(180),
            Fill = "Primary1"
        });
        scene.Add(new SvgTextBlock
        {
            X = 800,
            Y = 2700,
            Width = 5400,
            Height = 900,
            Padding = (220, 0),
            Text = "Шапка блока (TopOnly = 180)",
            Color = "Surface",
            FontSize = 230,
            IsBold = true,
            VerticalAlign = TextVerticalAlign.Center
        });

        scene.Add(new SvgRoundedBox
        {
            X = 800,
            Y = 3600,
            Width = 5400,
            Height = 3200,
            Radii = CornerRadii.BottomOnly(180),
            Fill = "Surface",
            Stroke = "Border",
            StrokeWidth = 20,
            Effect = VectorEffect.CreateShadow(offsetY: 50, spread: 110, maxOpacity: 0.18)
        });

        // 3. Флажки (CheckBox) и радиокнопки внутри тела карточки
        scene.Add(new SvgCheckBox
        {
            X = 1100,
            Y = 3950,
            Width = 4800,
            Height = 450,
            IsChecked = true,
            AccentColor = "Accent1",
            Label = "Активный флажок (чистый вектор)"
        });
        scene.Add(new SvgCheckBox
        {
            X = 1100,
            Y = 4550,
            Width = 4800,
            Height = 450,
            IsChecked = false,
            Label = "Неотмеченный параметр"
        });
        scene.Add(new SvgCheckBox
        {
            X = 1100,
            Y = 5250,
            Width = 4800,
            Height = 450,
            IsRadio = true,
            IsChecked = true,
            AccentColor = "Primary2",
            Label = "Выбранный радио-переключатель"
        });
        scene.Add(new SvgCheckBox
        {
            X = 1100,
            Y = 5850,
            Width = 4800,
            Height = 450,
            IsRadio = true,
            IsChecked = false,
            Label = "Альтернативный вариант"
        });

        // 4. Кнопки трех вариантов (Primary, Secondary, Outline)
        scene.Add(new SvgButton
        {
            X = 800,
            Y = 7300,
            Width = 1700,
            Height = 650,
            Variant = ButtonVariant.Primary,
            LeadingSymbol = "▶",
            Text = "Запуск",
            Effect = VectorEffect.CreateShadow(color: "Primary2", offsetY: 30, spread: 80, maxOpacity: 0.3)
        });
        scene.Add(new SvgButton
        {
            X = 2700,
            Y = 7300,
            Width = 1700,
            Height = 650,
            Variant = ButtonVariant.Secondary,
            AccentColor = "Accent1",
            LeadingSymbol = "✓",
            Text = "Готово"
        });
        scene.Add(new SvgButton
        {
            X = 4600,
            Y = 7300,
            Width = 1600,
            Height = 650,
            Variant = ButtonVariant.Outline,
            AccentColor = "Accent3",
            Text = "Сброс"
        });

        // 5. Стрелки с текстовыми подписями на капсулах
        scene.Add(new SvgBox
        {
            X = 9600,
            Y = 2700,
            Width = 5400,
            Height = 4100,
            CornerRadius = 180,
            Fill = "Primary4/4",
            Stroke = "Primary2",
            StrokeWidth = 24
        });
        scene.Add(new SvgHeading
        {
            X = 9600,
            Y = 2700,
            Width = 5400,
            Height = 4100,
            Level = 2,
            Text = "Целевой узел",
            Color = "Primary1",
            HorizontalAlign = TextHorizontalAlign.Center
        });

        scene.Add(new SvgLabeledArrow
        {
            X = 6350,
            Y = 4100,
            X2 = 9450,
            Y2 = 4100,
            Stroke = "Primary2",
            StrokeWidth = 28,
            Label = "Поток данных (HTTP/JSON)",
            BadgeStroke = "Primary2"
        });

        scene.Add(new SvgLabeledArrow
        {
            X = 9450,
            Y = 5400,
            X2 = 6350,
            Y2 = 5400,
            Stroke = "Accent2",
            StrokeWidth = 24,
            StrokeDashArray = "90,60",
            Label = "Обратный отклик",
            LabelColor = "Accent2",
            BadgeStroke = "Accent2"
        });

        return scene.DrawAll();
    }

    public static string Test04()
    {
        var scene = new SvgScene { Width = 16000, Height = 9000 };

        // Корневая сетка на весь холст: Шапка (900) + Основная зона (1*)
        var rootGrid = new SvgGrid
        {
            X = 0,
            Y = 0,
            Width = 16000,
            Height = 9000,
            Padding = 600,
            RowSpacing = 450,
            ColumnSpacing = 500,
            Rows = [900, "1*"],
            Columns = ["1*", "1*"]
        };

        // Заголовок на обе колонки (GridColumnSpan = 2)
        rootGrid.Add(new SvgHeading
        {
            GridRow = 0,
            GridColumn = 0,
            GridColumnSpan = 2,
            Level = 1,
            Text = "Test04: Автоматическая раскладка (Grid, UniformGrid, WrapFlow)",
            ShowUnderline = true,
            AccentColor = "Primary2"
        });

        // --- ЛЕВАЯ ПОЛОВИНА: Стек из UniformGrid (равномерная сетка) и Horizontal WrapFlow ---
        var leftStack = new SvgVStack
        {
            GridRow = 1,
            GridColumn = 0,
            Spacing = 350
        };

        leftStack.Add(new SvgHeading
        {
            LayoutHeight = 400,
            Level = 4,
            Text = "1. SvgUniformGrid (Columns = 3, автоперенос по строкам)",
            ShowAccentBar = true,
            AccentColor = "Accent1"
        });

        var uniformGrid = new SvgUniformGrid
        {
            LayoutHeight = 2400,
            Columns = 3,
            ColumnSpacing = 220,
            RowSpacing = 220
        };

        for (int i = 1; i <= 7; i++)
        {
            uniformGrid.Add(new SvgButton
            {
                Text = $"Ячейка #{i}",
                Variant = i % 2 == 0 ? ButtonVariant.Secondary : ButtonVariant.Primary,
                AccentColor = i % 3 == 0 ? "Accent1" : "Primary2",
                CornerRadius = 110
            });
        }
        leftStack.Add(uniformGrid);

        leftStack.Add(new SvgHeading
        {
            LayoutHeight = 400,
            Level = 4,
            Text = "2. SvgWrapFlow Horizontal (одинаковая высота, адаптивная ширина)",
            ShowAccentBar = true,
            AccentColor = "Accent2"
        });

        var hFlow = new SvgWrapFlow
        {
            LayoutHeight = "1*",
            Orientation = FlowOrientation.Horizontal,
            ItemHeight = 520,
            HorizontalSpacing = 180,
            VerticalSpacing = 180
        };

        string[] tags = ["C# 14", ".NET 10 LTS", "WinUI 3", "SkiaSharp Vector", "LaTeX Math", "Auto Layout", "Zero Raster", "16000×9000"];
        foreach (var tag in tags)
        {
            hFlow.Add(new SvgButton
            {
                Text = tag,
                LeadingSymbol = "#",
                Variant = ButtonVariant.Outline,
                AccentColor = "Accent2",
                Padding = (140, 20)
            });
        }
        leftStack.Add(hFlow);
        rootGrid.Add(leftStack);

        // --- ПРАВАЯ ПОЛОВИНА: Vertical WrapFlow (одинаковая ширина колонки, адаптивная высота) ---
        var rightStack = new SvgVStack
        {
            GridRow = 1,
            GridColumn = 1,
            Spacing = 350
        };

        rightStack.Add(new SvgHeading
        {
            LayoutHeight = 400,
            Level = 4,
            Text = "3. SvgWrapFlow Vertical (одинаковая ширина, высота по тексту)",
            ShowAccentBar = true,
            AccentColor = "Accent4"
        });

        var vFlow = new SvgWrapFlow
        {
            LayoutHeight = "1*",
            Orientation = FlowOrientation.Vertical,
            ItemWidth = 3400,
            HorizontalSpacing = 300,
            VerticalSpacing = 240
        };

        string[] notes =
        [
            "Короткая карточка в одну строку.",
            "Карточка среднего размера: текст автоматически переносится по ширине колонки 3400 и вычисляет нужную высоту.",
            "Длинный многострочный блок описания. Когда высота текущей колонки заканчивается, следующий элемент автоматически переносится в соседнюю колонку справа без перекрытия границ.",
            "Четвертый блок — уже во второй колонке.",
            "Пятый блок с адаптивной высотой по содержимому.",
            "Шестой блок завершает демонстрацию вертикального потока."
        ];

        foreach (var note in notes)
        {
            // Оборачиваем текст в карточку с рамкой: SvgVStack внутри с Auto-высотой!
            var card = new SvgVStack
            {
                LayoutHeight = LayoutSize.Auto,
                Padding = 180,
                Spacing = 100
            };

            // Фоновый прямоугольник можно положить в SvgGrid 1x1 или использовать SvgTextBlock с Padding
            vFlow.Add(new SvgTextBlock
            {
                LayoutHeight = LayoutSize.Auto,
                Padding = 180,
                Text = note,
                Color = "TextPrimary",
                FontSize = 165,
                LineHeight = 1.3
            });
        }

        rightStack.Add(vFlow);
        rootGrid.Add(rightStack);

        scene.Add(rootGrid);
        return scene.DrawAll();
    }
    public static string Test05()
    {
        var scene = new SvgScene { Width = 16000, Height = 9000 };

        var rootGrid = new SvgGrid
        {
            X = 0,
            Y = 0,
            Width = 16000,
            Height = 9000,
            Padding = 550,
            RowSpacing = 400,
            ColumnSpacing = 500,
            Rows = [800, "1*"],
            Columns = ["1.1*", "0.9*"]
        };

        rootGrid.Add(new SvgHeading
        {
            GridRow = 0,
            GridColumn = 0,
            GridColumnSpan = 2,
            Level = 1,
            Text = "Test05: Составные компоненты (SectionCard, Table, Timeline)",
            ShowUnderline = true,
            AccentColor = "Primary2"
        });

        // --- ЛЕВАЯ КОЛОНКА: Карточка с шапкой/подвалом + Таблица с условным форматированием ---
        var leftCol = new SvgVStack { GridRow = 1, GridColumn = 0, Spacing = 400 };

        var sectionCard = new SvgSectionCard
        {
            LayoutHeight = LayoutSize.Auto,
            HeaderText = "Сводка этапа проектирования",
            HeaderBadge = "v1.0 LTS",
            HeaderFill = "Primary1",
            FooterText = "Обновлено автоматически движком DeclarativeSvg",
            Effect = VectorEffect.CreateShadow(offsetY: 45, spread: 100, maxOpacity: 0.16)
        };
        sectionCard.AddBody(new SvgTextBlock
        {
            LayoutHeight = LayoutSize.Auto,
            Text = "Карточка с шапкой и подвалом автоматически вычисляет общую высоту по вложенному контенту.",
            FontSize = 165
        });
        leftCol.Add(sectionCard);

        // Таблица с условным и точечным форматированием
        var table = new SvgTable
        {
            LayoutHeight = LayoutSize.Auto,
            TopCaption = "Таблица показателей (условное и точечное форматирование)",
            BottomCaption = "* Подсветка статусов выполнена через ConditionalFormatter и CellStyles",
            Columns =
            [
                new TableColumn { Header = "Модуль", Width = "1.6*", IsBold = true },
                new TableColumn { Header = "Слои", Width = "0.7*", Align = TextHorizontalAlign.Center },
                new TableColumn { Header = "Статус", Width = "1.1*", Align = TextHorizontalAlign.Center },
                new TableColumn { Header = "Нагрузка", Width = "0.9*", Align = TextHorizontalAlign.Right }
            ],
            Rows =
            [
                ["SvgScene Core", "12", "Готово", "14%"],
                ["LayoutComposer", "8", "Готово", "22%"],
                ["CSharpMath LaTeX", "5", "Внимание", "68%"],
                ["DSL Parser", "0", "В плане", "0%"]
            ],
            FooterRow = ["Итого по ядру", "25", "3 из 4", "26% avg"],
            ConditionalFormatter = (row, col, val) =>
            {
                if (col == 2 && val == "Готово")
                    return new TableCellStyle { Fill = "Accent1/2", TextColor = "Accent1", IsBold = true };
                if (col == 2 && val == "Внимание")
                    return new TableCellStyle { Fill = "Accent2/2", TextColor = "Accent2", IsBold = true };
                return null;
            }
        };
        // Точечное выделение конкретной ячейки (строка 2, столбец 3 -> "68%")
        table.CellStyles[(2, 3)] = new TableCellStyle { Fill = "Accent3/2", TextColor = "Accent3", IsBold = true };

        leftCol.Add(table);
        rootGrid.Add(leftCol);

        // --- ПРАВАЯ КОЛОНКА: Вертикальный таймлайн ---
        var rightCol = new SvgVStack { GridRow = 1, GridColumn = 1, Spacing = 300 };
        rightCol.Add(new SvgHeading
        {
            LayoutHeight = LayoutSize.Auto,
            Level = 4,
            Text = "Хронология развития библиотеки (SvgTimeline)",
            ShowAccentBar = true,
            AccentColor = "Accent4"
        });

        rightCol.Add(new SvgTimeline
        {
            LayoutHeight = "1*",
            Orientation = FlowOrientation.Vertical,
            Items =
            [
                new TimelineItem
                {
                    DateOrStep = "ШАГ 01",
                    Title = "Векторное ядро и палитра",
                    Description = "Базовые примитивы, 6 уровней прозрачности и многослойные векторные тени.",
                    AccentColor = "Primary2"
                },
                new TimelineItem
                {
                    DateOrStep = "ШАГ 02",
                    Title = "Движок автокомпоновки",
                    Description = "Стеки, сетки с долями, равномерная сетка и потоки с автопереносом.",
                    AccentColor = "Accent1"
                },
                new TimelineItem
                {
                    DateOrStep = "ШАГ 03 (ТЕКУЩИЙ)",
                    Title = "Составные компоненты",
                    Description = "Карточки с шапкой/подвалом, таблицы с условным форматированием и таймлайны.",
                    AccentColor = "Accent4",
                    IsHighlighted = true
                },
                new TimelineItem
                {
                    DateOrStep = "ШАГ 04",
                    Title = "Текстовый DSL-парсер",
                    Description = "Генерация всей сцены напрямую из декларативного текстового описания.",
                    AccentColor = "Secondary2"
                }
            ]
        });

        rootGrid.Add(rightCol);
        scene.Add(rootGrid);
        return scene.DrawAll();
    }
    public static string Test06()
    {
        var scene = new SvgScene { Width = 16000, Height = 9000 };

        var root = new SvgVStack
        {
            X = 0,
            Y = 0,
            Width = 16000,
            Height = 9000,
            Padding = 550,
            Spacing = 450
        };

        root.Add(new SvgHeading
        {
            LayoutHeight = LayoutSize.Auto,
            Level = 1,
            Text = "Test06: KPI-панель, Выноски (Callout) и Умные соединители (SvgConnector)",
            ShowUnderline = true,
            AccentColor = "Primary2"
        });

        // 1. Горизонтальная KPI-панель на 4 карточки
        var kpiPanel = new SvgKpiPanel
        {
            LayoutHeight = 2000,
            Orientation = FlowOrientation.Horizontal,
            Spacing = 350
        };

        kpiPanel.AddCard(new SvgKpiCard
        {
            Id = "kpi1",
            Title = "Активные узлы",
            Value = "1 284",
            TrendText = "+18.4%",
            IsPositiveTrend = true,
            Subtitle = "План квартала выполнен на 82%",
            Progress = 0.82,
            AccentColor = "Accent1",
            Effect = VectorEffect.CreateShadow(offsetY: 35, spread: 80, maxOpacity: 0.14)
        });

        kpiPanel.AddCard(new SvgKpiCard
        {
            Id = "kpi2",
            Title = "Скорость рендера",
            Value = "14 мс",
            TrendText = "-32.0%",
            IsPositiveTrend = true,
            Subtitle = "Чистый вектор без растеризации",
            Progress = 0.94,
            AccentColor = "Primary2",
            Effect = VectorEffect.CreateShadow(offsetY: 35, spread: 80, maxOpacity: 0.14)
        });

        kpiPanel.AddCard(new SvgKpiCard
        {
            Id = "kpi3",
            Title = "Нагрузка памяти",
            Value = "68%",
            TrendText = "+9.2%",
            IsPositiveTrend = false,
            Subtitle = "Рекомендуется оптимизация кэша",
            Progress = 0.68,
            AccentColor = "Accent2",
            Effect = VectorEffect.CreateShadow(offsetY: 35, spread: 80, maxOpacity: 0.14)
        });

        kpiPanel.AddCard(new SvgKpiCard
        {
            Id = "kpi4",
            Title = "Покрытие тестами",
            Value = "6 / 6",
            TrendText = "100%",
            IsPositiveTrend = true,
            Subtitle = "Все стенды прошли проверку",
            Progress = 1.0,
            AccentColor = "Accent4",
            Effect = VectorEffect.CreateShadow(offsetY: 35, spread: 80, maxOpacity: 0.14)
        });

        root.Add(kpiPanel);

        // 2. Нижняя часть: Сетка 2x2 из выносок SvgCallout с разными сторонами полосы
        var calloutsGrid = new SvgGrid
        {
            LayoutHeight = "1*",
            Columns = ["1*", "1*"],
            Rows = ["1*", "1*"],
            ColumnSpacing = 1400, // Оставляем место в центре для ортогональных соединителей
            RowSpacing = 550
        };

        calloutsGrid.Add(new SvgCallout
        {
            Id = "calloutInfo",
            GridRow = 0,
            GridColumn = 0,
            Variant = CalloutVariant.Info,
            BarSide = CalloutBarSide.Left,
            Title = "Информационная выноска (Left Bar)",
            Text = "Акцентная полоса слева, мягкая полупрозрачная заливка и автоматическая иконка."
        });

        calloutsGrid.Add(new SvgCallout
        {
            Id = "calloutSuccess",
            GridRow = 0,
            GridColumn = 1,
            Variant = CalloutVariant.Success,
            BarSide = CalloutBarSide.Top,
            Title = "Успешное завершение (Top Bar)",
            Text = "Полоса сверху превращает выноску в акцентную карточку статуса."
        });

        calloutsGrid.Add(new SvgCallout
        {
            Id = "calloutWarning",
            GridRow = 1,
            GridColumn = 0,
            Variant = CalloutVariant.Warning,
            BarSide = CalloutBarSide.Right,
            Title = "Предупреждение (Right Bar)",
            Text = "Полоса справа удобна для выравнивания вдоль центральной оси схемы."
        });

        calloutsGrid.Add(new SvgCallout
        {
            Id = "calloutDanger",
            GridRow = 1,
            GridColumn = 1,
            Variant = CalloutVariant.Danger,
            BarSide = CalloutBarSide.Bottom,
            Title = "Критическое уведомление (Bottom Bar)",
            Text = "Нижняя полоса выделяет итоговый или блокирующий статус."
        });

        root.Add(calloutsGrid);
        scene.Add(root);

        // 3. Умные соединители по Id (автоматически находят блоки после раскладки)
        scene.Add(new SvgConnector
        {
            FromId = "calloutInfo",
            ToId = "calloutSuccess",
            Stroke = "Primary2",
            EndArrow = true,
            Label = "Переход 1 → 2"
        });

        scene.Add(new SvgConnector
        {
            FromId = "calloutSuccess",
            ToId = "calloutDanger",
            Stroke = "Accent1",
            EndArrow = true,
            StartArrow = true,
            Label = "Двусторонняя связь"
        });

        scene.Add(new SvgConnector
        {
            FromId = "calloutWarning",
            ToId = "calloutDanger",
            Stroke = "Accent2",
            StrokeDashArray = "90,60",
            EndArrow = true,
            Label = "Эскалация"
        });

        return scene.DrawAll();
    }

}
