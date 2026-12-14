namespace DeclarativeSvg.Core.Styling;

public enum VectorEffectType
{
    None,
    Shadow, // Смещенная векторная тень
    Glow    // Симметричное векторное свечение вокруг контура
}

public sealed class VectorEffect
{
    public VectorEffectType Type { get; set; } = VectorEffectType.None;
    public string Color { get; set; } = "#000000"; // Поддерживает токены палитры ("Primary1", "Accent2")
    public double Spread { get; set; } = 90;       // Радиус разлета в единицах холста (для 16000x9000 оптимально 60..160)
    public double OffsetX { get; set; } = 0;       // Смещение тени по X
    public double OffsetY { get; set; } = 40;      // Смещение тени по Y
    public double MaxOpacity { get; set; } = 0.22; // Пиковая непрозрачность самого ближнего к объекту слоя
    public int Layers { get; set; } = 6;           // Количество векторных слоев (5-8 дают плавный градиент)

    // Удобные фабричные методы для быстрого создания в коде
    public static VectorEffect CreateShadow(
        string color = "#000000",
        double offsetX = 20,
        double offsetY = 45,
        double spread = 90,
        double maxOpacity = 0.18,
        int layers = 6) => new()
        {
            Type = VectorEffectType.Shadow,
            Color = color,
            OffsetX = offsetX,
            OffsetY = offsetY,
            Spread = spread,
            MaxOpacity = maxOpacity,
            Layers = layers
        };

    public static VectorEffect CreateGlow(
        string color = "Primary2",
        double spread = 110,
        double maxOpacity = 0.28,
        int layers = 6) => new()
        {
            Type = VectorEffectType.Glow,
            Color = color,
            OffsetX = 0,
            OffsetY = 0,
            Spread = spread,
            MaxOpacity = maxOpacity,
            Layers = layers
        };
}
