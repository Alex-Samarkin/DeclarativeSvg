using System.Xml.Linq;
using DeclarativeSvg.Core.Abstractions;
using DeclarativeSvg.Core.Elements;
using DeclarativeSvg.Core.Layout;
using DeclarativeSvg.Core.Scene;

namespace DeclarativeSvg.Core.Components;

public class SvgCard : SvgVStack
{
    public string Fill { get; set; } = "Surface";
    public string Stroke { get; set; } = "Border";
    public double StrokeWidth { get; set; } = 20;
    public CornerRadii? CustomRadii { get; set; }

    public SvgCard()
    {
        CornerRadius = 160;
        Padding = 240;
        Spacing = 160;
    }

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible || Width <= 0 || Height <= 0) return null;

        ArrangeLayout();

        var ns = SvgBuildContext.Ns;
        var wrapper = new XElement(ns + "g");
        ApplyCommonAttributes(wrapper);

        // 1. Фоновая подложка карточки
        XElement? bgNode = CustomRadii.HasValue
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
                Effect = Effect
            }.BuildSvg(context);

        if (bgNode is not null) wrapper.Add(bgNode);

        // 2. Содержимое (дети SvgVStack, уже расставленные с учетом Padding)
        var contentGroup = base.BuildSvg(context);
        if (contentGroup is not null)
        {
            contentGroup.SetAttributeValue("id", null);
            wrapper.Add(contentGroup);
        }

        return wrapper;
    }
}
