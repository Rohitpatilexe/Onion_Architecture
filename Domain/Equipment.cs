namespace Domain;
public class Equipment{
    public Guid Id{get;set;};
    public string AssetTag{get;set:}=string.empty;
    public string ModelName{get;set;}=string.empty;
    public DateTime PurchaseDate{get;set;};
    public DateTime? WarrantyExpirationDate{get;set;};
    public EquipmentStatus {get;set;} =EquipmentStatus.Available;
    public Guid? AssignedEmployee {get;set;};
}