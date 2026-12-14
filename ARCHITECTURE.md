# Архитектура и план развития (Architecture & Roadmap)

## 1. Текущая структура проекта

```text
DeclarativeSvg/
├── AGENTS.md
├── ARCHITECTURE.md
├── DeclarativeSvg.Core/                  # Кроссплатформенное ядро (.NET 10)
│   ├── Abstractions/
│   │   ├── ISvgElement.cs                # Единый интерфейс (X, Y, Width, Height, Margin, Padding, CornerRadius, ZIndex, Layout*, MeasureDesiredSize, ArrangeLayout)
│   │   └── SvgElementBase.cs             # Базовый класс (расчет ContentX/Y/Width/Height, Fmt, Effect, базовая реализация раскладки)
│   ├── Styling/
│   │   ├── ColorPalette.cs               # Семантическая палитра (Primary1..4, Secondary1..4, Accent1..4, Surface...) + 6 уровней прозрачности (/1../6 -> #RRGGBBAA)
│   │   ├── Thickness.cs                  # readonly record struct для Margin и Padding с неявным приведением из double и кортежей
│   │   ├── VectorEffect.cs               # Конфигурация векторных эффектов (Shadow, Glow) и фабрики CreateShadow/CreateGlow
│   │   └── VectorEffectRenderer.cs       # Генератор многослойных векторных теней и свечения для прямоугольников, эллипсов и линий
│   ├── Scene/
│   │   ├── SvgBuildContext.cs            # Контекст сборки XML (пространство имен SVG, реестр <defs>, ColorPalette, словарь абсолютных координат _absoluteBounds)
│   │   ├── SvgGroup.cs                   # Составной контейнер (Composite) со сдвигом локальных координат на (X + Padding.Left, Y + Padding.Top)
│   │   └── SvgScene.cs                   # Сцена 16000x9000: запуск ArrangeLayout(), регистрация абсолютных границ по Id, сортировка по ZIndex, DrawAll()
│   ├── Elements/                         # Базовые и специализированные векторные примитивы
│   │   ├── SvgBox.cs                     # Прямоугольник (заливка, обводка, пунктир, CornerRadius, VectorEffect)
│   │   ├── SvgRoundedBox.cs              # Прямоугольник с индивидуальным скруглением каждого угла (CornerRadii: TopOnly, BottomOnly, LeftOnly, RightOnly)
│   │   ├── SvgEllipse.cs                 # Круг / эллипс, вписанный в прямоугольник с учетом Padding (VectorEffect)
│   │   ├── SvgLine.cs                    # Отрезок / стрелка (по диагонали/центру прямоугольника или X2/Y2, StartArrow/EndArrow, VectorEffect)
│   │   ├── SvgPolyline.cs                # Ломаная / замкнутый контур с автоскруглением изломов (CornerRadius) и стрелками
│   │   ├── SvgPolygon.cs                 # Многоугольники (Diamond, TriangleUp/Down, Hexagon, Octagon, Star5, Regular)
│   │   ├── SvgTextBlock.cs               # Многострочный текст с точным переносом слов через SKFont.MeasureText, выравниванием и обрезкой
│   │   ├── SvgFramedTextBox.cs           # Наследник SvgTextBlock с фоновой подложкой, рамкой, индивидуальным скруглением и VectorEffect
│   │   ├── SvgHeading.cs                 # Заголовки уровней 1..8 с опциональной нижней линией или левой акцентной полосой
│   │   ├── SvgButton.cs                  # Кнопка / бейдж (Primary, Secondary, Outline) с опциональным символом и автоизмерением ширины
│   │   ├── SvgCheckBox.cs                # Векторный флажок (CheckBox) и радио-переключатель (RadioButton) с многострочной подписью
│   │   ├── SvgLabeledArrow.cs            # Стрелка с текстовой подписью на капсуле-подложке
│   │   └── SvgLatex.cs                   # Векторный рендеринг формул LaTeX через CSharpMath.SkiaSharp -> SKSvgCanvas (<path>)
│   ├── Layout/                           # Движок автоматической компоновки (Measure -> Arrange)
│   │   ├── LayoutSize.cs                 # Структура размеров: Fixed, Star (1*, 2.5*), Auto, Stretch
│   │   ├── SvgLayoutContainer.cs         # Базовый контейнер раскладки (наследник SvgGroup с автовызовом ArrangeLayout)
│   │   ├── SvgVStack.cs                  # Вертикальный стек с интервалом Spacing, долями * и Auto
│   │   ├── SvgHStack.cs                  # Горизонтальный ряд с интервалом Spacing, долями * и Auto
│   │   ├── SvgGrid.cs                    # Модульная сетка с колонками/строками (Fixed, Star, Auto) и объединением ячеек (RowSpan/ColumnSpan)
│   │   ├── SvgUniformGrid.cs             # Равномерная автосетка одинаковых ячеек с переносом по лимиту Columns или Rows
│   │   └── SvgWrapFlow.cs                # Адаптивный поток с переносом: Horizontal (одинаковая высота, ширина по контенту) и Vertical (одинаковая ширина, высота по контенту)
│   ├── Components/                       # Сложные составные компоненты
│   │   ├── SvgCard.cs                    # Универсальная карточка-контейнер на базе SvgVStack с фоном, рамкой и Auto-высотой
│   │   ├── SvgSectionCard.cs             # Карточка с опциональной шапкой (заголовок + бейдж), телом и подвалом
│   │   ├── SvgTable.cs                   # Таблица: верхняя/нижняя подписи, заголовки, чередование строк, подвал итогов, условное и точечное (row, col) форматирование
│   │   ├── SvgTimeline.cs                # Вертикальный и горизонтальный таймлайн с осью, узлами-маркерами и карточками событий
│   │   ├── SvgCallout.cs                 # Выноска / алерт (Info, Success, Warning, Danger) с акцентной полосой (Left/Right/Top/Bottom) и иконкой
│   │   ├── SvgKpiCard.cs                 # Карточка метрики: крупное значение, бейдж тренда (+18.4%), подпись и векторный мини-прогрессбар
│   │   ├── SvgKpiPanel.cs                # Панель KPI, объединяющая набор SvgKpiCard в горизонтальный или вертикальный стек
│   │   └── SvgConnector.cs               # Умный ортогональный соединитель со скруглением поворотов, стрелками и бейджем, связывающий блоки по FromId/ToId
│   ├── Demo/
│   │   └── DemoScenes.cs                 # Тестовые стенды Test01..Test06
│   ├── RenderedScene.cs                  # Инкапсулированная сцена Skia (камера Zoom/PanX/PanY, FitToViewport, RenderTo, Dispose)
│   └── SvgEngine.cs                      # Фасад библиотеки: маршрутизация команд/деклараций и компиляция SVG в RenderedScene
│
└── DeclarativeSvg.Viewer/                # Приложение просмотра (WinUI 3 Packaged)
    ├── MainWindow.xaml                   # Развернутое окно: верхний CommandBar, левая панель (10%), GridSplitter, правый SKXamlCanvas (90%)
    └── MainWindow.xaml.cs                # Зум колесом относительно курсора, перенос зажатым колесом мыши с учетом RasterizationScale, кнопка автофита
```

