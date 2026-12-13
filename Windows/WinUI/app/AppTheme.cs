using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace DeskTwin.WinUI;

// ثيمات واجهة الويندوز: كل ثيم له ألوانه وخطه ونصف قطره وشخصيته في
// الحركة، وبيتطبق فوق نظام ألوان WinUIHelpers القائم من غير ما يغيّر
// مفاتيحه — المحرك بيسأل الثيم الأول، ولو الثيم معندوش قيمة لمفتاح
// معيّن بيكمل الجدول الافتراضي زي ما هو. ثيم DeskTwin الأساسي معندوش
// أي تجاوزات، فشكله هو الشكل الحالي بالحرف.
public sealed class ThemePreset
{
    public required string Id { get; init; }
    // وضع مفروض زي أندرويد: "dark" أو "light" أو null (بيتبع وضع التطبيق)
    public string? ForcedMode { get; init; }
    public required string FontFamilyName { get; init; }
    public required double CardCornerRadius { get; init; }
    public required int EntranceBaseMs { get; init; }
    public required float EntranceRise { get; init; }
    public required float BlurPeakFactor { get; init; }
    // لون مورد SystemAccentColor في App.xaml (تعبئة أزرار الهوفر)
    public required (int r, int g, int b) AccentResourceDark { get; init; }
    public required (int r, int g, int b) AccentResourceLight { get; init; }
    // لون التمييز اللي بيستخدمه محلّل الألوان الاحتياطي للمفاتيح غير المعروفة
    public required (int r, int g, int b) FallbackAccentDark { get; init; }
    public required (int r, int g, int b) FallbackAccentLight { get; init; }
    public required IReadOnlyDictionary<string, (int r, int g, int b)> Dark { get; init; }
    public required IReadOnlyDictionary<string, (int r, int g, int b)> Light { get; init; }
}

