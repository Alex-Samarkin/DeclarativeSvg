using System.Xml.Linq;
using DeclarativeSvg.Core.Scene;
using DeclarativeSvg.Core.Styling;

namespace DeclarativeSvg.Core.Abstractions;

using DeclarativeSvg.Core.Layout;

public interface ISvgElement
{
    string? Id { get; }

    // Позиция и габариты прямоугольника
    double X { get; set; }
    double Y { get; set; }
    double Width { get; set; }
    double Height { get; set; }

    // Внешние поля и внутренние отступы
    Thickness Margin { get; set; }
    Thickness Padding { get; set; }

    // Скругления
    double CornerRadius { get; set; }


    // Порядок наложения и видимость
    int ZIndex { get; set; }
    bool Visible { get; set; }

    // Параметры для автоматической раскладки (LayoutComposer)
    LayoutSize LayoutWidth { get; set; }
    LayoutSize LayoutHeight { get; set; }
    int GridRow { get; set; }
    int GridColumn { get; set; }
    int GridRowSpan { get; set; }
    int GridColumnSpan { get; set; }

    // Измерение желаемого размера по содержимому и применение раскладки
    (double Width, double Height) MeasureDesiredSize(double availableWidth, double availableHeight);
    void ArrangeLayout();


    XElement? BuildSvg(SvgBuildContext context);
}