## 2. Текущие демонстрационные стенды (`DemoScenes`)
- **`Test01`:** Базовые примитивы (`SvgBox`, `SvgTextBlock`, `SvgEllipse`, `SvgLine`), палитра с прозрачностью `/1..6`, многослойные векторные тени и свечение, обрезка по краю холста.
- **`Test02`:** Векторные формулы LaTeX (`SvgLatex`), многоугольники (`SvgPolygon`), ортогональная ломаная со скруглением поворотов (`SvgPolyline`).
- **`Test03`:** Заголовки уровней 1–8 (`SvgHeading`), карточки с скруглением только верхних/нижних углов (`SvgRoundedBox`), флажки и радиокнопки (`SvgCheckBox`), кнопки (`SvgButton`), стрелки с подписями (`SvgLabeledArrow`).
- **`Test04`:** Автоматическая раскладка без ручных координат (`SvgGrid`, `SvgVStack`, `SvgUniformGrid`, `SvgWrapFlow` Horizontal и Vertical с `SvgFramedTextBox`).
- **`Test05`:** Составные компоненты (`SvgSectionCard` с шапкой/бейджем/подвалом, `SvgTable` с условным и точечным форматированием, вертикальный `SvgTimeline`).
- **`Test06`:** Дашборд с `SvgKpiPanel` (`SvgKpiCard` с прогрессбарами), сеткой выносок `SvgCallout` (4 варианта и 4 стороны полосы) и умными соединителями `SvgConnector` по `Id`.

