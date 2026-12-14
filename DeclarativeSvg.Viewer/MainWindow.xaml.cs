using System;
using System.Linq;
using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using SkiaSharp.Views.Windows;
using Windows.ApplicationModel.DataTransfer;
using Windows.Foundation;
using Windows.System;
using DeclarativeSvg.Core;
using DeclarativeSvg.Core.Parsing;
using DeclarativeSvg.Core.Styling;

namespace DeclarativeSvg.Viewer;

public sealed partial class MainWindow : Window
{
    private readonly SvgEngine _engine = new();
    private RenderedScene? _currentScene;

    private bool _isPanning;
    private Point _lastPointerPos;
    private bool _suppressCompletion;

    public MainWindow()
    {
        this.InitializeComponent();

        if (this.AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.Maximize();
        }

        // Инициализация каталогов палитр, типографики и рецептов
        PalettesList.ItemsSource = PalettePresets.All.ToList();
        TypographyList.ItemsSource = TypographyTheme.All.ToList();
        RefreshRecipesList(hasSelection: false);

        this.Closed += (_, _) => _currentScene?.Dispose();

        // Стартовый шаблон слайда при запуске
        DeclarationInput.Text =
            "---\n" +
            "theme: \"NordicSlate\"\n" +
            "typography: \"ModernUI\"\n" +
            "layout: VStack(padding=600, spacing=400)\n" +
            "---\n\n" +
            "# Новый слайд DeclarativeSvg\n\n" +
            "// Выделите этот текст или вставьте рецепт из панели выше\n" +
            "::: Card(shadow=true)\n" +
            "  Нажмите Ctrl+Enter или кнопку «Отрисовать», чтобы обновить схему.\n" +
            ":::";

        LoadScene(DeclarationInput.Text);
    }

    public void LoadScene(string declaration)
    {
        string svgMarkup = _engine.BuildSvg(declaration);

        var nextScene = _engine.Compile(svgMarkup);
        nextScene.CopyCameraFrom(_currentScene);
        _currentScene?.Dispose();
        _currentScene = nextScene;

        SvgCanvas.Invalidate();
    }

    private void OnPaintSurface(object sender, SKPaintSurfaceEventArgs e)
    {
        _currentScene?.RenderTo(e.Surface.Canvas, e.Info.Width, e.Info.Height);
    }

    // --- Автофит и навигация мышью (колесо: зум, зажатое колесо: перенос) ---
    private void OnFitClick(object sender, RoutedEventArgs e)
    {
        if (_currentScene is null) return;

        float scale = (float)(CanvasContainer.XamlRoot?.RasterizationScale ?? 1.0);
        int width = (int)(CanvasContainer.ActualWidth * scale);
        int height = (int)(CanvasContainer.ActualHeight * scale);

        _currentScene.FitToViewport(width, height);
        SvgCanvas.Invalidate();
    }

    private void OnCanvasPointerWheelChanged(object sender, PointerRoutedEventArgs e)
    {
        if (_currentScene is null) return;

        var point = e.GetCurrentPoint(CanvasContainer);
        int delta = point.Properties.MouseWheelDelta;
        if (delta == 0) return;

        float dpiScale = (float)(CanvasContainer.XamlRoot?.RasterizationScale ?? 1.0);
        float pivotX = (float)point.Position.X * dpiScale;
        float pivotY = (float)point.Position.Y * dpiScale;

        float zoomFactor = delta > 0 ? 1.15f : 1f / 1.15f;
        _currentScene.ZoomAt(zoomFactor, pivotX, pivotY);

        SvgCanvas.Invalidate();
        e.Handled = true;
    }

    private void OnCanvasPointerPressed(object sender, PointerRoutedEventArgs e)
    {
        var point = e.GetCurrentPoint(CanvasContainer);
        if (!point.Properties.IsMiddleButtonPressed) return;

        _isPanning = true;
        _lastPointerPos = point.Position;
        CanvasContainer.CapturePointer(e.Pointer);
        e.Handled = true;
    }

    private void OnCanvasPointerMoved(object sender, PointerRoutedEventArgs e)
    {
        if (!_isPanning || _currentScene is null) return;

        var point = e.GetCurrentPoint(CanvasContainer);
        if (!point.Properties.IsMiddleButtonPressed)
        {
            _isPanning = false;
            CanvasContainer.ReleasePointerCapture(e.Pointer);
            return;
        }

        var currentPos = point.Position;
        float dpiScale = (float)(CanvasContainer.XamlRoot?.RasterizationScale ?? 1.0);

        float dx = (float)(currentPos.X - _lastPointerPos.X) * dpiScale;
        float dy = (float)(currentPos.Y - _lastPointerPos.Y) * dpiScale;

        _lastPointerPos = currentPos;
        _currentScene.PanBy(dx, dy);

        SvgCanvas.Invalidate();
        e.Handled = true;
    }

