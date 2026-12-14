using System;
using System.Collections.Generic;

namespace DeclarativeSvg.Core.Styling;

public sealed record PalettePresetInfo(string Name, string Category, string Description, string PreviewHex);

public static class PalettePresets
{
    private static readonly Dictionary<string, (PalettePresetInfo Info, Func<ColorPalette> Factory)> _presets =
        new(StringComparer.OrdinalIgnoreCase);

    static PalettePresets()
    {
        // --- 1. СВЕТЛЫЕ ДЕЛОВЫЕ И КОРПОРАТИВНЫЕ (10) ---
        Add("CorporateBlue", "Деловые", "Классический синий (по умолчанию)", "#1E40AF", () => new ColorPalette());
        Add("NordicSlate", "Деловые", "Скандинавский серо-голубой", "#0F172A", () => Make("#F8FAFC", "#FFFFFF", "#F1F5F9", "#CBD5E1", "#0F172A", "#475569", "#0F172A", "#334155", "#0284C7", "#D97706", "#DC2626", "#7C3AED"));
        Add("EmeraldFinance", "Деловые", "Банковский изумруд и графит", "#065F46", () => Make("#F6FAF8", "#FFFFFF", "#ECFDF5", "#D1FAE5", "#064E3B", "#374151", "#065F46", "#059669", "#0284C7", "#D97706", "#DC2626", "#4F46E5"));
        Add("RoyalIndigo", "Деловые", "Глубокий индиго и фиалка", "#3730A3", () => Make("#F8F9FE", "#FFFFFF", "#EEF2FF", "#C7D2FE", "#1E1B4B", "#4338CA", "#3730A3", "#4F46E5", "#0D9488", "#F59E0B", "#E11D48", "#8B5CF6"));
        Add("BurgundyExec", "Деловые", "Бордовый и теплый камень", "#881337", () => Make("#FAF8F8", "#FFFFFF", "#FFF1F2", "#FECDD3", "#1C1917", "#57534E", "#881337", "#BE123C", "#0369A1", "#B45309", "#DC2626", "#6D28D9"));
        Add("SteelCyan", "Деловые", "Стальной циан для IT-архитектуры", "#155E75", () => Make("#F4F9FA", "#FFFFFF", "#ECFEFF", "#CFFAFE", "#164E63", "#475569", "#155E75", "#0891B2", "#2563EB", "#EA580C", "#E11D48", "#7C3AED"));
        Add("GraphiteMinimal", "Деловые", "Монохромный графит с красным акцентом", "#18181B", () => Make("#FAFAFA", "#FFFFFF", "#F4F4F5", "#E4E4E7", "#18181B", "#52525B", "#18181B", "#3F3F46", "#E11D48", "#0284C7", "#D97706", "#16A34A"));
        Add("TealEnterprise", "Деловые", "Бирюза и морская волна", "#115E59", () => Make("#F5FAFA", "#FFFFFF", "#F0FDFA", "#CCFBF1", "#134E4A", "#4B5563", "#115E59", "#0D9488", "#2563EB", "#D97706", "#DC2626", "#9333EA"));
        Add("CobaltCloud", "Деловые", "Облачный кобальт", "#1D4ED8", () => Make("#F5F8FF", "#FFFFFF", "#EFF6FF", "#BFDBFE", "#172554", "#475569", "#1D4ED8", "#3B82F6", "#10B981", "#F59E0B", "#EF4444", "#8B5CF6"));
        Add("OliveConsult", "Деловые", "Оливковый и песочный", "#3F6212", () => Make("#F9FAF6", "#FFFFFF", "#F7FEE7", "#D9F99D", "#1A2E05", "#4B5563", "#3F6212", "#65A30D", "#0284C7", "#D97706", "#DC2626", "#7C3AED"));

        // --- 2. ТЕМНЫЕ И НЕОНОВЫЕ (10) ---
        Add("DarkObsidian", "Темные", "Глубокий темный с неоновым синим", "#38BDF8", () => Make("#0B0F19", "#111827", "#1E293B", "#334155", "#F8FAFC", "#94A3B8", "#38BDF8", "#0284C7", "#34D399", "#FBBF24", "#F87171", "#A78BFA"));
        Add("CyberpunkNeon", "Темные", "Киберпанк: маджента и циан на угольном", "#F43F5E", () => Make("#09090B", "#18181B", "#27272A", "#3F3F46", "#FAFAFA", "#A1A1AA", "#F43F5E", "#EC4899", "#06B6D4", "#EAB308", "#EF4444", "#8B5CF6"));
        Add("DraculaDark", "Темные", "Классическая тема Dracula", "#BD93F9", () => Make("#282A36", "#343746", "#44475A", "#6272A4", "#F8F8F2", "#BD93F9", "#BD93F9", "#FF79C6", "#50FA7B", "#FFB86C", "#FF5555", "#8BE9FD"));
        Add("NordDark", "Темные", "Арктическая ночь Nord", "#88C0D0", () => Make("#2E3440", "#3B4252", "#434C5E", "#4C566A", "#ECEFF4", "#D8DEE9", "#88C0D0", "#81A1C1", "#A3BE8C", "#EBCB8B", "#BF616A", "#B48EAD"));
        Add("MatrixTerminal", "Темные", "Матрица: фосфорный зеленый", "#22C55E", () => Make("#030712", "#0B1320", "#111C2E", "#1E3A2F", "#DCFCE7", "#86EFAC", "#22C55E", "#16A34A", "#10B981", "#FACC15", "#F87171", "#38BDF8"));
        Add("MidnightGold", "Темные", "Полночный синий и золото", "#F59E0B", () => Make("#0F172A", "#1E293B", "#334155", "#475569", "#F8FAFC", "#CBD5E1", "#F59E0B", "#D97706", "#38BDF8", "#10B981", "#F43F5E", "#C084FC"));
        Add("TokyoNight", "Темные", "Ночной Токио: индиго и неон", "#7AA2F7", () => Make("#1A1B26", "#24283B", "#2F3549", "#414868", "#C0CAF5", "#9AA5CE", "#7AA2F7", "#BB9AF7", "#9ECE6A", "#E0AF68", "#F7768E", "#7DCFFF"));
        Add("CarbonAmber", "Темные", "Карбон и янтарная подсветка", "#FB923C", () => Make("#121212", "#1E1E1E", "#2A2A2A", "#404040", "#F5F5F5", "#A3A3A3", "#FB923C", "#F97316", "#38BDF8", "#4ADE80", "#F87171", "#C084FC"));
        Add("DeepSpace", "Темные", "Космический фиолетовый", "#C084FC", () => Make("#0D0A1A", "#17122B", "#231C40", "#372D63", "#F3E8FF", "#C4B5FD", "#C084FC", "#9333EA", "#2DD4BF", "#FBBF24", "#FB7185", "#60A5FA"));
        Add("SlateEmeraldDark", "Темные", "Темный сланец и мята", "#10B981", () => Make("#0F1418", "#182026", "#222D35", "#33414C", "#F1F5F9", "#94A3B8", "#10B981", "#059669", "#38BDF8", "#F59E0B", "#F43F5E", "#818CF8"));

        // --- 3. ТЕПЛЫЕ, ПРИРОДНЫЕ И ЖУРНАЛЬНЫЕ (8) ---
        Add("WarmPaper", "Журнальные", "Теплая бумага и терракота", "#C2410C", () => Make("#FAF7F2", "#FFFFFF", "#F3ECE1", "#E2D6C3", "#292524", "#57534E", "#C2410C", "#EA580C", "#0D9488", "#D97706", "#DC2626", "#4F46E5"));
        Add("SepiaArchive", "Журнальные", "Винтажная сепия и чернила", "#78350F", () => Make("#F5EFE6", "#FBF8F3", "#EAE0D5", "#D5C5B3", "#2C1E16", "#5C4738", "#78350F", "#92400E", "#115E59", "#B45309", "#991B1B", "#5B21B6"));
        Add("ForestMoss", "Природные", "Лесной мох и хвоя", "#166534", () => Make("#F4F7F4", "#FFFFFF", "#E8F0E8", "#C6D8C6", "#14281D", "#4A5D50", "#166534", "#15803D", "#0284C7", "#CA8A04", "#DC2626", "#7C3AED"));
        Add("DesertSand", "Природные", "Песчаные дюны и охра", "#B45309", () => Make("#FCF9F4", "#FFFFFF", "#F7EFE2", "#E7D7BE", "#292018", "#6B5A48", "#B45309", "#D97706", "#0F766E", "#EA580C", "#B91C1C", "#6D28D9"));
        Add("OceanBreeze", "Природные", "Океанский бриз и коралл", "#0369A1", () => Make("#F2F8FC", "#FFFFFF", "#E0F2FE", "#BAE6FD", "#0C4A6E", "#475569", "#0369A1", "#0284C7", "#F43F5E", "#F59E0B", "#DC2626", "#0D9488"));
        Add("AutumnMaple", "Природные", "Осенний клен и багрянец", "#9A3412", () => Make("#FDF8F5", "#FFFFFF", "#FFEDD5", "#FED7AA", "#431407", "#7C2D12", "#9A3412", "#EA580C", "#15803D", "#D97706", "#DC2626", "#6D28D9"));
        Add("LavenderMist", "Журнальные", "Лавандовый туман", "#6D28D9", () => Make("#F9F7FC", "#FFFFFF", "#F3E8FF", "#DDD6FE", "#2E1065", "#5B21B6", "#6D28D9", "#7C3AED", "#0D9488", "#D97706", "#E11D48", "#2563EB"));
        Add("BotanicalSage", "Природные", "Шалфей и эвкалипт", "#2F5D50", () => Make("#F5F8F7", "#FFFFFF", "#E6EFEA", "#C5D8CE", "#1D352E", "#526B63", "#2F5D50", "#3D7A68", "#D97706", "#0284C7", "#DC2626", "#7C3AED"));

        // --- 4. ПАСТЕЛЬНЫЕ И КРЕАТИВНЫЕ (8) ---
        Add("PastelMint", "Пастельные", "Мягкая мята и персик", "#0F766E", () => Make("#F4FBF9", "#FFFFFF", "#E6F7F2", "#B8E8DC", "#134E4A", "#4B635E", "#0F766E", "#14B8A6", "#F97316", "#EAB308", "#F43F5E", "#8B5CF6"));
        Add("PastelBlush", "Пастельные", "Пудровый розовый и слива", "#BE185D", () => Make("#FDF6F9", "#FFFFFF", "#FCE7F3", "#FBCFE8", "#500724", "#831843", "#BE185D", "#DB2777", "#0284C7", "#D97706", "#E11D48", "#7C3AED"));
        Add("PastelSky", "Пастельные", "Небесная лазурь", "#0284C7", () => Make("#F4FAFF", "#FFFFFF", "#E0F2FE", "#BAE6FD", "#082F49", "#475569", "#0284C7", "#38BDF8", "#10B981", "#F59E0B", "#F43F5E", "#8B5CF6"));
        Add("VibrantPop", "Креативные", "Яркий поп-арт для презентаций", "#4F46E5", () => Make("#FAFAFF", "#FFFFFF", "#EEF2FF", "#C7D2FE", "#1E1B4B", "#4338CA", "#4F46E5", "#EC4899", "#06B6D4", "#F59E0B", "#EF4444", "#10B981"));
        Add("SunsetCoral", "Креативные", "Закатный коралл и фиолет", "#E11D48", () => Make("#FFF8F9", "#FFFFFF", "#FFE4E6", "#FECDD3", "#4C0519", "#881337", "#E11D48", "#F43F5E", "#7C3AED", "#F59E0B", "#DC2626", "#0D9488"));
        Add("BerrySmoothie", "Креативные", "Ягодный смузи", "#9333EA", () => Make("#FAF5FF", "#FFFFFF", "#F3E8FF", "#E9D5FF", "#3B0764", "#6B21A8", "#9333EA", "#C026D3", "#0D9488", "#F59E0B", "#E11D48", "#2563EB"));
        Add("SolarisWarm", "Креативные", "Солнечный цитрус", "#D97706", () => Make("#FFFDF5", "#FFFFFF", "#FEF3C7", "#FDE68A", "#451A03", "#78350F", "#D97706", "#F59E0B", "#0284C7", "#16A34A", "#DC2626", "#7C3AED"));
        Add("BlueprintCad", "Инженерные", "Инженерный чертеж (Синька)", "#FFFFFF", () => Make("#1E3A8A", "#1E40AF", "#1D4ED8", "#60A5FA", "#FFFFFF", "#DBEAFE", "#93C5FD", "#60A5FA", "#34D399", "#FBBF24", "#F87171", "#F472B6"));
    }

