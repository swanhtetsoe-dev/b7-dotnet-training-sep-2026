namespace Sep2026.SwanHtetSoe.WalletShop.Models.RequestModels;

public class WalletUpdateRequestModel
{
    public string? Name { get; set; }
    public string? Brand { get; set; }
    public int? Gender { get; set; }
    public string? Color { get; set; }
    public decimal? Price { get; set; }
    public int? StockQuantity { get; set; }
}