    private void OnCanvasPointerReleased(object sender, PointerRoutedEventArgs e)
    {
        if (!_isPanning) return;

        _isPanning = false;
        CanvasContainer.ReleasePointerCapture(e.Pointer);
        e.Handled = true;
    }
    // --- Каталог рецептов, палитр и типографики ---
    private void RefreshRecipesList(bool hasSelection)
    {
        var ordered = hasSelection
            ? RecipeCatalog.All.OrderByDescending(r => r.Kind == RecipeKind.WrapSelection).ToList()
            : RecipeCatalog.All.Where(r => r.Kind == RecipeKind.InsertSnippet).ToList();

        RecipesList.ItemsSource = ordered;
        EditorHintLabel.Text = hasSelection
            ? $"Выделено символов: {DeclarationInput.SelectionLength} — кликните или перетащите рецепт"
            : "Markdown DSL (вставка в курсор или выделите абзацы)";
    }

    private void OnEditorSelectionChanged(object sender, RoutedEventArgs e)
    {
        RefreshRecipesList(DeclarationInput.SelectionLength > 0);
    }

    private void OnRecipeItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is SlideRecipe recipe)
        {
            ApplyRecipeToEditor(recipe);
        }
    }

    private void OnRecipeDragStarting(UIElement sender, DragStartingEventArgs args)
    {
        if (sender is FrameworkElement fe && fe.DataContext is SlideRecipe recipe)
        {
            args.Data.Properties["Recipe"] = recipe;
            args.Data.SetText(recipe.Title);
        }
    }

    private void OnEditorDragOver(object sender, DragEventArgs e)
    {
        e.AcceptedOperation = DataPackageOperation.Copy;
    }

    private void OnEditorDrop(object sender, DragEventArgs e)
    {
        if (e.DataView.Properties.TryGetValue("Recipe", out var obj) && obj is SlideRecipe recipe)
        {
            ApplyRecipeToEditor(recipe);
        }
    }

    private void ApplyRecipeToEditor(SlideRecipe recipe)
    {
        string text = DeclarationInput.Text ?? string.Empty;
        int start = Math.Clamp(DeclarationInput.SelectionStart, 0, text.Length);
        int length = Math.Clamp(DeclarationInput.SelectionLength, 0, text.Length - start);

        _suppressCompletion = true;
        try
        {
            if (recipe.Kind == RecipeKind.WrapSelection && length > 0)
            {
                string selected = text.Substring(start, length);
                string wrapped = RecipeCatalog.ApplyWrapRecipe(recipe, selected);
                DeclarationInput.Text = text.Remove(start, length).Insert(start, wrapped);
                DeclarationInput.SelectionStart = start + wrapped.Length;
            }
            else
            {
                string snippet = "\n" + recipe.TemplateCode + "\n";
                DeclarationInput.Text = text.Insert(start, snippet);
                DeclarationInput.SelectionStart = start + snippet.Length;
            }
        }
        finally
        {
            _suppressCompletion = false;
        }

        LoadScene(DeclarationInput.Text);
    }

    private void OnPaletteItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is PalettePresetInfo palette)
        {
            SetFrontmatterOption("theme", $"\"{palette.Name}\"");
            LoadScene(DeclarationInput.Text);
        }
    }

    private void OnTypographyItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is TypographyTheme typo)
        {
            SetFrontmatterOption("typography", $"\"{typo.Name}\"");
            LoadScene(DeclarationInput.Text);
        }
    }

    private void SetFrontmatterOption(string key, string value)
    {
        string text = (DeclarationInput.Text ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n');
        _suppressCompletion = true;
        try
        {
            if (text.StartsWith("---\n"))
            {
                int endIdx = text.IndexOf("\n---", 4, StringComparison.Ordinal);
                if (endIdx > 0)
                {
                    string header = text[4..endIdx];
                    var lines = header.Split('\n').ToList();
                    int existingIdx = lines.FindIndex(l => l.TrimStart().StartsWith($"{key}:", StringComparison.OrdinalIgnoreCase));
                    if (existingIdx >= 0)
                        lines[existingIdx] = $"{key}: {value}";
                    else
                        lines.Insert(0, $"{key}: {value}");

                    DeclarationInput.Text = "---\n" + string.Join("\n", lines) + text[endIdx..];
                    return;
                }
            }

            DeclarationInput.Text = $"---\n{key}: {value}\nlayout: VStack(padding=600, spacing=400)\n---\n\n{text}";
        }
        finally
        {
            _suppressCompletion = false;
        }
    }
    // --- Smart-автодополнение (IntelliSense Popup) и горячие клавиши ---
    private void OnEditorTextChanged(object sender, TextChangedEventArgs e)
    {
        if (_suppressCompletion) return;
        UpdateSmartCompletion();
    }

    private void UpdateSmartCompletion(bool forceOpen = false)
    {
        string text = DeclarationInput.Text ?? string.Empty;
        int caret = DeclarationInput.SelectionStart;

        var items = SmartCompletionProvider.GetCompletions(text, caret);
        if (items.Count == 0 && !forceOpen)
        {
            CompletionPopup.IsOpen = false;
            return;
        }

        if (items.Count > 0)
        {
            CompletionList.ItemsSource = items;
            CompletionList.SelectedIndex = 0;

            var rect = DeclarationInput.GetRectFromCharacterIndex(caret, false);
            CompletionPopup.HorizontalOffset = Math.Max(0, rect.X);
            CompletionPopup.VerticalOffset = Math.Max(20, rect.Y + rect.Height + 4);
            CompletionPopup.IsOpen = true;
        }
    }

    private void OnEditorPreviewKeyDown(object sender, KeyRoutedEventArgs e)
    {
        var ctrlState = InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Control);
        bool isCtrlDown = ctrlState.HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);

        // Ctrl + Enter -> мгновенная отрисовка слайда
        if (isCtrlDown && e.Key == VirtualKey.Enter)
        {
            CompletionPopup.IsOpen = false;
            LoadScene(DeclarationInput.Text);
            e.Handled = true;
            return;
        }

        // Ctrl + Space -> принудительный вызов Smart-подсказок
        if (isCtrlDown && e.Key == VirtualKey.Space)
        {
            UpdateSmartCompletion(forceOpen: true);
            e.Handled = true;
            return;
        }

        if (!CompletionPopup.IsOpen) return;

        if (e.Key == VirtualKey.Down)
        {
            if (CompletionList.SelectedIndex < CompletionList.Items.Count - 1)
                CompletionList.SelectedIndex++;
            CompletionList.ScrollIntoView(CompletionList.SelectedItem);
            e.Handled = true;
        }
        else if (e.Key == VirtualKey.Up)
        {
            if (CompletionList.SelectedIndex > 0)
                CompletionList.SelectedIndex--;
            CompletionList.ScrollIntoView(CompletionList.SelectedItem);
            e.Handled = true;
        }
        else if (e.Key is VirtualKey.Tab or VirtualKey.Enter)
        {
            if (CompletionList.SelectedItem is CompletionItem selected)
            {
                AcceptCompletion(selected);
                e.Handled = true;
            }
        }
        else if (e.Key == VirtualKey.Escape)
        {
            CompletionPopup.IsOpen = false;
            e.Handled = true;
        }
    }

    private void OnCompletionItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is CompletionItem item)
        {
            AcceptCompletion(item);
        }
    }

    private void AcceptCompletion(CompletionItem item)
    {
        string text = DeclarationInput.Text ?? string.Empty;
        int caret = Math.Clamp(DeclarationInput.SelectionStart, 0, text.Length);

        int tokenStart = caret;
        while (tokenStart > 0 && (char.IsLetterOrDigit(text[tokenStart - 1]) || text[tokenStart - 1] == '_'))
        {
            tokenStart--;
        }

        _suppressCompletion = true;
        try
        {
            string updated = text.Remove(tokenStart, caret - tokenStart).Insert(tokenStart, item.InsertText);
            DeclarationInput.Text = updated;
            int newCaret = Math.Max(0, tokenStart + item.InsertText.Length - item.CaretBackOffset);
            DeclarationInput.SelectionStart = newCaret;
            DeclarationInput.Focus(FocusState.Programmatic);
        }
        finally
        {
            _suppressCompletion = false;
        }

        CompletionPopup.IsOpen = false;
    }

    // --- Кнопки верхнего меню ---
    private void OnRenderClick(object sender, RoutedEventArgs e)
    {
        CompletionPopup.IsOpen = false;
        LoadScene(DeclarationInput.Text);
    }

    private void OnClearClick(object sender, RoutedEventArgs e)
    {
        CompletionPopup.IsOpen = false;
        DeclarationInput.Text = string.Empty;
        _currentScene?.Dispose();
        _currentScene = null;
        SvgCanvas.Invalidate();
    }

    private void OnOpenClick(object sender, RoutedEventArgs e)
    {
        // Заглушка для открытия .md файла с диска
    }

    private void OnExportClick(object sender, RoutedEventArgs e)
    {
        // Заглушка для экспорта результата в .svg / .png
    }
}