public static class AppTheme
{
    private static readonly Dictionary<string, ThemePreset> Presets = new()
    {
        ["desktwin"] = new ThemePreset
        {
            Id = "desktwin",
            FontFamilyName = "Segoe UI Variable",
            CardCornerRadius = 12,
            EntranceBaseMs = 340,
            EntranceRise = 26f,
            BlurPeakFactor = 1f,
            AccentResourceDark = (30, 90, 168),
            AccentResourceLight = (30, 90, 168),
            FallbackAccentDark = (40, 105, 183),
            FallbackAccentLight = (30, 90, 168),
            Dark = new Dictionary<string, (int r, int g, int b)>(),
            Light = new Dictionary<string, (int r, int g, int b)>(),
        },
        // الشفق القطبي: نفس قيم ثيم Aurora على أندرويد بالحرف —
        // ليل قطبي #060D14، زمردي #0EA47A، نعناعي #2FE0B0، بنفسجي #7C6CF0.
        ["aurora"] = new ThemePreset
        {
            Id = "aurora",
            // خط Lora المدمج في التطبيق — نفس خط الشفق على أندرويد
            FontFamilyName = "ms-appx:///Lora.ttf#Lora",
            CardCornerRadius = 16,
            EntranceBaseMs = 380,
            EntranceRise = 32f,
            BlurPeakFactor = 1.3f,
            AccentResourceDark = (14, 164, 122),
            AccentResourceLight = (10, 130, 96),
            FallbackAccentDark = (14, 164, 122),
            FallbackAccentLight = (10, 130, 96),
            Dark = new Dictionary<string, (int r, int g, int b)>
            {
                ["AppBackground"] = (6, 13, 20),
                ["SolidBackgroundFillColorBaseBrush"] = (6, 13, 20),
                ["SolidBackgroundFillColorSecondaryBrush"] = (11, 21, 30),
                ["SolidBackgroundFillColorTertiaryBrush"] = (16, 27, 38),
                ["CardBackgroundFillColorDefaultBrush"] = (16, 27, 38),
                ["CardBackgroundFillColorSecondaryBrush"] = (22, 35, 46),
                ["CardBackgroundFillColorTertiaryBrush"] = (27, 43, 56),
                ["LayerFillColorDefaultBrush"] = (16, 27, 38),
                ["LayerFillColorAltBrush"] = (22, 35, 46),
                ["LayerOnAcrylicFillColorDefaultBrush"] = (16, 27, 38),
                ["CardStrokeColorDefaultBrush"] = (33, 54, 66),
                ["CardStrokeColorSecondaryBrush"] = (27, 45, 56),
                ["TextFillColorPrimaryBrush"] = (233, 251, 244),
                ["TextFillColorSecondaryBrush"] = (167, 196, 184),
                ["TextFillColorTertiaryBrush"] = (128, 158, 146),
                ["TextFillColorDisabledBrush"] = (96, 122, 112),
                ["ControlFillColorDefaultBrush"] = (24, 40, 52),
                ["ControlFillColorSecondaryBrush"] = (20, 34, 45),
                ["ControlFillColorTertiaryBrush"] = (17, 29, 39),
                ["ControlFillColorDisabledBrush"] = (13, 22, 30),
                ["ControlStrokeColorDefaultBrush"] = (52, 78, 88),
                ["ControlStrokeColorSecondaryBrush"] = (40, 63, 72),
                ["AccentFillColorDefaultBrush"] = (14, 164, 122),
                ["AccentFillColorSecondaryBrush"] = (16, 178, 133),
                ["AccentFillColorTertiaryBrush"] = (13, 148, 110),
                ["AccentFillColorDisabledBrush"] = (24, 52, 44),
                ["AccentTextFillColorPrimaryBrush"] = (47, 224, 176),
                ["AccentTextFillColorSecondaryBrush"] = (94, 230, 190),
                ["AccentTextFillColorTertiaryBrush"] = (140, 238, 210),
                ["SystemFillColorAttentionBrush"] = (47, 224, 176),
                ["SubtleFillColorSecondaryBrush"] = (22, 35, 46),
                ["SubtleFillColorTertiaryBrush"] = (27, 43, 56),
                ["SubtleFillColorDisabledBrush"] = (13, 22, 30),
            },
            Light = new Dictionary<string, (int r, int g, int b)>
            {
                ["AppBackground"] = (237, 244, 241),
                ["SolidBackgroundFillColorBaseBrush"] = (237, 244, 241),
                ["SolidBackgroundFillColorSecondaryBrush"] = (232, 240, 236),
                ["SolidBackgroundFillColorTertiaryBrush"] = (220, 235, 227),
                ["CardBackgroundFillColorDefaultBrush"] = (255, 255, 255),
                ["CardBackgroundFillColorSecondaryBrush"] = (246, 250, 248),
                ["CardBackgroundFillColorTertiaryBrush"] = (220, 235, 227),
                ["LayerFillColorDefaultBrush"] = (255, 255, 255),
                ["LayerFillColorAltBrush"] = (246, 250, 248),
                ["LayerOnAcrylicFillColorDefaultBrush"] = (255, 255, 255),
                ["CardStrokeColorDefaultBrush"] = (196, 216, 206),
                ["CardStrokeColorSecondaryBrush"] = (214, 228, 220),
                ["TextFillColorPrimaryBrush"] = (12, 31, 26),
                ["TextFillColorSecondaryBrush"] = (90, 110, 102),
                ["TextFillColorTertiaryBrush"] = (110, 128, 120),
                ["TextFillColorDisabledBrush"] = (150, 165, 158),
                ["ControlFillColorDefaultBrush"] = (244, 248, 246),
                ["ControlFillColorSecondaryBrush"] = (238, 244, 241),
                ["ControlFillColorTertiaryBrush"] = (232, 240, 236),
                ["ControlFillColorDisabledBrush"] = (233, 238, 235),
                ["ControlStrokeColorDefaultBrush"] = (178, 200, 190),
                ["ControlStrokeColorSecondaryBrush"] = (200, 216, 208),
                ["AccentFillColorDefaultBrush"] = (10, 130, 96),
                ["AccentFillColorSecondaryBrush"] = (12, 148, 110),
                ["AccentFillColorTertiaryBrush"] = (14, 164, 122),
                ["AccentFillColorDisabledBrush"] = (190, 220, 208),
                ["AccentTextFillColorPrimaryBrush"] = (8, 105, 78),
                ["AccentTextFillColorSecondaryBrush"] = (9, 92, 68),
                ["AccentTextFillColorTertiaryBrush"] = (10, 80, 60),
                ["SystemFillColorAttentionBrush"] = (8, 105, 78),
                ["SubtleFillColorSecondaryBrush"] = (246, 250, 248),
                ["SubtleFillColorTertiaryBrush"] = (220, 235, 227),
                ["SubtleFillColorDisabledBrush"] = (233, 238, 235),
            },
        },
        // مدار زجاجي (Cosmic): بنفسجي فضائي #6D5CE8 فوق ليل #101321 —
        // داكن دائمًا زي أندرويد، وحركة مدارية بطيئة.
        ["cosmic"] = new ThemePreset
        {
            Id = "cosmic",
            ForcedMode = "dark",
            FontFamilyName = "Segoe UI Variable",
            CardCornerRadius = 14,
            EntranceBaseMs = 420,
            EntranceRise = 36f,
            BlurPeakFactor = 1.2f,
            AccentResourceDark = (109, 92, 232),
            AccentResourceLight = (81, 66, 200),
            FallbackAccentDark = (109, 92, 232),
            FallbackAccentLight = (81, 66, 200),
            Dark = new Dictionary<string, (int r, int g, int b)>
            {
                ["AppBackground"] = (16, 19, 33),
                ["SolidBackgroundFillColorBaseBrush"] = (16, 19, 33),
                ["SolidBackgroundFillColorSecondaryBrush"] = (21, 25, 42),
                ["SolidBackgroundFillColorTertiaryBrush"] = (27, 32, 51),
                ["CardBackgroundFillColorDefaultBrush"] = (27, 32, 51),
                ["CardBackgroundFillColorSecondaryBrush"] = (37, 42, 64),
                ["CardBackgroundFillColorTertiaryBrush"] = (45, 51, 76),
                ["LayerFillColorDefaultBrush"] = (27, 32, 51),
                ["LayerFillColorAltBrush"] = (37, 42, 64),
                ["LayerOnAcrylicFillColorDefaultBrush"] = (27, 32, 51),
                ["CardStrokeColorDefaultBrush"] = (52, 58, 84),
                ["CardStrokeColorSecondaryBrush"] = (43, 48, 70),
                ["TextFillColorPrimaryBrush"] = (245, 244, 255),
                ["TextFillColorSecondaryBrush"] = (183, 184, 204),
                ["TextFillColorTertiaryBrush"] = (140, 142, 168),
                ["TextFillColorDisabledBrush"] = (104, 106, 128),
                ["ControlFillColorDefaultBrush"] = (35, 40, 62),
                ["ControlFillColorSecondaryBrush"] = (30, 35, 54),
                ["ControlFillColorTertiaryBrush"] = (25, 29, 46),
                ["ControlFillColorDisabledBrush"] = (20, 23, 36),
                ["ControlStrokeColorDefaultBrush"] = (70, 76, 104),
                ["ControlStrokeColorSecondaryBrush"] = (56, 61, 86),
                ["AccentFillColorDefaultBrush"] = (109, 92, 232),
                ["AccentFillColorSecondaryBrush"] = (123, 108, 238),
                ["AccentFillColorTertiaryBrush"] = (81, 66, 200),
                ["AccentFillColorDisabledBrush"] = (43, 40, 66),
                ["AccentTextFillColorPrimaryBrush"] = (178, 168, 255),
                ["AccentTextFillColorSecondaryBrush"] = (196, 188, 255),
                ["AccentTextFillColorTertiaryBrush"] = (210, 202, 255),
                ["SystemFillColorAttentionBrush"] = (150, 140, 255),
                ["SubtleFillColorSecondaryBrush"] = (37, 42, 64),
                ["SubtleFillColorTertiaryBrush"] = (45, 51, 76),
                ["SubtleFillColorDisabledBrush"] = (20, 23, 36),
            },
            Light = new Dictionary<string, (int r, int g, int b)>
            {
                ["AppBackground"] = (247, 246, 255),
                ["SolidBackgroundFillColorBaseBrush"] = (247, 246, 255),
                ["SolidBackgroundFillColorSecondaryBrush"] = (242, 241, 252),
                ["SolidBackgroundFillColorTertiaryBrush"] = (236, 235, 250),
                ["CardBackgroundFillColorDefaultBrush"] = (255, 255, 255),
                ["CardBackgroundFillColorSecondaryBrush"] = (250, 249, 255),
                ["CardBackgroundFillColorTertiaryBrush"] = (236, 235, 250),
                ["LayerFillColorDefaultBrush"] = (255, 255, 255),
                ["LayerFillColorAltBrush"] = (250, 249, 255),
                ["LayerOnAcrylicFillColorDefaultBrush"] = (255, 255, 255),
                ["CardStrokeColorDefaultBrush"] = (203, 201, 230),
                ["CardStrokeColorSecondaryBrush"] = (220, 218, 240),
                ["TextFillColorPrimaryBrush"] = (28, 32, 51),
                ["TextFillColorSecondaryBrush"] = (103, 106, 124),
                ["TextFillColorTertiaryBrush"] = (128, 130, 148),
                ["TextFillColorDisabledBrush"] = (160, 162, 178),
                ["ControlFillColorDefaultBrush"] = (248, 247, 253),
                ["ControlFillColorSecondaryBrush"] = (243, 242, 250),
                ["ControlFillColorTertiaryBrush"] = (238, 237, 247),
                ["ControlFillColorDisabledBrush"] = (240, 239, 246),
                ["ControlStrokeColorDefaultBrush"] = (186, 184, 216),
                ["ControlStrokeColorSecondaryBrush"] = (206, 204, 230),
                ["AccentFillColorDefaultBrush"] = (81, 66, 200),
                ["AccentFillColorSecondaryBrush"] = (95, 79, 214),
                ["AccentFillColorTertiaryBrush"] = (109, 92, 232),
                ["AccentFillColorDisabledBrush"] = (203, 198, 235),
                ["AccentTextFillColorPrimaryBrush"] = (63, 50, 168),
                ["AccentTextFillColorSecondaryBrush"] = (72, 58, 184),
                ["AccentTextFillColorTertiaryBrush"] = (81, 66, 200),
                ["SystemFillColorAttentionBrush"] = (63, 50, 168),
                ["SubtleFillColorSecondaryBrush"] = (250, 249, 255),
                ["SubtleFillColorTertiaryBrush"] = (236, 235, 250),
                ["SubtleFillColorDisabledBrush"] = (240, 239, 246),
            },
        },
        // Codex: حبر أخضر #087F5B ولمعة #10B981 فوق #101916 — داكن
        // دائمًا، خط أحادي، وحركة حادة سريعة وزوايا صغيرة.
        ["codex"] = new ThemePreset
        {
            Id = "codex",
            ForcedMode = "dark",
            FontFamilyName = "Cascadia Code, Consolas",
            CardCornerRadius = 6,
            EntranceBaseMs = 220,
            EntranceRise = 12f,
            BlurPeakFactor = 0.7f,
            AccentResourceDark = (8, 127, 91),
            AccentResourceLight = (7, 110, 79),
            FallbackAccentDark = (8, 127, 91),
            FallbackAccentLight = (7, 110, 79),
            Dark = new Dictionary<string, (int r, int g, int b)>
            {
                ["AppBackground"] = (16, 25, 22),
                ["SolidBackgroundFillColorBaseBrush"] = (16, 25, 22),
                ["SolidBackgroundFillColorSecondaryBrush"] = (20, 31, 27),
                ["SolidBackgroundFillColorTertiaryBrush"] = (25, 35, 31),
                ["CardBackgroundFillColorDefaultBrush"] = (25, 35, 31),
                ["CardBackgroundFillColorSecondaryBrush"] = (36, 52, 45),
                ["CardBackgroundFillColorTertiaryBrush"] = (43, 61, 53),
                ["LayerFillColorDefaultBrush"] = (25, 35, 31),
                ["LayerFillColorAltBrush"] = (36, 52, 45),
                ["LayerOnAcrylicFillColorDefaultBrush"] = (25, 35, 31),
                ["CardStrokeColorDefaultBrush"] = (47, 66, 57),
                ["CardStrokeColorSecondaryBrush"] = (39, 56, 48),
                ["TextFillColorPrimaryBrush"] = (232, 245, 237),
                ["TextFillColorSecondaryBrush"] = (171, 192, 178),
                ["TextFillColorTertiaryBrush"] = (130, 152, 139),
                ["TextFillColorDisabledBrush"] = (94, 112, 101),
                ["ControlFillColorDefaultBrush"] = (32, 46, 40),
                ["ControlFillColorSecondaryBrush"] = (28, 40, 35),
                ["ControlFillColorTertiaryBrush"] = (23, 34, 30),
                ["ControlFillColorDisabledBrush"] = (19, 28, 24),
                ["ControlStrokeColorDefaultBrush"] = (58, 80, 70),
                ["ControlStrokeColorSecondaryBrush"] = (46, 66, 57),
                ["AccentFillColorDefaultBrush"] = (8, 127, 91),
                ["AccentFillColorSecondaryBrush"] = (10, 145, 104),
                ["AccentFillColorTertiaryBrush"] = (6, 110, 79),
                ["AccentFillColorDisabledBrush"] = (26, 48, 40),
                ["AccentTextFillColorPrimaryBrush"] = (16, 185, 129),
                ["AccentTextFillColorSecondaryBrush"] = (52, 211, 153),
                ["AccentTextFillColorTertiaryBrush"] = (110, 231, 183),
                ["SystemFillColorAttentionBrush"] = (16, 185, 129),
                ["SubtleFillColorSecondaryBrush"] = (36, 52, 45),
                ["SubtleFillColorTertiaryBrush"] = (43, 61, 53),
                ["SubtleFillColorDisabledBrush"] = (19, 28, 24),
            },
            Light = new Dictionary<string, (int r, int g, int b)>
            {
                ["AppBackground"] = (242, 248, 245),
                ["SolidBackgroundFillColorBaseBrush"] = (242, 248, 245),
                ["SolidBackgroundFillColorSecondaryBrush"] = (237, 244, 240),
                ["SolidBackgroundFillColorTertiaryBrush"] = (226, 238, 232),
                ["CardBackgroundFillColorDefaultBrush"] = (255, 255, 255),
                ["CardBackgroundFillColorSecondaryBrush"] = (248, 251, 249),
                ["CardBackgroundFillColorTertiaryBrush"] = (226, 238, 232),
                ["LayerFillColorDefaultBrush"] = (255, 255, 255),
                ["LayerFillColorAltBrush"] = (248, 251, 249),
                ["LayerOnAcrylicFillColorDefaultBrush"] = (255, 255, 255),
                ["CardStrokeColorDefaultBrush"] = (192, 214, 202),
                ["CardStrokeColorSecondaryBrush"] = (212, 228, 218),
                ["TextFillColorPrimaryBrush"] = (23, 36, 30),
                ["TextFillColorSecondaryBrush"] = (92, 112, 101),
                ["TextFillColorTertiaryBrush"] = (114, 132, 122),
                ["TextFillColorDisabledBrush"] = (152, 168, 160),
                ["ControlFillColorDefaultBrush"] = (246, 250, 248),
                ["ControlFillColorSecondaryBrush"] = (240, 246, 243),
                ["ControlFillColorTertiaryBrush"] = (234, 242, 238),
                ["ControlFillColorDisabledBrush"] = (236, 242, 239),
                ["ControlStrokeColorDefaultBrush"] = (172, 196, 184),
                ["ControlStrokeColorSecondaryBrush"] = (196, 216, 206),
                ["AccentFillColorDefaultBrush"] = (7, 110, 79),
                ["AccentFillColorSecondaryBrush"] = (8, 127, 91),
                ["AccentFillColorTertiaryBrush"] = (10, 145, 104),
                ["AccentFillColorDisabledBrush"] = (188, 216, 204),
                ["AccentTextFillColorPrimaryBrush"] = (6, 95, 66),
                ["AccentTextFillColorSecondaryBrush"] = (7, 110, 79),
                ["AccentTextFillColorTertiaryBrush"] = (8, 127, 91),
                ["SystemFillColorAttentionBrush"] = (6, 95, 66),
                ["SubtleFillColorSecondaryBrush"] = (248, 251, 249),
                ["SubtleFillColorTertiaryBrush"] = (226, 238, 232),
                ["SubtleFillColorDisabledBrush"] = (236, 242, 239),
            },
        },
        // Ember (جمر): دفء برتقالي كريمي #B45309 فوق #FFF8F0 — فاتح
        // دائمًا زي أندرويد، وحركة ناعمة دافية.
        ["ember"] = new ThemePreset
        {
            Id = "ember",
            ForcedMode = "light",
            // خط Lora المدمج في التطبيق — نفس خط ثيم Claude/Ember على أندرويد
            FontFamilyName = "ms-appx:///Lora.ttf#Lora",
            CardCornerRadius = 14,
            EntranceBaseMs = 360,
            EntranceRise = 28f,
            BlurPeakFactor = 1.1f,
            AccentResourceDark = (217, 119, 6),
            AccentResourceLight = (180, 83, 9),
            FallbackAccentDark = (217, 119, 6),
            FallbackAccentLight = (180, 83, 9),
            Dark = new Dictionary<string, (int r, int g, int b)>
            {
                ["AppBackground"] = (32, 23, 19),
                ["SolidBackgroundFillColorBaseBrush"] = (32, 23, 19),
                ["SolidBackgroundFillColorSecondaryBrush"] = (37, 28, 23),
                ["SolidBackgroundFillColorTertiaryBrush"] = (42, 32, 26),
                ["CardBackgroundFillColorDefaultBrush"] = (42, 32, 26),
                ["CardBackgroundFillColorSecondaryBrush"] = (58, 43, 35),
                ["CardBackgroundFillColorTertiaryBrush"] = (66, 50, 40),
                ["LayerFillColorDefaultBrush"] = (42, 32, 26),
                ["LayerFillColorAltBrush"] = (58, 43, 35),
                ["LayerOnAcrylicFillColorDefaultBrush"] = (42, 32, 26),
                ["CardStrokeColorDefaultBrush"] = (84, 64, 50),
                ["CardStrokeColorSecondaryBrush"] = (70, 53, 42),
                ["TextFillColorPrimaryBrush"] = (255, 243, 232),
                ["TextFillColorSecondaryBrush"] = (202, 180, 161),
                ["TextFillColorTertiaryBrush"] = (168, 146, 128),
                ["TextFillColorDisabledBrush"] = (120, 102, 90),
                ["ControlFillColorDefaultBrush"] = (52, 40, 32),
                ["ControlFillColorSecondaryBrush"] = (46, 35, 28),
                ["ControlFillColorTertiaryBrush"] = (40, 30, 24),
                ["ControlFillColorDisabledBrush"] = (34, 26, 21),
                ["ControlStrokeColorDefaultBrush"] = (96, 74, 58),
                ["ControlStrokeColorSecondaryBrush"] = (78, 60, 47),
                ["AccentFillColorDefaultBrush"] = (217, 119, 6),
                ["AccentFillColorSecondaryBrush"] = (230, 132, 20),
                ["AccentFillColorTertiaryBrush"] = (180, 83, 9),
                ["AccentFillColorDisabledBrush"] = (70, 50, 36),
                ["AccentTextFillColorPrimaryBrush"] = (251, 146, 60),
                ["AccentTextFillColorSecondaryBrush"] = (252, 165, 90),
                ["AccentTextFillColorTertiaryBrush"] = (253, 186, 116),
                ["SystemFillColorAttentionBrush"] = (251, 146, 60),
                ["SubtleFillColorSecondaryBrush"] = (58, 43, 35),
                ["SubtleFillColorTertiaryBrush"] = (66, 50, 40),
                ["SubtleFillColorDisabledBrush"] = (34, 26, 21),
            },
            Light = new Dictionary<string, (int r, int g, int b)>
            {
                ["AppBackground"] = (255, 248, 240),
                ["SolidBackgroundFillColorBaseBrush"] = (255, 248, 240),
                ["SolidBackgroundFillColorSecondaryBrush"] = (253, 243, 233),
                ["SolidBackgroundFillColorTertiaryBrush"] = (245, 232, 218),
                ["CardBackgroundFillColorDefaultBrush"] = (255, 254, 252),
                ["CardBackgroundFillColorSecondaryBrush"] = (253, 247, 240),
                ["CardBackgroundFillColorTertiaryBrush"] = (245, 232, 218),
                ["LayerFillColorDefaultBrush"] = (255, 254, 252),
                ["LayerFillColorAltBrush"] = (253, 247, 240),
                ["LayerOnAcrylicFillColorDefaultBrush"] = (255, 254, 252),
                ["CardStrokeColorDefaultBrush"] = (226, 205, 186),
                ["CardStrokeColorSecondaryBrush"] = (236, 220, 204),
                ["TextFillColorPrimaryBrush"] = (46, 33, 26),
                ["TextFillColorSecondaryBrush"] = (121, 103, 90),
                ["TextFillColorTertiaryBrush"] = (142, 124, 110),
                ["TextFillColorDisabledBrush"] = (178, 162, 150),
                ["ControlFillColorDefaultBrush"] = (253, 250, 246),
                ["ControlFillColorSecondaryBrush"] = (250, 244, 238),
                ["ControlFillColorTertiaryBrush"] = (246, 238, 230),
                ["ControlFillColorDisabledBrush"] = (244, 240, 235),
                ["ControlStrokeColorDefaultBrush"] = (208, 186, 166),
                ["ControlStrokeColorSecondaryBrush"] = (224, 206, 188),
                ["AccentFillColorDefaultBrush"] = (180, 83, 9),
                ["AccentFillColorSecondaryBrush"] = (196, 94, 16),
                ["AccentFillColorTertiaryBrush"] = (154, 52, 18),
                ["AccentFillColorDisabledBrush"] = (232, 205, 182),
                ["AccentTextFillColorPrimaryBrush"] = (154, 52, 18),
                ["AccentTextFillColorSecondaryBrush"] = (146, 48, 16),
                ["AccentTextFillColorTertiaryBrush"] = (133, 44, 14),
                ["SystemFillColorAttentionBrush"] = (180, 83, 9),
                ["SubtleFillColorSecondaryBrush"] = (253, 247, 240),
                ["SubtleFillColorTertiaryBrush"] = (245, 232, 218),
                ["SubtleFillColorDisabledBrush"] = (244, 240, 235),
            },
        },
    };

