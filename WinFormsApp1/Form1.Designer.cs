#nullable disable
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Rashik_Final_Project
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tabMain = new TabControl();
            tabPos = new TabPage();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            btnDisplayName = new Button();
            lblCustomerName = new Label();
            lblFilterCategory = new Label();
            cboFilterCategory = new ComboBox();
            lblSearch = new Label();
            txtSearchMenu = new TextBox();
            lblMenu = new Label();
            cboMenu = new ComboBox();
            lblQty = new Label();
            nudQuantity = new NumericUpDown();
            btnAddItem = new Button();
            grpSize = new GroupBox();
            rdoSmall = new RadioButton();
            rdoMedium = new RadioButton();
            rdoLarge = new RadioButton();
            grpExtras = new GroupBox();
            chkExtraShot = new CheckBox();
            chkWhippedCream = new CheckBox();
            chkOatMilk = new CheckBox();
            grpService = new GroupBox();
            rdoDineIn = new RadioButton();
            rdoDelivery = new RadioButton();
            rdoFreeDelivery = new RadioButton();
            lblPromo = new Label();
            txtPromo = new TextBox();
            lblOrder = new Label();
            lstOrder = new ListBox();
            btnRemoveItem = new Button();
            btnClearOrder = new Button();
            lblRunningTotal = new Label();
            lblHistory = new Label();
            lstHistory = new ListBox();
            btnSubmit = new Button();
            btnShowSales = new Button();
            btnAbout = new Button();
            tabAdmin = new TabPage();
            dgvMenu = new DataGridView();
            grpManageItem = new GroupBox();
            lblAdminName = new Label();
            txtAdminName = new TextBox();
            lblAdminCategory = new Label();
            cboAdminCategory = new ComboBox();
            lblAdminPrice = new Label();
            nudAdminPrice = new NumericUpDown();
            btnAdminAdd = new Button();
            btnAdminUpdate = new Button();
            btnAdminDelete = new Button();
            btnAdminClear = new Button();
            tabMain.SuspendLayout();
            tabPos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            grpSize.SuspendLayout();
            grpExtras.SuspendLayout();
            grpService.SuspendLayout();
            tabAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).BeginInit();
            grpManageItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdminPrice).BeginInit();
            SuspendLayout();
            //
            // tabMain
            //
            tabMain.Controls.Add(tabPos);
            tabMain.Controls.Add(tabAdmin);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(830, 545);
            tabMain.TabIndex = 0;
            //
            // tabPos
            //
            tabPos.BackColor = SystemColors.Control;
            tabPos.Controls.Add(lblFirstName);
            tabPos.Controls.Add(txtFirstName);
            tabPos.Controls.Add(lblLastName);
            tabPos.Controls.Add(txtLastName);
            tabPos.Controls.Add(btnDisplayName);
            tabPos.Controls.Add(lblCustomerName);
            tabPos.Controls.Add(lblFilterCategory);
            tabPos.Controls.Add(cboFilterCategory);
            tabPos.Controls.Add(lblSearch);
            tabPos.Controls.Add(txtSearchMenu);
            tabPos.Controls.Add(lblMenu);
            tabPos.Controls.Add(cboMenu);
            tabPos.Controls.Add(lblQty);
            tabPos.Controls.Add(nudQuantity);
            tabPos.Controls.Add(btnAddItem);
            tabPos.Controls.Add(grpSize);
            tabPos.Controls.Add(grpExtras);
            tabPos.Controls.Add(grpService);
            tabPos.Controls.Add(lblPromo);
            tabPos.Controls.Add(txtPromo);
            tabPos.Controls.Add(lblOrder);
            tabPos.Controls.Add(lstOrder);
            tabPos.Controls.Add(btnRemoveItem);
            tabPos.Controls.Add(btnClearOrder);
            tabPos.Controls.Add(lblRunningTotal);
            tabPos.Controls.Add(lblHistory);
            tabPos.Controls.Add(lstHistory);
            tabPos.Controls.Add(btnSubmit);
            tabPos.Controls.Add(btnShowSales);
            tabPos.Controls.Add(btnAbout);
            tabPos.Location = new Point(4, 24);
            tabPos.Name = "tabPos";
            tabPos.Padding = new Padding(3);
            tabPos.Size = new Size(822, 517);
            tabPos.TabIndex = 0;
            tabPos.Text = "Point of Sale";
            //
            // lblFirstName
            //
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(15, 18);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(64, 15);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First name:";
            //
            // txtFirstName
            //
            txtFirstName.Location = new Point(85, 14);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(105, 23);
            txtFirstName.TabIndex = 1;
            //
            // lblLastName
            //
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(203, 18);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(63, 15);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Last name:";
            //
            // txtLastName
            //
            txtLastName.Location = new Point(272, 14);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(105, 23);
            txtLastName.TabIndex = 3;
            txtLastName.KeyDown += txtLastName_KeyDown;
            //
            // btnDisplayName
            //
            btnDisplayName.Location = new Point(390, 12);
            btnDisplayName.Name = "btnDisplayName";
            btnDisplayName.Size = new Size(105, 27);
            btnDisplayName.TabIndex = 4;
            btnDisplayName.Text = "Display name";
            btnDisplayName.UseVisualStyleBackColor = true;
            btnDisplayName.Click += btnDisplayName_Click;
            //
            // lblCustomerName
            //
            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 9F, FontStyle.Bold);
            lblCustomerName.Location = new Point(515, 18);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(122, 15);
            lblCustomerName.TabIndex = 5;
            lblCustomerName.Text = "Customer: (not set)";
            //
            // lblFilterCategory
            //
            lblFilterCategory.AutoSize = true;
            lblFilterCategory.Location = new Point(15, 56);
            lblFilterCategory.Name = "lblFilterCategory";
            lblFilterCategory.Size = new Size(58, 15);
            lblFilterCategory.TabIndex = 6;
            lblFilterCategory.Text = "Category:";
            //
            // cboFilterCategory
            //
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.FormattingEnabled = true;
            cboFilterCategory.Location = new Point(85, 52);
            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.Size = new Size(110, 23);
            cboFilterCategory.TabIndex = 7;
            cboFilterCategory.SelectedIndexChanged += FilterMenu_Changed;
            //
            // lblSearch
            //
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(205, 56);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(45, 15);
            lblSearch.TabIndex = 8;
            lblSearch.Text = "Search:";
            //
            // txtSearchMenu
            //
            txtSearchMenu.Location = new Point(255, 52);
            txtSearchMenu.Name = "txtSearchMenu";
            txtSearchMenu.PlaceholderText = "Filter items...";
            txtSearchMenu.Size = new Size(133, 23);
            txtSearchMenu.TabIndex = 9;
            txtSearchMenu.TextChanged += FilterMenu_Changed;
            //
            // lblMenu
            //
            lblMenu.AutoSize = true;
            lblMenu.Location = new Point(15, 92);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(64, 15);
            lblMenu.TabIndex = 10;
            lblMenu.Text = "Menu item:";
            //
            // cboMenu
            //
            cboMenu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMenu.FormattingEnabled = true;
            cboMenu.Location = new Point(85, 88);
            cboMenu.Name = "cboMenu";
            cboMenu.Size = new Size(195, 23);
            cboMenu.TabIndex = 11;
            cboMenu.SelectedIndexChanged += cboMenu_SelectedIndexChanged;
            cboMenu.KeyDown += cboMenu_KeyDown;
            //
            // lblQty
            //
            lblQty.AutoSize = true;
            lblQty.Location = new Point(292, 92);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(28, 15);
            lblQty.TabIndex = 12;
            lblQty.Text = "Qty:";
            //
            // nudQuantity
            //
            nudQuantity.Location = new Point(328, 88);
            nudQuantity.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(60, 23);
            nudQuantity.TabIndex = 13;
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnAddItem
            //
            btnAddItem.Location = new Point(15, 122);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(373, 30);
            btnAddItem.TabIndex = 14;
            btnAddItem.Text = "Add to order";
            btnAddItem.UseVisualStyleBackColor = true;
            btnAddItem.Click += btnAddItem_Click;
            //
            // grpSize
            //
            grpSize.Controls.Add(rdoSmall);
            grpSize.Controls.Add(rdoMedium);
            grpSize.Controls.Add(rdoLarge);
            grpSize.Location = new Point(15, 162);
            grpSize.Name = "grpSize";
            grpSize.Size = new Size(373, 55);
            grpSize.TabIndex = 15;
            grpSize.TabStop = false;
            grpSize.Text = "Size (drinks only: Medium +$0.50, Large +$1.00)";
            //
            // rdoSmall
            //
            rdoSmall.AutoSize = true;
            rdoSmall.Location = new Point(15, 24);
            rdoSmall.Name = "rdoSmall";
            rdoSmall.Size = new Size(56, 19);
            rdoSmall.TabIndex = 0;
            rdoSmall.Text = "Small";
            rdoSmall.UseVisualStyleBackColor = true;
            //
            // rdoMedium
            //
            rdoMedium.AutoSize = true;
            rdoMedium.Checked = true;
            rdoMedium.Location = new Point(135, 24);
            rdoMedium.Name = "rdoMedium";
            rdoMedium.Size = new Size(69, 19);
            rdoMedium.TabIndex = 1;
            rdoMedium.TabStop = true;
            rdoMedium.Text = "Medium";
            rdoMedium.UseVisualStyleBackColor = true;
            //
            // rdoLarge
            //
            rdoLarge.AutoSize = true;
            rdoLarge.Location = new Point(255, 24);
            rdoLarge.Name = "rdoLarge";
            rdoLarge.Size = new Size(55, 19);
            rdoLarge.TabIndex = 2;
            rdoLarge.Text = "Large";
            rdoLarge.UseVisualStyleBackColor = true;
            //
            // grpExtras
            //
            grpExtras.Controls.Add(chkExtraShot);
            grpExtras.Controls.Add(chkWhippedCream);
            grpExtras.Controls.Add(chkOatMilk);
            grpExtras.Location = new Point(15, 225);
            grpExtras.Name = "grpExtras";
            grpExtras.Size = new Size(373, 102);
            grpExtras.TabIndex = 16;
            grpExtras.TabStop = false;
            grpExtras.Text = "Drink Extras (applies when order includes a drink)";
            //
            // chkExtraShot
            //
            chkExtraShot.AutoSize = true;
            chkExtraShot.Location = new Point(15, 23);
            chkExtraShot.Name = "chkExtraShot";
            chkExtraShot.Size = new Size(130, 19);
            chkExtraShot.TabIndex = 0;
            chkExtraShot.Text = "Extra shot (+$0.75)";
            chkExtraShot.UseVisualStyleBackColor = true;
            //
            // chkWhippedCream
            //
            chkWhippedCream.AutoSize = true;
            chkWhippedCream.Location = new Point(15, 48);
            chkWhippedCream.Name = "chkWhippedCream";
            chkWhippedCream.Size = new Size(160, 19);
            chkWhippedCream.TabIndex = 1;
            chkWhippedCream.Text = "Whipped cream (+$0.50)";
            chkWhippedCream.UseVisualStyleBackColor = true;
            //
            // chkOatMilk
            //
            chkOatMilk.AutoSize = true;
            chkOatMilk.Location = new Point(15, 73);
            chkOatMilk.Name = "chkOatMilk";
            chkOatMilk.Size = new Size(125, 19);
            chkOatMilk.TabIndex = 2;
            chkOatMilk.Text = "Oat milk (+$0.60)";
            chkOatMilk.UseVisualStyleBackColor = true;
            //
            // grpService
            //
            grpService.Controls.Add(rdoDineIn);
            grpService.Controls.Add(rdoDelivery);
            grpService.Controls.Add(rdoFreeDelivery);
            grpService.Location = new Point(15, 335);
            grpService.Name = "grpService";
            grpService.Size = new Size(373, 102);
            grpService.TabIndex = 17;
            grpService.TabStop = false;
            grpService.Text = "Service";
            //
            // rdoDineIn
            //
            rdoDineIn.AutoSize = true;
            rdoDineIn.Checked = true;
            rdoDineIn.Location = new Point(15, 23);
            rdoDineIn.Name = "rdoDineIn";
            rdoDineIn.Size = new Size(65, 19);
            rdoDineIn.TabIndex = 0;
            rdoDineIn.TabStop = true;
            rdoDineIn.Text = "Dine in";
            rdoDineIn.UseVisualStyleBackColor = true;
            //
            // rdoDelivery
            //
            rdoDelivery.AutoSize = true;
            rdoDelivery.Location = new Point(15, 48);
            rdoDelivery.Name = "rdoDelivery";
            rdoDelivery.Size = new Size(116, 19);
            rdoDelivery.TabIndex = 1;
            rdoDelivery.Text = "Delivery ($3.00)";
            rdoDelivery.UseVisualStyleBackColor = true;
            //
            // rdoFreeDelivery
            //
            rdoFreeDelivery.AutoSize = true;
            rdoFreeDelivery.Location = new Point(15, 73);
            rdoFreeDelivery.Name = "rdoFreeDelivery";
            rdoFreeDelivery.Size = new Size(165, 19);
            rdoFreeDelivery.TabIndex = 2;
            rdoFreeDelivery.Text = "Free delivery (over $20)";
            rdoFreeDelivery.UseVisualStyleBackColor = true;
            //
            // lblPromo
            //
            lblPromo.AutoSize = true;
            lblPromo.Location = new Point(15, 456);
            lblPromo.Name = "lblPromo";
            lblPromo.Size = new Size(70, 15);
            lblPromo.TabIndex = 18;
            lblPromo.Text = "Promo code:";
            //
            // txtPromo
            //
            txtPromo.Location = new Point(95, 452);
            txtPromo.Name = "txtPromo";
            txtPromo.PlaceholderText = "CAFE10";
            txtPromo.Size = new Size(120, 23);
            txtPromo.TabIndex = 19;
            //
            // lblOrder
            //
            lblOrder.AutoSize = true;
            lblOrder.Location = new Point(415, 56);
            lblOrder.Name = "lblOrder";
            lblOrder.Size = new Size(78, 15);
            lblOrder.TabIndex = 20;
            lblOrder.Text = "Current order:";
            //
            // lstOrder
            //
            lstOrder.FormattingEnabled = true;
            lstOrder.IntegralHeight = false;
            lstOrder.ItemHeight = 15;
            lstOrder.Location = new Point(415, 76);
            lstOrder.Name = "lstOrder";
            lstOrder.Size = new Size(385, 165);
            lstOrder.TabIndex = 21;
            //
            // btnRemoveItem
            //
            btnRemoveItem.Location = new Point(415, 249);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(120, 28);
            btnRemoveItem.TabIndex = 22;
            btnRemoveItem.Text = "Remove selected";
            btnRemoveItem.UseVisualStyleBackColor = true;
            btnRemoveItem.Click += btnRemoveItem_Click;
            //
            // btnClearOrder
            //
            btnClearOrder.Location = new Point(542, 249);
            btnClearOrder.Name = "btnClearOrder";
            btnClearOrder.Size = new Size(95, 28);
            btnClearOrder.TabIndex = 23;
            btnClearOrder.Text = "Clear order";
            btnClearOrder.UseVisualStyleBackColor = true;
            btnClearOrder.Click += btnClearOrder_Click;
            //
            // lblRunningTotal
            //
            lblRunningTotal.AutoSize = true;
            lblRunningTotal.Font = new System.Drawing.Font("Segoe UI", 9F, FontStyle.Bold);
            lblRunningTotal.Location = new Point(655, 255);
            lblRunningTotal.Name = "lblRunningTotal";
            lblRunningTotal.Size = new Size(112, 15);
            lblRunningTotal.TabIndex = 24;
            lblRunningTotal.Text = "Items Total: $0.00";
            //
            // lblHistory
            //
            lblHistory.AutoSize = true;
            lblHistory.Location = new Point(415, 294);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new Size(146, 15);
            lblHistory.TabIndex = 25;
            lblHistory.Text = "Saved database orders:";
            //
            // lstHistory
            //
            lstHistory.FormattingEnabled = true;
            lstHistory.HorizontalScrollbar = true;
            lstHistory.IntegralHeight = false;
            lstHistory.ItemHeight = 15;
            lstHistory.Location = new Point(415, 314);
            lstHistory.Name = "lstHistory";
            lstHistory.Size = new Size(385, 123);
            lstHistory.TabIndex = 26;
            //
            // btnSubmit
            //
            btnSubmit.Location = new Point(415, 448);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(130, 32);
            btnSubmit.TabIndex = 27;
            btnSubmit.Text = "Submit order";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            //
            // btnShowSales
            //
            btnShowSales.Location = new Point(555, 448);
            btnShowSales.Name = "btnShowSales";
            btnShowSales.Size = new Size(125, 32);
            btnShowSales.TabIndex = 28;
            btnShowSales.Text = "Sales report";
            btnShowSales.UseVisualStyleBackColor = true;
            btnShowSales.Click += btnShowSales_Click;
            //
            // btnAbout
            //
            btnAbout.Location = new Point(690, 448);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(110, 32);
            btnAbout.TabIndex = 29;
            btnAbout.Text = "About";
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += btnAbout_Click;
            //
            // tabAdmin
            //
            tabAdmin.BackColor = SystemColors.Control;
            tabAdmin.Controls.Add(dgvMenu);
            tabAdmin.Controls.Add(grpManageItem);
            tabAdmin.Location = new Point(4, 24);
            tabAdmin.Name = "tabAdmin";
            tabAdmin.Padding = new Padding(3);
            tabAdmin.Size = new Size(822, 517);
            tabAdmin.TabIndex = 1;
            tabAdmin.Text = "Database Menu Manager";
            //
            // dgvMenu
            //
            dgvMenu.AllowUserToAddRows = false;
            dgvMenu.AllowUserToDeleteRows = false;
            dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMenu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMenu.Location = new Point(15, 15);
            dgvMenu.MultiSelect = false;
            dgvMenu.Name = "dgvMenu";
            dgvMenu.ReadOnly = true;
            dgvMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMenu.Size = new Size(790, 330);
            dgvMenu.TabIndex = 0;
            dgvMenu.SelectionChanged += dgvMenu_SelectionChanged;
            //
            // grpManageItem
            //
            grpManageItem.Controls.Add(lblAdminName);
            grpManageItem.Controls.Add(txtAdminName);
            grpManageItem.Controls.Add(lblAdminCategory);
            grpManageItem.Controls.Add(cboAdminCategory);
            grpManageItem.Controls.Add(lblAdminPrice);
            grpManageItem.Controls.Add(nudAdminPrice);
            grpManageItem.Controls.Add(btnAdminAdd);
            grpManageItem.Controls.Add(btnAdminUpdate);
            grpManageItem.Controls.Add(btnAdminDelete);
            grpManageItem.Controls.Add(btnAdminClear);
            grpManageItem.Location = new Point(15, 360);
            grpManageItem.Name = "grpManageItem";
            grpManageItem.Size = new Size(790, 130);
            grpManageItem.TabIndex = 1;
            grpManageItem.TabStop = false;
            grpManageItem.Text = "Add / Edit / Delete Menu Item in SQLite Database";
            //
            // lblAdminName
            //
            lblAdminName.AutoSize = true;
            lblAdminName.Location = new Point(20, 35);
            lblAdminName.Name = "lblAdminName";
            lblAdminName.Size = new Size(42, 15);
            lblAdminName.TabIndex = 0;
            lblAdminName.Text = "Name:";
            //
            // txtAdminName
            //
            txtAdminName.Location = new Point(70, 31);
            txtAdminName.Name = "txtAdminName";
            txtAdminName.Size = new Size(210, 23);
            txtAdminName.TabIndex = 1;
            //
            // lblAdminCategory
            //
            lblAdminCategory.AutoSize = true;
            lblAdminCategory.Location = new Point(305, 35);
            lblAdminCategory.Name = "lblAdminCategory";
            lblAdminCategory.Size = new Size(58, 15);
            lblAdminCategory.TabIndex = 2;
            lblAdminCategory.Text = "Category:";
            //
            // cboAdminCategory
            //
            cboAdminCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAdminCategory.FormattingEnabled = true;
            cboAdminCategory.Location = new Point(370, 31);
            cboAdminCategory.Name = "cboAdminCategory";
            cboAdminCategory.Size = new Size(150, 23);
            cboAdminCategory.TabIndex = 3;
            //
            // lblAdminPrice
            //
            lblAdminPrice.AutoSize = true;
            lblAdminPrice.Location = new Point(545, 35);
            lblAdminPrice.Name = "lblAdminPrice";
            lblAdminPrice.Size = new Size(65, 15);
            lblAdminPrice.TabIndex = 4;
            lblAdminPrice.Text = "Base Price:";
            //
            // nudAdminPrice
            //
            nudAdminPrice.DecimalPlaces = 2;
            nudAdminPrice.Increment = new decimal(new int[] { 25, 0, 0, 131072 });
            nudAdminPrice.Location = new Point(620, 31);
            nudAdminPrice.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            nudAdminPrice.Name = "nudAdminPrice";
            nudAdminPrice.Size = new Size(110, 23);
            nudAdminPrice.TabIndex = 5;
            nudAdminPrice.Value = new decimal(new int[] { 350, 0, 0, 131072 });
            //
            // btnAdminAdd
            //
            btnAdminAdd.Location = new Point(20, 78);
            btnAdminAdd.Name = "btnAdminAdd";
            btnAdminAdd.Size = new Size(130, 32);
            btnAdminAdd.TabIndex = 6;
            btnAdminAdd.Text = "Add item";
            btnAdminAdd.UseVisualStyleBackColor = true;
            btnAdminAdd.Click += btnAdminAdd_Click;
            //
            // btnAdminUpdate
            //
            btnAdminUpdate.Location = new Point(165, 78);
            btnAdminUpdate.Name = "btnAdminUpdate";
            btnAdminUpdate.Size = new Size(130, 32);
            btnAdminUpdate.TabIndex = 7;
            btnAdminUpdate.Text = "Update selected";
            btnAdminUpdate.UseVisualStyleBackColor = true;
            btnAdminUpdate.Click += btnAdminUpdate_Click;
            //
            // btnAdminDelete
            //
            btnAdminDelete.Location = new Point(310, 78);
            btnAdminDelete.Name = "btnAdminDelete";
            btnAdminDelete.Size = new Size(130, 32);
            btnAdminDelete.TabIndex = 8;
            btnAdminDelete.Text = "Delete selected";
            btnAdminDelete.UseVisualStyleBackColor = true;
            btnAdminDelete.Click += btnAdminDelete_Click;
            //
            // btnAdminClear
            //
            btnAdminClear.Location = new Point(455, 78);
            btnAdminClear.Name = "btnAdminClear";
            btnAdminClear.Size = new Size(130, 32);
            btnAdminClear.TabIndex = 9;
            btnAdminClear.Text = "Clear fields";
            btnAdminClear.UseVisualStyleBackColor = true;
            btnAdminClear.Click += btnAdminClear_Click;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(830, 545);
            Controls.Add(tabMain);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UCO Caf\u00e9 POS (Modern .NET + SQLite)";
            Load += Form1_Load;
            tabMain.ResumeLayout(false);
            tabPos.ResumeLayout(false);
            tabPos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            grpSize.ResumeLayout(false);
            grpSize.PerformLayout();
            grpExtras.ResumeLayout(false);
            grpExtras.PerformLayout();
            grpService.ResumeLayout(false);
            grpService.PerformLayout();
            tabAdmin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMenu).EndInit();
            grpManageItem.ResumeLayout(false);
            grpManageItem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAdminPrice).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabPos;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblLastName;
        private TextBox txtLastName;
        private Button btnDisplayName;
        private Label lblCustomerName;
        private Label lblFilterCategory;
        private ComboBox cboFilterCategory;
        private Label lblSearch;
        private TextBox txtSearchMenu;
        private Label lblMenu;
        private ComboBox cboMenu;
        private Label lblQty;
        private NumericUpDown nudQuantity;
        private Button btnAddItem;
        private GroupBox grpSize;
        private RadioButton rdoSmall;
        private RadioButton rdoMedium;
        private RadioButton rdoLarge;
        private GroupBox grpExtras;
        private CheckBox chkExtraShot;
        private CheckBox chkWhippedCream;
        private CheckBox chkOatMilk;
        private GroupBox grpService;
        private RadioButton rdoDineIn;
        private RadioButton rdoDelivery;
        private RadioButton rdoFreeDelivery;
        private Label lblPromo;
        private TextBox txtPromo;
        private Label lblOrder;
        private ListBox lstOrder;
        private Button btnRemoveItem;
        private Button btnClearOrder;
        private Label lblRunningTotal;
        private Label lblHistory;
        private ListBox lstHistory;
        private Button btnSubmit;
        private Button btnShowSales;
        private Button btnAbout;
        private TabPage tabAdmin;
        private DataGridView dgvMenu;
        private GroupBox grpManageItem;
        private Label lblAdminName;
        private TextBox txtAdminName;
        private Label lblAdminCategory;
        private ComboBox cboAdminCategory;
        private Label lblAdminPrice;
        private NumericUpDown nudAdminPrice;
        private Button btnAdminAdd;
        private Button btnAdminUpdate;
        private Button btnAdminDelete;
        private Button btnAdminClear;
    }
}