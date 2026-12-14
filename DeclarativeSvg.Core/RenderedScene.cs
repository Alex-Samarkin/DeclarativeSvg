using System;
using SkiaSharp;
using Svg.Skia;

namespace DeclarativeSvg.Core;

public sealed class RenderedScene : IDisposable
{
    private readonly SKSvg _svg;
    private bool _disposed;
    private bool _needsInitialFit = true;

    public float Zoom { get; private set; } = 1.0f;
    public float PanX { get; private set; }
    public float PanY { get; private set; }

    internal RenderedScene(SKSvg svg)
    {
        _svg = svg;
    }

    // Автофит: вписывает картинку в текущие размеры холста по центру
    public void FitToViewport(int viewportWidth, int viewportHeight, float paddingFactor = 0.9f)
    {
        var picture = _svg.Picture;
        if (picture is null || viewportWidth <= 0 || viewportHeight <= 0) return;

        var bounds = picture.CullRect;
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        float scaleX = viewportWidth / bounds.Width;
        float scaleY = viewportHeight / bounds.Height;
        Zoom = Math.Min(scaleX, scaleY) * paddingFactor;

        PanX = (viewportWidth - bounds.Width * Zoom) / 2f;
        PanY = (viewportHeight - bounds.Height * Zoom) / 2f;
        _needsInitialFit = false;
    }

    // Масштабирование колесом мыши относительно точки курсора (в физических пикселях)
    public void ZoomAt(float factor, float pivotX, float pivotY)
    {
        float newZoom = Math.Clamp(Zoom * factor, 0.05f, 50f);
        float actualFactor = newZoom / Zoom;

        PanX = pivotX - (pivotX - PanX) * actualFactor;
        PanY = pivotY - (pivotY - PanY) * actualFactor;
        Zoom = newZoom;
    }

    // Сдвиг холста мышью (в физических пикселях)
    public void PanBy(float deltaX, float deltaY)
    {
        PanX += deltaX;
        PanY += deltaY;
    }

    public void RenderTo(SKCanvas canvas, int viewportWidth, int viewportHeight)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        canvas.Clear(SKColors.Transparent);

        var picture = _svg.Picture;
        if (picture is null) return;

        // При первой отрисовке автоматически подгоняем масштаб под окно
        if (_needsInitialFit)
        {
            FitToViewport(viewportWidth, viewportHeight);
        }

        canvas.Save();
        canvas.Translate(PanX, PanY);
        canvas.Scale(Zoom);
        canvas.DrawPicture(picture);
        canvas.Restore();
    }

    public void CopyCameraFrom(RenderedScene? previous)
    {
        if (previous is null || previous._disposed) return;

        Zoom = previous.Zoom;
        PanX = previous.PanX;
        PanY = previous.PanY;
        _needsInitialFit = false;
    }


    public void Dispose()
    {
        if (_disposed) return;
        _svg.Dispose();
        _disposed = true;
    }
}