    private static void Add(string name, string category, string desc, string preview, Func<ColorPalette> factory)
        => _presets[name] = (new PalettePresetInfo(name, category, desc, preview), factory);

    public static ColorPalette Create(string? name) =>
        !string.IsNullOrWhiteSpace(name) && _presets.TryGetValue(name.Trim(), out var item)
            ? item.Factory()
            : new ColorPalette();

    public static IEnumerable<PalettePresetInfo> All => System.Linq.Enumerable.Select(_presets.Values, v => v.Info);

    private static ColorPalette Make(
        string bg, string surface, string surfaceAlt, string border,
        string textPrimary, string textSecondary,
        string p1, string p2,
        string a1, string a2, string a3, string a4)
    {
        return new ColorPalette
        {
            CanvasBackground = bg,
            Surface = surface,
            SurfaceAlt = surfaceAlt,
            Border = border,
            TextPrimary = textPrimary,
            TextSecondary = textSecondary,
            Primary1 = p1,
            Primary2 = p2,
            Primary3 = p2,
            Primary4 = surfaceAlt,
            Secondary1 = textPrimary,
            Secondary2 = textSecondary,
            Secondary3 = border,
            Secondary4 = surfaceAlt,
            Accent1 = a1,
            Accent2 = a2,
            Accent3 = a3,
            Accent4 = a4
        };
    }
}