namespace AlbanStore.Data;

/// <summary>The 27 Egyptian governorates (the Arabic name is the stored value).</summary>
public static class Governorates
{
    public static readonly IReadOnlyList<string> All =
    [
        "القاهرة", "الجيزة", "الإسكندرية", "القليوبية", "الشرقية", "الدقهلية", "الغربية",
        "المنوفية", "البحيرة", "كفر الشيخ", "دمياط", "بورسعيد", "الإسماعيلية", "السويس",
        "شمال سيناء", "جنوب سيناء", "الفيوم", "بني سويف", "المنيا", "أسيوط", "سوهاج",
        "قنا", "الأقصر", "أسوان", "البحر الأحمر", "الوادي الجديد", "مطروح"
    ];

    public static bool IsValid(string? value) => value is not null && All.Contains(value);
}
