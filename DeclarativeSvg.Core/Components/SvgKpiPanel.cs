using System.Collections.Generic;
using DeclarativeSvg.Core.Layout;

namespace DeclarativeSvg.Core.Components;

public class SvgKpiPanel : SvgLayoutContainer
{
    public FlowOrientation Orientation { get; set; } = FlowOrientation.Horizontal;
    public double Spacing { get; set; } = 320;
    public List<SvgKpiCard> Cards { get; } = [];

    public void AddCard(SvgKpiCard card) => Cards.Add(card);

    public override (double Width, double Height) MeasureDesiredSize(double availableWidth, double availableHeight)
    {
        var stack = BuildInnerStack();
        return stack.MeasureDesiredSize(availableWidth, availableHeight);
    }

    protected override void ArrangeChildren()
    {
        var list = (System.Collections.IList)Children;
        list.Clear();

        if (Cards.Count == 0) return;

        var stack = BuildInnerStack();
        stack.X = 0;
        stack.Y = 0;
        stack.Width = ContentWidth;
        stack.Height = ContentHeight;
        stack.ArrangeLayout();

        Add(stack);
    }

    private SvgLayoutContainer BuildInnerStack()
    {
        if (Orientation == FlowOrientation.Horizontal)
        {
            var h = new SvgHStack { Spacing = Spacing };
            foreach (var card in Cards)
            {
                card.LayoutWidth = "1*";
                h.Add(card);
            }
            return h;
        }
        else
        {
            var v = new SvgVStack { Spacing = Spacing };
            foreach (var card in Cards)
            {
                card.LayoutHeight = "1*";
                v.Add(card);
            }
            return v;
        }
    }
}
