using System.Xml.Linq;
using DeclarativeSvg.Core.Scene;
using DeclarativeSvg.Core.Styling;

namespace DeclarativeSvg.Core.Elements;

public class SvgFramedTextBox : SvgTextBlock
{
    public string Fill { get; set; } = "Surface";
    public string Stroke { get; set; } = "Border";
    public double StrokeWidth { get; set; } = 20;
    public string? StrokeDashArray { get; set; }
    public CornerRadii? CustomRadii { get; set; }

    public SvgFramedTextBox()
    {
        CornerRadius = 120;
        Padding = 180;
        LineHeight = 1.3;
    }

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible || Width <= 0 || Height <= 0) return null;

        var ns = SvgBuildContext.Ns;
        var wrapper = new XElement(ns + "g");
        ApplyCommonAttributes(wrapper);

        // 1. Фоновая подложка с рамкой и векторным эффектом
        XElement? boxNode = CustomRadii.HasValue
            ? new SvgRoundedBox
            {
                X = X,
                Y = Y,
                Width = Width,
                Height = Height,
                Radii = CustomRadii.Value,
                Fill = Fill,
                Stroke = Stroke,
                StrokeWidth = StrokeWidth,
                StrokeDashArray = StrokeDashArray,
                Effect = Effect
            }.BuildSvg(context)
            : new SvgBox
            {
                X = X,
                Y = Y,
                Width = Width,
                Height = Height,
                CornerRadius = CornerRadius,
                Fill = Fill,
                Stroke = Stroke,
                StrokeWidth = StrokeWidth,
                StrokeDashArray = StrokeDashArray,
                Effect = Effect
            }.BuildSvg(context);

        if (boxNode is not null)
        {
            wrapper.Add(boxNode);
        }

        // 2. Текст поверх подложки (используем базовый SvgTextBlock)
        var textNode = base.BuildSvg(context);
        if (textNode is not null)
        {
            // Чтобы Id не дублировался на внутреннем тексте, оставляем его только на внешней группе
            textNode.SetAttributeValue("id", null);
            wrapper.Add(textNode);
        }

        return wrapper;
    }
}