    public static ThemePreset Current { get; private set; } = Presets["desktwin"];
    public static string CurrentId => Current.Id;

    // الوضع الفعّال: الثيمات المفروضة (Cosmic وCodex داكن، Ember فاتح)
    // بتتجاوز وضع التطبيق زي أندرويد بالظبط، والباقي بيتبعه.
    public static ElementTheme EffectiveTheme(ElementTheme requested) => Current.ForcedMode switch
    {
        "dark" => ElementTheme.Dark,
        "light" => ElementTheme.Light,
        _ => requested,
    };

    public static void SetCurrent(string? id)
    {
        if (id is not null && Presets.TryGetValue(id, out var preset)) Current = preset;
    }

    public static bool TryResolve(string key, bool dark, out (int r, int g, int b) rgb)
    {
        var map = dark ? Current.Dark : Current.Light;
        return map.TryGetValue(key, out rgb);
    }

    public static (int r, int g, int b) FallbackAccent(bool dark) =>
        dark ? Current.FallbackAccentDark : Current.FallbackAccentLight;

    public static FontFamily FontFamily => new(Current.FontFamilyName);

    // تحديث لون التمييز في موارد التطبيق: قالب الزر في App.xaml بيستخدم
    // SystemAccentColorBrush في حالة الهوفر، وتعديل نفس كائن الفرشاة
    // بيوصّل اللون الجديد لكل الأزرار فورًا.
    public static void ApplyAccentResources()
    {
        try
        {
            var dark = WinUIHelpers.CurrentTheme == ElementTheme.Dark;
            var (r, g, b) = dark ? Current.AccentResourceDark : Current.AccentResourceLight;
            var color = Windows.UI.Color.FromArgb(255, (byte)r, (byte)g, (byte)b);
            Application.Current.Resources["SystemAccentColor"] = color;
            if (Application.Current.Resources["SystemAccentColorBrush"] is SolidColorBrush brush)
                brush.Color = color;
            else
                Application.Current.Resources["SystemAccentColorBrush"] = new SolidColorBrush(color);
        }
        catch { }
    }
}
