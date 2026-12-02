using System.Text;

namespace Rashik_Final_Project;

public enum ServiceType
{
    DineIn,
    Delivery,
    FreeDelivery
}

public class Order
{
    public const decimal ExtraShotPrice = 0.75m;
    public const decimal WhippedCreamPrice = 0.50m;
    public const decimal OatMilkPrice = 0.60m;
    public const decimal DeliveryCharge = 3.00m;
    public const decimal FreeDeliveryThreshold = 20.00m;
    public const string ValidPromoCode = "FINALPROJECT";

    private readonly List<OrderLine> _lines = [];

    public int Id { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public string CustomerName { get; set; } = string.Empty;

    public bool ExtraShot { get; set; }
    public bool WhippedCream { get; set; }
    public bool OatMilk { get; set; }

    public ServiceType Service { get; set; } = ServiceType.DineIn;
    public string PromoCode { get; set; } = string.Empty;

    public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();

    public bool HasDrinks => _lines.Any(l => l.Item.HasSizes);

    public void AddItem(CafeMenuItem item, CupSize size, int quantity)
    {
        ArgumentNullException.ThrowIfNull(item);

        OrderLine? existing = _lines.FirstOrDefault(l =>
            l.Item.Name.Equals(item.Name, StringComparison.OrdinalIgnoreCase) &&
            (!item.HasSizes || l.Size == size));

        if (existing is not null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            _lines.Add(new OrderLine(item, size, quantity));
        }
    }

    public void RemoveAt(int index)
    {
        if (index >= 0 && index < _lines.Count)
            _lines.RemoveAt(index);
    }

    public void Clear()
    {
        _lines.Clear();
        ExtraShot = false;
        WhippedCream = false;
        OatMilk = false;
        Service = ServiceType.DineIn;
        PromoCode = string.Empty;
    }

    public decimal ItemsTotal => _lines.Sum(l => l.LineTotal);

    public decimal ExtrasTotal
    {
        get
        {
            decimal total = 0m;
            if (ExtraShot) total += ExtraShotPrice;
            if (WhippedCream) total += WhippedCreamPrice;
            if (OatMilk) total += OatMilkPrice;
            return total;
        }
    }

    public bool IsFreeDeliveryEligible => (ItemsTotal + ExtrasTotal) > FreeDeliveryThreshold;

    public decimal DeliveryFee => Service == ServiceType.Delivery ? DeliveryCharge : 0m;

    public decimal Subtotal => ItemsTotal + ExtrasTotal + DeliveryFee;

    public bool IsPromoApplied =>
        PromoCode.Trim().Equals(ValidPromoCode, StringComparison.OrdinalIgnoreCase);

    public decimal Discount => IsPromoApplied ? Math.Round(Subtotal * 0.10m, 2) : 0m;

    public decimal GrandTotal => Subtotal - Discount;

    public string ServiceDisplayName => Service switch
    {
        ServiceType.DineIn => "Dine In",
        ServiceType.Delivery => "Delivery",
        ServiceType.FreeDelivery => "Free Delivery",
        _ => "Dine In"
    };

    public string BuildSummaryText()
    {
        StringBuilder sb = new();
        sb.AppendLine("ORDER SUMMARY");
        sb.AppendLine("========================");
        sb.AppendLine();
        sb.AppendLine($"Customer: {CustomerName}");
        sb.AppendLine();
        sb.AppendLine("Items:");
        foreach (OrderLine line in _lines)
            sb.AppendLine(line.ToString());

        sb.AppendLine();
        sb.AppendLine("Extras:");
        if (!ExtraShot && !WhippedCream && !OatMilk)
        {
            sb.AppendLine("None");
        }
        else
        {
            if (ExtraShot) sb.AppendLine($"Extra Shot - ${ExtraShotPrice:F2}");
            if (WhippedCream) sb.AppendLine($"Whipped Cream - ${WhippedCreamPrice:F2}");
            if (OatMilk) sb.AppendLine($"Oat Milk - ${OatMilkPrice:F2}");
        }

        sb.AppendLine();
        sb.AppendLine($"Service: {ServiceDisplayName}");
        sb.AppendLine("------------------------");
        sb.AppendLine($"Items Total: ${ItemsTotal:F2}");
        sb.AppendLine($"Extras Total: ${ExtrasTotal:F2}");
        sb.AppendLine($"Delivery: ${DeliveryFee:F2}");
        sb.AppendLine($"Promo Discount: -${Discount:F2}");
        sb.AppendLine($"Total Cost: ${GrandTotal:F2}");

        return sb.ToString();
    }
}