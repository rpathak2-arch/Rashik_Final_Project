using System.Text;
using Microsoft.Data.SqlClient;

namespace Rashik_Final_Project;

public partial class Form1 : Form
{
    private readonly ICafeRepository _repository;
    private readonly Order _currentOrder = new();
    private List<CafeMenuItem> _allMenuItems = [];
    private int? _selectedAdminItemId;

    public Form1()
    {
        InitializeComponent();

        string dbPath = Path.Combine(AppContext.BaseDirectory, "CafePos.db");
        _repository = new SqlCafeRepository("UcoCafePosDb");
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        _repository.InitializeDatabase();

        cboFilterCategory.Items.Add("All");
        foreach (Category category in Enum.GetValues<Category>())
        {
            cboFilterCategory.Items.Add(category);
            cboAdminCategory.Items.Add(category);
        }

        cboFilterCategory.SelectedIndex = 0;
        cboAdminCategory.SelectedIndex = 0;

        ReloadMenuFromDatabase();
        ReloadOrderHistory();
        RefreshOrderView();
    }

    // ---------- Database Loading & LINQ Filtering ----------

    private void ReloadMenuFromDatabase()
    {
        _allMenuItems = _repository.GetAllMenuItems();
        ApplyMenuFilter();

        // Bind DataGridView in Database Menu Manager tab
        dgvMenu.DataSource = null;
        dgvMenu.DataSource = _allMenuItems
            .Select(item => new
            {
                item.Id,
                item.Name,
                item.Category,
                BasePrice = $"${item.BasePrice:F2}",
                Type = item is DrinkItem ? "Drink (Sized)" : "Food (Flat)"
            })
            .ToList();
    }

    private void ApplyMenuFilter()
    {
        string search = txtSearchMenu.Text.Trim();
        string selectedCategory = cboFilterCategory.SelectedItem?.ToString() ?? "All";

        // LINQ query filtering and sorting menu items
        IEnumerable<CafeMenuItem> query = _allMenuItems;

        if (selectedCategory != "All" && Enum.TryParse(selectedCategory, out Category category))
        {
            query = query.Where(item => item.Category == category);
        }

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(item =>
                item.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        List<CafeMenuItem> filtered = query
            .OrderBy(item => item.Name)
            .ToList();

        cboMenu.DisplayMember = nameof(CafeMenuItem.Name);
        cboMenu.DataSource = filtered;

        if (filtered.Count == 0)
        {
            grpSize.Enabled = false;
        }
    }

    private void ReloadOrderHistory()
    {
        lstHistory.Items.Clear();
        foreach (OrderRecord record in _repository.GetAllOrders())
        {
            lstHistory.Items.Add(record);
        }
    }

    // ---------- Customer Name ----------

    private void txtLastName_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
            return;

        e.SuppressKeyPress = true;
        btnDisplayName.PerformClick();
    }

    private void btnDisplayName_Click(object sender, EventArgs e)
    {
        string firstName = txtFirstName.Text.Trim();
        string lastName = txtLastName.Text.Trim();

        if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
        {
            MessageBox.Show("Please enter a first and last name.", "Missing Name");
            return;
        }

        _currentOrder.CustomerName = $"{firstName} {lastName}";
        lblCustomerName.Text = $"Customer: {_currentOrder.CustomerName}";
        cboMenu.Focus();
    }

    // ---------- Filtering & Selection ----------

    private void FilterMenu_Changed(object sender, EventArgs e)
    {
        ApplyMenuFilter();
    }

