using System;
using System.Linq;
using System.Xml.Linq;
using DeclarativeSvg.Core.Scene;

namespace DeclarativeSvg.Core.Layout;

public abstract class SvgLayoutContainer : SvgGroup
{
    public override void ArrangeLayout()
    {
        if (!Visible) return;

        // 1. Расставляем непосредственных детей текущего контейнера
        ArrangeChildren();

        // 2. Рекурсивно запускаем раскладку у вложенных контейнеров
        foreach (var child in Children.Where(c => c.Visible))
        {
            child.ArrangeLayout();
        }
    }

    protected abstract void ArrangeChildren();

    public override XElement? BuildSvg(SvgBuildContext context)
    {
        if (!Visible) return null;

        // Если контейнер отрисовывается напрямую, гарантируем, что его раскладка актуальна
        ArrangeLayout();
        return base.BuildSvg(context);
    }
}
