namespace Rashik_Final_Project;

public enum Category
{
    Coffee,
    Tea,
    Pastry,
    Sandwich
}

public enum CupSize
{
    Small,
    Medium,
    Large
}

public abstract class CafeMenuItem
{
    private string _name = string.Empty;
    private decimal _basePrice;

    public int Id { get; set; }
    public Category Category { get; }
    public abstract bool HasSizes { get; }

    protected CafeMenuItem(string name, Category category, decimal basePrice, int id = 0)
    {
        Id = id;
        Name = name;
        Category = category;
        BasePrice = basePrice;
    }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Item name cannot be empty.", nameof(value));

            _name = value.Trim();
        }
    }

    public decimal BasePrice
    {
        get => _basePrice;
        set
        {
            if (value < 0)
                throw new ArgumentException("Price cannot be negative.", nameof(value));

            _basePrice = value;
        }
    }

    public abstract decimal CalculatePrice(CupSize size);

    public virtual string FormatLabel(CupSize size) => Name;

    public static CafeMenuItem Create(string name, Category category, decimal basePrice, int id = 0) =>
        category is Category.Coffee or Category.Tea
            ? new DrinkItem(name, category, basePrice, id)
            : new FoodItem(name, category, basePrice, id);
}

public sealed class DrinkItem : CafeMenuItem
{
    public DrinkItem(string name, Category category, decimal basePrice, int id = 0)
        : base(name, category, basePrice, id)
    {
        if (category is not (Category.Coffee or Category.Tea))
            throw new ArgumentException("DrinkItem must have Coffee or Tea category.", nameof(category));
    }

    public override bool HasSizes => true;

    public override decimal CalculatePrice(CupSize size)
    {
        decimal surcharge = size switch
        {
            CupSize.Small => 0.00m,
            CupSize.Medium => 0.50m,
            CupSize.Large => 1.00m,
            _ => throw new ArgumentOutOfRangeException(nameof(size), "Invalid cup size.")
        };

        return BasePrice + surcharge;
    }

    public override string FormatLabel(CupSize size) => $"{Name} ({size})";
}

public sealed class FoodItem : CafeMenuItem
{
    public FoodItem(string name, Category category, decimal basePrice, int id = 0)
        : base(name, category, basePrice, id)
    {
        if (category is not (Category.Pastry or Category.Sandwich))
            throw new ArgumentException("FoodItem must have Pastry or Sandwich category.", nameof(category));
    }

    public override bool HasSizes => false;

    public override decimal CalculatePrice(CupSize size) => BasePrice;
}