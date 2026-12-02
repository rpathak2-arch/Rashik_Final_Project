namespace Rashik_Final_Project;

public class OrderLine
{
    private int _quantity;

    public CafeMenuItem Item { get; }
    public CupSize Size { get; }

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (value < 1)
                throw new ArgumentOutOfRangeException(nameof(value), "Quantity must be at least 1.");

            _quantity = value;
        }
    }

    public OrderLine(CafeMenuItem item, CupSize size, int quantity)
    {
        Item = item ?? throw new ArgumentNullException(nameof(item));
        Size = size;
        Quantity = quantity;
    }

    public decimal UnitPrice => Item.CalculatePrice(Size);

    public decimal LineTotal => UnitPrice * Quantity;

    public override string ToString() =>
        $"{Quantity} x {Item.FormatLabel(Size)} - ${LineTotal:F2}";
}