    private void cboMenu_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cboMenu.SelectedItem is CafeMenuItem selectedItem)
        {
            // Polymorphic property: DrinkItem -> true, FoodItem -> false
            grpSize.Enabled = selectedItem.HasSizes;
        }
    }

    private void cboMenu_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
            return;

        e.SuppressKeyPress = true;
        btnAddItem.PerformClick();
    }

    // ---------- Order Building ----------

    private void btnAddItem_Click(object sender, EventArgs e)
    {
        if (cboMenu.SelectedItem is not CafeMenuItem product)
        {
            MessageBox.Show("Please select a menu item first.", "No Item Selected");
            return;
        }

        CupSize size = GetSelectedSize();
        int quantity = (int)nudQuantity.Value;

        _currentOrder.AddItem(product, size, quantity);
        RefreshOrderView();
        nudQuantity.Value = 1;
    }

    private void btnRemoveItem_Click(object sender, EventArgs e)
    {
        if (lstOrder.SelectedIndex == -1)
        {
            MessageBox.Show("Please select an item to remove.", "No Item Selected");
            return;
        }

        _currentOrder.RemoveAt(lstOrder.SelectedIndex);
        RefreshOrderView();
    }

    private void btnClearOrder_Click(object sender, EventArgs e)
    {
        _currentOrder.Clear();
        RefreshOrderView();
    }

    private CupSize GetSelectedSize()
    {
        if (rdoSmall.Checked) return CupSize.Small;
        if (rdoLarge.Checked) return CupSize.Large;
        return CupSize.Medium;
    }

    private void RefreshOrderView()
    {
        lstOrder.Items.Clear();
        foreach (OrderLine line in _currentOrder.Lines)
        {
            lstOrder.Items.Add(line);
        }

        lblRunningTotal.Text = $"Items Total: ${_currentOrder.ItemsTotal:F2}";
    }

    // ---------- Checkout & Database Save ----------

    private void btnSubmit_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_currentOrder.CustomerName))
        {
            MessageBox.Show("Please enter and display the customer name first.", "Missing Name");
            return;
        }

        if (_currentOrder.Lines.Count == 0)
        {
            MessageBox.Show("Your order is empty.", "Empty Order");
            return;
        }

        bool anyExtraChecked = chkExtraShot.Checked || chkWhippedCream.Checked || chkOatMilk.Checked;
        if (anyExtraChecked && !_currentOrder.HasDrinks)
        {
            MessageBox.Show(
                "Drink extras can only be added when your order includes at least one drink.",
                "No Drinks in Order");
            return;
        }

        _currentOrder.ExtraShot = chkExtraShot.Checked;
        _currentOrder.WhippedCream = chkWhippedCream.Checked;
        _currentOrder.OatMilk = chkOatMilk.Checked;
        _currentOrder.PromoCode = txtPromo.Text.Trim();
        _currentOrder.OrderDate = DateTime.Now;

        if (rdoDelivery.Checked)
        {
            _currentOrder.Service = ServiceType.Delivery;
        }
        else if (rdoFreeDelivery.Checked)
        {
            if (!_currentOrder.IsFreeDeliveryEligible)
            {
                MessageBox.Show(
                    $"Free delivery is only available for orders over ${Order.FreeDeliveryThreshold:F2}.",
                    "Delivery");
                return;
            }
            _currentOrder.Service = ServiceType.FreeDelivery;
        }
        else
        {
            _currentOrder.Service = ServiceType.DineIn;
        }

        string prompt = $"{_currentOrder.BuildSummaryText()}\nIs this your final order?";
        DialogResult result = MessageBox.Show(
            prompt,
            "Order Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            int savedId = _repository.SaveOrder(_currentOrder);
            ReloadOrderHistory();
            ResetPosForm();
            MessageBox.Show($"Order #{savedId} saved to database. Thank you!", "Order Complete");
        }
    }

    private void ResetPosForm()
    {
        _currentOrder.Clear();
        _currentOrder.CustomerName = string.Empty;

        RefreshOrderView();

        txtFirstName.Clear();
        txtLastName.Clear();
        lblCustomerName.Text = "Customer: (not set)";

        cboFilterCategory.SelectedIndex = 0;
        txtSearchMenu.Clear();
        nudQuantity.Value = 1;
        rdoMedium.Checked = true;

        chkExtraShot.Checked = false;
        chkWhippedCream.Checked = false;
        chkOatMilk.Checked = false;

        rdoDineIn.Checked = true;
        txtPromo.Clear();
    }

    // ---------- Reports & About ----------

    private void btnShowSales_Click(object sender, EventArgs e)
    {
        Dictionary<Category, decimal> sales = _repository.GetSalesByCategory();
        decimal grandSales = sales.Values.Sum();

        StringBuilder sb = new();
        sb.AppendLine("ALL-TIME DATABASE SALES BY CATEGORY");
        sb.AppendLine("====================================");
        sb.AppendLine();

        foreach (KeyValuePair<Category, decimal> pair in sales)
        {
            sb.AppendLine($"{pair.Key}: ${pair.Value:F2}");
        }

        sb.AppendLine();
        sb.AppendLine($"Total Revenue: ${grandSales:F2}");

        MessageBox.Show(sb.ToString(), "Database Sales Report");
    }

    private void btnAbout_Click(object sender, EventArgs e)
    {
        MessageBox.Show(
            "UCO Cafe POS System\n"+
            "Use promo code FINALPROJECT for 10% off your order.",
            "About Us");
    }

    // ---------- Database Menu Manager Tab (CRUD) ----------

    private void dgvMenu_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvMenu.CurrentRow?.DataBoundItem is null)
            return;

        if (dgvMenu.CurrentRow.Cells["Id"].Value is int id)
        {
            CafeMenuItem? item = _allMenuItems.FirstOrDefault(m => m.Id == id);
            if (item is not null)
            {
                _selectedAdminItemId = item.Id;
                txtAdminName.Text = item.Name;
                cboAdminCategory.SelectedItem = item.Category;
                nudAdminPrice.Value = item.BasePrice;
            }
        }
    }

    private void btnAdminAdd_Click(object sender, EventArgs e)
    {
        try
        {
            Category category = (Category)cboAdminCategory.SelectedItem!;
            CafeMenuItem newItem = CafeMenuItem.Create(txtAdminName.Text, category, nudAdminPrice.Value);

            _repository.AddMenuItem(newItem);
            ReloadMenuFromDatabase();
            ClearAdminFields();
            MessageBox.Show("Menu item added to SQLite database.", "Success");
        }
        catch (SqlException)
        {
            MessageBox.Show("An item with that name already exists in the database.", "Duplicate Item");
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Validation Error");
        }
    }

    private void btnAdminUpdate_Click(object sender, EventArgs e)
    {
        if (_selectedAdminItemId is null)
        {
            MessageBox.Show("Select a menu item row in the grid first.", "No Selection");
            return;
        }

        try
        {
            Category category = (Category)cboAdminCategory.SelectedItem!;
            CafeMenuItem updated = CafeMenuItem.Create(
                txtAdminName.Text,
                category,
                nudAdminPrice.Value,
                _selectedAdminItemId.Value);

            _repository.UpdateMenuItem(updated);
            ReloadMenuFromDatabase();
            ClearAdminFields();
            MessageBox.Show("Menu item updated in database.", "Updated");
        }
        catch (SqlException)
        {
            MessageBox.Show("Another menu item already uses that name.", "Duplicate Item");
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Validation Error");
        }
    }

    private void btnAdminDelete_Click(object sender, EventArgs e)
    {
        if (_selectedAdminItemId is null)
        {
            MessageBox.Show("Select a menu item row in the grid first.", "No Selection");
            return;
        }

        DialogResult confirm = MessageBox.Show(
            "Delete the selected menu item from the SQLite database?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm == DialogResult.Yes)
        {
            _repository.DeleteMenuItem(_selectedAdminItemId.Value);
            ReloadMenuFromDatabase();
            ClearAdminFields();
        }
    }

    private void btnAdminClear_Click(object sender, EventArgs e)
    {
        ClearAdminFields();
    }

    private void ClearAdminFields()
    {
        _selectedAdminItemId = null;
        txtAdminName.Clear();
        cboAdminCategory.SelectedIndex = 0;
        nudAdminPrice.Value = 3.50m;
        dgvMenu.ClearSelection();
    }
}