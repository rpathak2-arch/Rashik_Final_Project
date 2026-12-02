namespace Rashik_Final_Project;

public class OrderRecord
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string ServiceType { get; set; } = string.Empty;
    public decimal GrandTotal { get; set; }
    public int ItemCount { get; set; }

    public override string ToString()
    {
        string itemWord = ItemCount == 1 ? "item" : "items";
        return $"#{Id} | {OrderDate:g} | {CustomerName} ({ServiceType}, {ItemCount} {itemWord}) - ${GrandTotal:F2}";
    }
}