## 3. План дальнейшего развития (Roadmap)

### Этап 1: Проектирование синтаксиса деклараций и парсер (`Parsing/`)
- **Цель:** Генерировать `SvgScene` напрямую из текстового описания в левой панели WinUI 3 без написания C#-кода.
- **Задачи:**
  - Определить лаконичный и человекочитаемый формат декларации (например, структурированный DSL с отступами / YAML или JSON-схема), отражающий иерархию контейнеров (`VStack`, `HStack`, `Grid`, `UniformGrid`, `WrapFlow`) и компонентов (`Card`, `SectionCard`, `Table`, `Timeline`, `Callout`, `KpiPanel`, `Connector`, `Latex` и др.).
  - Реализовать парсер в `DeclarativeSvg.Core/Parsing/` с поддержкой:
    - настройки параметров холста и переопределения токенов `ColorPalette` в шапке документа;
    - краткой записи отступов (`Padding`, `Margin`), размеров (`Fixed`, `Star` `*`, `Auto`), цветов с прозрачностью (`Primary1/2`) и эффектов (`Shadow`, `Glow`);
    - понятной диагностики ошибок (номер строки, имя неизвестного свойства/элемента) с безопасным отображением сообщения об ошибке на холсте или в UI.
  - Добавить демосцену `Test07` с комплексным примером декларативного описания.

### Этап 2: Доработка функционала просмотрщика (`DeclarativeSvg.Viewer`)
- **Цель:** Превратить окно просмотра в полноценный инструмент работы со схемами.
- **Задачи:**
  - **Экспорт результата (кнопка «Экспорт»):**
    - Сохранение чистого векторного `.svg` файла на диск (через `FileSavePicker`).
    - Экспорт в растровый `.png` высокого разрешения (например, `3840×2160` или полные `16000×9000`) через рендеринг `RenderedScene` в `SKBitmap` внутри `DeclarativeSvg.Core`.
  - **Работа с файлами (кнопка «Открыть»):**
    - Загрузка текстовых файлов деклараций с диска и опциональный режим `FileSystemWatcher` (автоперерисовка холста при сохранении файла во внешнем редакторе вроде VS Code).
  - **Улучшение UX редактора:**
    - Выпадающий список быстрого выбора демосцен (`Test01..Test07`) в `CommandBar`.
    - Строка состояния внизу окна с отображением текущего масштаба (%), координат курсора в системе `16000×9000` и статуса/ошибок парсинга.
    - Горячие клавиши (`Ctrl+Enter` — отрисовать, `Ctrl+0` — автофит, `Ctrl+S` — экспорт).

### Этап 3: Расширение библиотеки компонентов (опционально по мере необходимости)
- **Графики и диаграммы данных (`Charts/`):** Векторные столбчатые диаграммы (`SvgBarChart`), линейные графики (`SvgLineChart`) и кольцевые диаграммы (`SvgDonutChart`) на базе существующих примитивов и палитры.
