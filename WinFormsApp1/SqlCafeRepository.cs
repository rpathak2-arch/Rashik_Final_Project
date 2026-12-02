using Microsoft.Data.SqlClient;

namespace Rashik_Final_Project;

public class SqlCafeRepository : ICafeRepository
{
    private readonly string _masterConnectionString;
    private readonly string _dbConnectionString;
    private readonly string _databaseName;

    public SqlCafeRepository(string databaseName = "UcoCafePosDb")
    {
        _databaseName = databaseName;
        _masterConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";
        _dbConnectionString = $@"Server=(localdb)\MSSQLLocalDB;Database={_databaseName};Trusted_Connection=True;TrustServerCertificate=True;";
    }

    public void InitializeDatabase()
    {
        // 1. Create the SQL Server LocalDB database if it does not exist yet
        using (SqlConnection masterConn = new(_masterConnectionString))
        {
            masterConn.Open();
            using SqlCommand createDbCmd = masterConn.CreateCommand();
            createDbCmd.CommandText = $"""
                IF DB_ID(N'{_databaseName}') IS NULL
                BEGIN
                    CREATE DATABASE [{_databaseName}];
                END
                """;
            createDbCmd.ExecuteNonQuery();
        }

        // 2. Create MenuItems, Orders, and OrderLines tables
        using SqlConnection connection = new(_dbConnectionString);
        connection.Open();

        using SqlCommand createTablesCmd = connection.CreateCommand();
        createTablesCmd.CommandText = """
            IF OBJECT_ID(N'dbo.MenuItems', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.MenuItems (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(100) NOT NULL UNIQUE,
                    Category NVARCHAR(50) NOT NULL,
                    BasePrice DECIMAL(10, 2) NOT NULL
                );
            END

            IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Orders (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    OrderDate DATETIME2 NOT NULL,
                    CustomerName NVARCHAR(100) NOT NULL,
                    ServiceType NVARCHAR(50) NOT NULL,
                    ExtraShot BIT NOT NULL,
                    WhippedCream BIT NOT NULL,
                    OatMilk BIT NOT NULL,
                    PromoCode NVARCHAR(50) NOT NULL,
                    ItemsTotal DECIMAL(10, 2) NOT NULL,
                    ExtrasTotal DECIMAL(10, 2) NOT NULL,
                    DeliveryFee DECIMAL(10, 2) NOT NULL,
                    Discount DECIMAL(10, 2) NOT NULL,
                    GrandTotal DECIMAL(10, 2) NOT NULL
                );
            END

            IF OBJECT_ID(N'dbo.OrderLines', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.OrderLines (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    OrderId INT NOT NULL,
                    ItemName NVARCHAR(100) NOT NULL,
                    Category NVARCHAR(50) NOT NULL,
                    Size NVARCHAR(30) NOT NULL,
                    Quantity INT NOT NULL,
                    UnitPrice DECIMAL(10, 2) NOT NULL,
                    LineTotal DECIMAL(10, 2) NOT NULL,
                    CONSTRAINT FK_OrderLines_Orders FOREIGN KEY (OrderId)
                        REFERENCES dbo.Orders(Id) ON DELETE CASCADE
                );
            END
            """;
        createTablesCmd.ExecuteNonQuery();

        // 3. Seed default menu items if table is empty
        using SqlCommand countCmd = connection.CreateCommand();
        countCmd.CommandText = "SELECT COUNT(*) FROM dbo.MenuItems;";
        int existingCount = Convert.ToInt32(countCmd.ExecuteScalar());

        if (existingCount == 0)
        {
            List<CafeMenuItem> defaults =
            [
                CafeMenuItem.Create("Americano", Category.Coffee, 3.25m),
                CafeMenuItem.Create("Latte", Category.Coffee, 4.25m),
                CafeMenuItem.Create("Cappuccino", Category.Coffee, 4.00m),
                CafeMenuItem.Create("Matcha Tea", Category.Tea, 4.50m),
                CafeMenuItem.Create("Chai Latte", Category.Tea, 4.10m),
                CafeMenuItem.Create("Blueberry Muffin", Category.Pastry, 2.95m),
                CafeMenuItem.Create("Butter Croissant", Category.Pastry, 3.15m),
                CafeMenuItem.Create("Turkey Club", Category.Sandwich, 6.75m),
                CafeMenuItem.Create("Caprese Panini", Category.Sandwich, 6.50m)
            ];

            foreach (CafeMenuItem item in defaults)
            {
                AddMenuItem(item);
            }
        }
    }

    public List<CafeMenuItem> GetAllMenuItems()
    {
        List<CafeMenuItem> items = [];

        using SqlConnection connection = new(_dbConnectionString);
        connection.Open();

        using SqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, Name, Category, BasePrice FROM dbo.MenuItems ORDER BY Name;";

        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            string name = reader.GetString(1);
            Category category = Enum.Parse<Category>(reader.GetString(2));
            decimal basePrice = reader.GetDecimal(3);

            items.Add(CafeMenuItem.Create(name, category, basePrice, id));
        }

