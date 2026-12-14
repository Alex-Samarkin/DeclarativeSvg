namespace DeclarativeSvg.Core.Styling;

public readonly record struct Thickness(double Left, double Top, double Right, double Bottom)
{
    public static Thickness Zero => new(0, 0, 0, 0);

    // Одинаковый отступ со всех сторон: new Thickness(20)
    public Thickness(double uniform) : this(uniform, uniform, uniform, uniform) { }

    // Горизонтальный и вертикальный отступы: new Thickness(40, 20)
    public Thickness(double horizontal, double vertical) : this(horizontal, vertical, horizontal, vertical) { }

    // Полезные вычисляемые свойства для расчета внутренней области
    public double Horizontal => Left + Right;
    public double Vertical => Top + Bottom;

    // Неявные преобразования для лаконичной записи в коде:
    // element.Padding = 24;
    public static implicit operator Thickness(double uniform) => new(uniform);

    // element.Padding = (40, 20);
    public static implicit operator Thickness((double Horizontal, double Vertical) hv) => new(hv.Horizontal, hv.Vertical);

    // element.Padding = (10, 20, 30, 40);
    public static implicit operator Thickness((double Left, double Top, double Right, double Bottom) ltrb)
        => new(ltrb.Left, ltrb.Top, ltrb.Right, ltrb.Bottom);
}
