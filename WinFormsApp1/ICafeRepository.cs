namespace Rashik_Final_Project;

public interface ICafeRepository
{
    void InitializeDatabase();

    // Menu CRUD
    List<CafeMenuItem> GetAllMenuItems();
    void AddMenuItem(CafeMenuItem item);
    void UpdateMenuItem(CafeMenuItem item);
    void DeleteMenuItem(int id);

    // Orders & Reporting
    int SaveOrder(Order order);
    List<OrderRecord> GetAllOrders();
    Dictionary<Category, decimal> GetSalesByCategory();
}