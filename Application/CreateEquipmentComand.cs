namespace Application;

public class CreateEquipmentCommand
{
    public string AssetTag { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public DateTime? WarrantyExpirationDate { get; set; }
}