        return items;
    }

    public void AddMenuItem(CafeMenuItem item)
    {
        using SqlConnection connection = new(_dbConnectionString);
        connection.Open();

        using SqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = """
            INSERT INTO dbo.MenuItems (Name, Category, BasePrice)
            VALUES (@name, @category, @price);
            """;
        cmd.Parameters.AddWithValue("@name", item.Name);
        cmd.Parameters.AddWithValue("@category", item.Category.ToString());
        cmd.Parameters.AddWithValue("@price", item.BasePrice);
        cmd.ExecuteNonQuery();
    }

    public void UpdateMenuItem(CafeMenuItem item)
    {
        using SqlConnection connection = new(_dbConnectionString);
        connection.Open();

        using SqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = """
            UPDATE dbo.MenuItems
            SET Name = @name,
                Category = @category,
                BasePrice = @price
            WHERE Id = @id;
            """;
        cmd.Parameters.AddWithValue("@name", item.Name);
        cmd.Parameters.AddWithValue("@category", item.Category.ToString());
        cmd.Parameters.AddWithValue("@price", item.BasePrice);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
    }

    public void DeleteMenuItem(int id)
    {
        using SqlConnection connection = new(_dbConnectionString);
        connection.Open();

        using SqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM dbo.MenuItems WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public int SaveOrder(Order order)
    {
        using SqlConnection connection = new(_dbConnectionString);
        connection.Open();

        using SqlTransaction transaction = connection.BeginTransaction();

        using SqlCommand orderCmd = connection.CreateCommand();
        orderCmd.Transaction = transaction;
        orderCmd.CommandText = """
            INSERT INTO dbo.Orders
                (OrderDate, CustomerName, ServiceType, ExtraShot, WhippedCream, OatMilk,
                 PromoCode, ItemsTotal, ExtrasTotal, DeliveryFee, Discount, GrandTotal)
            VALUES
                (@date, @customer, @service, @shot, @whip, @oat,
                 @promo, @itemsTotal, @extrasTotal, @deliveryFee, @discount, @grandTotal);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;

        orderCmd.Parameters.AddWithValue("@date", order.OrderDate);
        orderCmd.Parameters.AddWithValue("@customer", order.CustomerName);
        orderCmd.Parameters.AddWithValue("@service", order.ServiceDisplayName);
        orderCmd.Parameters.AddWithValue("@shot", order.ExtraShot);
        orderCmd.Parameters.AddWithValue("@whip", order.WhippedCream);
        orderCmd.Parameters.AddWithValue("@oat", order.OatMilk);
        orderCmd.Parameters.AddWithValue("@promo", order.PromoCode);
        orderCmd.Parameters.AddWithValue("@itemsTotal", order.ItemsTotal);
        orderCmd.Parameters.AddWithValue("@extrasTotal", order.ExtrasTotal);
        orderCmd.Parameters.AddWithValue("@deliveryFee", order.DeliveryFee);
        orderCmd.Parameters.AddWithValue("@discount", order.Discount);
        orderCmd.Parameters.AddWithValue("@grandTotal", order.GrandTotal);

        int newOrderId = Convert.ToInt32(orderCmd.ExecuteScalar());

        foreach (OrderLine line in order.Lines)
        {
            using SqlCommand lineCmd = connection.CreateCommand();
            lineCmd.Transaction = transaction;
            lineCmd.CommandText = """
                INSERT INTO dbo.OrderLines
                    (OrderId, ItemName, Category, Size, Quantity, UnitPrice, LineTotal)
                VALUES
                    (@orderId, @itemName, @category, @size, @qty, @unitPrice, @lineTotal);
                """;
            lineCmd.Parameters.AddWithValue("@orderId", newOrderId);
            lineCmd.Parameters.AddWithValue("@itemName", line.Item.Name);
            lineCmd.Parameters.AddWithValue("@category", line.Item.Category.ToString());
            lineCmd.Parameters.AddWithValue("@size", line.Item.HasSizes ? line.Size.ToString() : "Standard");
            lineCmd.Parameters.AddWithValue("@qty", line.Quantity);
            lineCmd.Parameters.AddWithValue("@unitPrice", line.UnitPrice);
            lineCmd.Parameters.AddWithValue("@lineTotal", line.LineTotal);
            lineCmd.ExecuteNonQuery();
        }

        transaction.Commit();
        order.Id = newOrderId;
        return newOrderId;
    }

    public List<OrderRecord> GetAllOrders()
    {
        List<OrderRecord> records = [];

        using SqlConnection connection = new(_dbConnectionString);
        connection.Open();

        using SqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT o.Id,
                   o.OrderDate,
                   o.CustomerName,
                   o.ServiceType,
                   o.GrandTotal,
                   ISNULL(SUM(ol.Quantity), 0) AS ItemCount
            FROM dbo.Orders o
            LEFT JOIN dbo.OrderLines ol ON o.Id = ol.OrderId
            GROUP BY o.Id, o.OrderDate, o.CustomerName, o.ServiceType, o.GrandTotal
            ORDER BY o.Id DESC;
            """;

        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new OrderRecord
            {
                Id = reader.GetInt32(0),
                OrderDate = reader.GetDateTime(1),
                CustomerName = reader.GetString(2),
                ServiceType = reader.GetString(3),
                GrandTotal = reader.GetDecimal(4),
                ItemCount = reader.GetInt32(5)
            });
        }

        return records;
    }

    public Dictionary<Category, decimal> GetSalesByCategory()
    {
        Dictionary<Category, decimal> totals = Enum.GetValues<Category>()
            .ToDictionary(c => c, _ => 0m);

        using SqlConnection connection = new(_dbConnectionString);
        connection.Open();

        using SqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT Category, ISNULL(SUM(LineTotal), 0)
            FROM dbo.OrderLines
            GROUP BY Category;
            """;

        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            if (Enum.TryParse(reader.GetString(0), out Category cat))
            {
                totals[cat] = reader.GetDecimal(1);
            }
        }

        return totals;
    }
}