namespace AlbanStore.Services;

public class StoreSettings
{
    public string Name { get; set; } = "مصنع زبدة الريف";
    public string Currency { get; set; } = "د.م";
    public string WhatsApp { get; set; } = "";
    public string Phone { get; set; } = "";
    public int PointsPerOrder { get; set; } = 1;
    public int RewardThreshold { get; set; } = 10;

    public string Money(decimal value) => $"{value:0.##} {Currency}";
}
