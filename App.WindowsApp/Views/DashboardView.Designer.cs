namespace App.WindowsApp.Views
{
    partial class DashboardView
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tblDashboard = new TableLayoutPanel();
            pnlRecentOrders = new Panel();
            lvRecentOrders = new ListView();
            colOrderId = new ColumnHeader();
            colCustomers = new ColumnHeader();
            colTotal = new ColumnHeader();
            colStatus = new ColumnHeader();
            lblRecentOrders = new Label();
            tblKpi = new TableLayoutPanel();
            pnlSales = new Panel();
            lblSalesV = new Label();
            lblSalesT = new Label();
            pnlOrders = new Panel();
            lblOrderV = new Label();
            lblOrderT = new Label();
            pnlRevenue = new Panel();
            lblRevenueV = new Label();
            lblRevenueT = new Label();
            pnlLowStock = new Panel();
            lvLowStock = new ListView();
            colProduct = new ColumnHeader();
            colStock = new ColumnHeader();
            lblLowStock = new Label();
            tblDashboard.SuspendLayout();
            pnlRecentOrders.SuspendLayout();
            tblKpi.SuspendLayout();
            pnlSales.SuspendLayout();
            pnlOrders.SuspendLayout();
            pnlRevenue.SuspendLayout();
            pnlLowStock.SuspendLayout();
            SuspendLayout();
            // 
            // tblDashboard
            // 
            tblDashboard.ColumnCount = 1;
            tblDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDashboard.Controls.Add(pnlRecentOrders, 0, 2);
            tblDashboard.Controls.Add(tblKpi, 0, 0);
            tblDashboard.Controls.Add(pnlLowStock, 0, 1);
            tblDashboard.Dock = DockStyle.Fill;
            tblDashboard.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tblDashboard.Location = new Point(0, 0);
            tblDashboard.Margin = new Padding(3, 4, 3, 4);
            tblDashboard.Name = "tblDashboard";
            tblDashboard.Padding = new Padding(18, 20, 18, 20);
            tblDashboard.RowCount = 3;
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblDashboard.Size = new Size(1293, 879);
            tblDashboard.TabIndex = 0;
            // 
            // pnlRecentOrders
            // 
            pnlRecentOrders.Controls.Add(lvRecentOrders);
            pnlRecentOrders.Controls.Add(lblRecentOrders);
            pnlRecentOrders.Dock = DockStyle.Fill;
            pnlRecentOrders.Location = new Point(21, 518);
            pnlRecentOrders.Margin = new Padding(3, 4, 3, 4);
            pnlRecentOrders.Name = "pnlRecentOrders";
            pnlRecentOrders.Padding = new Padding(18, 20, 18, 20);
            pnlRecentOrders.Size = new Size(1251, 337);
            pnlRecentOrders.TabIndex = 2;
            // 
            // lvRecentOrders
            // 
            lvRecentOrders.Columns.AddRange(new ColumnHeader[] { colOrderId, colCustomers, colTotal, colStatus });
            lvRecentOrders.Dock = DockStyle.Fill;
            lvRecentOrders.FullRowSelect = true;
            lvRecentOrders.GridLines = true;
            lvRecentOrders.Location = new Point(18, 41);
            lvRecentOrders.Margin = new Padding(3, 4, 3, 4);
            lvRecentOrders.Name = "lvRecentOrders";
            lvRecentOrders.Size = new Size(1215, 276);
            lvRecentOrders.TabIndex = 1;
            lvRecentOrders.UseCompatibleStateImageBehavior = false;
            lvRecentOrders.View = View.Details;
            // 
            // colOrderId
            // 
            colOrderId.Text = "Order ID";
            colOrderId.Width = 100;
            // 
            // colCustomers
            // 
            colCustomers.Text = "Customers Name";
            colCustomers.Width = 150;
            // 
            // colTotal
            // 
            colTotal.Text = "Total";
            colTotal.Width = 80;
            // 
            // colStatus
            // 
            colStatus.Text = "Status";
            colStatus.Width = 100;
            // 
            // lblRecentOrders
            // 
            lblRecentOrders.AutoSize = true;
            lblRecentOrders.Dock = DockStyle.Top;
            lblRecentOrders.Location = new Point(18, 20);
            lblRecentOrders.Name = "lblRecentOrders";
            lblRecentOrders.Size = new Size(109, 21);
            lblRecentOrders.TabIndex = 0;
            lblRecentOrders.Text = "Recent Orders";
            // 
            // tblKpi
            // 
            tblKpi.ColumnCount = 3;
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tblKpi.Controls.Add(pnlSales, 0, 0);
            tblKpi.Controls.Add(pnlOrders, 1, 0);
            tblKpi.Controls.Add(pnlRevenue, 2, 0);
            tblKpi.Dock = DockStyle.Fill;
            tblKpi.Location = new Point(21, 24);
            tblKpi.Margin = new Padding(3, 4, 3, 4);
            tblKpi.Name = "tblKpi";
            tblKpi.RowCount = 1;
            tblKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblKpi.Size = new Size(1251, 142);
            tblKpi.TabIndex = 0;
            // 
            // pnlSales
            // 
            pnlSales.BackColor = Color.White;
            pnlSales.Controls.Add(lblSalesV);
            pnlSales.Controls.Add(lblSalesT);
            pnlSales.Dock = DockStyle.Fill;
            pnlSales.Location = new Point(3, 4);
            pnlSales.Margin = new Padding(3, 4, 3, 4);
            pnlSales.Name = "pnlSales";
            pnlSales.Size = new Size(406, 134);
            pnlSales.TabIndex = 0;
            // 
            // lblSalesV
            // 
            lblSalesV.AutoSize = true;
            lblSalesV.Location = new Point(202, 55);
            lblSalesV.Name = "lblSalesV";
            lblSalesV.Size = new Size(52, 21);
            lblSalesV.TabIndex = 1;
            lblSalesV.Text = "label2";
            // 
            // lblSalesT
            // 
            lblSalesT.AutoSize = true;
            lblSalesT.Location = new Point(50, 55);
            lblSalesT.Name = "lblSalesT";
            lblSalesT.Size = new Size(52, 21);
            lblSalesT.TabIndex = 0;
            lblSalesT.Text = "label1";
            // 
            // pnlOrders
            // 
            pnlOrders.BackColor = Color.White;
            pnlOrders.Controls.Add(lblOrderV);
            pnlOrders.Controls.Add(lblOrderT);
            pnlOrders.Dock = DockStyle.Fill;
            pnlOrders.Location = new Point(415, 4);
            pnlOrders.Margin = new Padding(3, 4, 3, 4);
            pnlOrders.Name = "pnlOrders";
            pnlOrders.Size = new Size(406, 134);
            pnlOrders.TabIndex = 1;
            // 
            // lblOrderV
            // 
            lblOrderV.AutoSize = true;
            lblOrderV.Location = new Point(262, 55);
            lblOrderV.Name = "lblOrderV";
            lblOrderV.Size = new Size(52, 21);
            lblOrderV.TabIndex = 3;
            lblOrderV.Text = "label4";
            // 
            // lblOrderT
            // 
            lblOrderT.AutoSize = true;
            lblOrderT.ImageAlign = ContentAlignment.MiddleRight;
            lblOrderT.Location = new Point(91, 55);
            lblOrderT.Name = "lblOrderT";
            lblOrderT.Size = new Size(52, 21);
            lblOrderT.TabIndex = 2;
            lblOrderT.Text = "label3";
            // 
            // pnlRevenue
            // 
            pnlRevenue.BackColor = Color.White;
            pnlRevenue.Controls.Add(lblRevenueV);
            pnlRevenue.Controls.Add(lblRevenueT);
            pnlRevenue.Dock = DockStyle.Fill;
            pnlRevenue.Location = new Point(827, 4);
            pnlRevenue.Margin = new Padding(3, 4, 3, 4);
            pnlRevenue.Name = "pnlRevenue";
            pnlRevenue.Size = new Size(421, 134);
            pnlRevenue.TabIndex = 2;
            // 
            // lblRevenueV
            // 
            lblRevenueV.AutoSize = true;
            lblRevenueV.Location = new Point(312, 55);
            lblRevenueV.Name = "lblRevenueV";
            lblRevenueV.Size = new Size(52, 21);
            lblRevenueV.TabIndex = 3;
            lblRevenueV.Text = "label6";
            // 
            // lblRevenueT
            // 
            lblRevenueT.AutoSize = true;
            lblRevenueT.Location = new Point(109, 55);
            lblRevenueT.Name = "lblRevenueT";
            lblRevenueT.Size = new Size(52, 21);
            lblRevenueT.TabIndex = 2;
            lblRevenueT.Text = "label5";
            // 
            // pnlLowStock
            // 
            pnlLowStock.Controls.Add(lvLowStock);
            pnlLowStock.Controls.Add(lblLowStock);
            pnlLowStock.Dock = DockStyle.Fill;
            pnlLowStock.Location = new Point(21, 174);
            pnlLowStock.Margin = new Padding(3, 4, 3, 4);
            pnlLowStock.Name = "pnlLowStock";
            pnlLowStock.Padding = new Padding(18, 20, 18, 20);
            pnlLowStock.Size = new Size(1251, 336);
            pnlLowStock.TabIndex = 1;
            // 
            // lvLowStock
            // 
            lvLowStock.Columns.AddRange(new ColumnHeader[] { colProduct, colStock });
            lvLowStock.Dock = DockStyle.Fill;
            lvLowStock.FullRowSelect = true;
            lvLowStock.GridLines = true;
            lvLowStock.Location = new Point(18, 41);
            lvLowStock.Margin = new Padding(3, 4, 3, 4);
            lvLowStock.Name = "lvLowStock";
            lvLowStock.Size = new Size(1215, 275);
            lvLowStock.TabIndex = 1;
            lvLowStock.UseCompatibleStateImageBehavior = false;
            lvLowStock.View = View.Details;
            lvLowStock.SelectedIndexChanged += lvLowStock_SelectedIndexChanged;
            // 
            // colProduct
            // 
            colProduct.Text = "Products Name";
            colProduct.Width = 142;
            // 
            // colStock
            // 
            colStock.Text = "Stock";
            colStock.Width = 80;
            // 
            // lblLowStock
            // 
            lblLowStock.AutoSize = true;
            lblLowStock.Dock = DockStyle.Top;
            lblLowStock.Location = new Point(18, 20);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Size = new Size(80, 21);
            lblLowStock.TabIndex = 0;
            lblLowStock.Text = "Low Stock";
            // 
            // DashboardView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tblDashboard);
            Margin = new Padding(3, 4, 3, 4);
            Name = "DashboardView";
            Size = new Size(1293, 879);
            tblDashboard.ResumeLayout(false);
            pnlRecentOrders.ResumeLayout(false);
            pnlRecentOrders.PerformLayout();
            tblKpi.ResumeLayout(false);
            pnlSales.ResumeLayout(false);
            pnlSales.PerformLayout();
            pnlOrders.ResumeLayout(false);
            pnlOrders.PerformLayout();
            pnlRevenue.ResumeLayout(false);
            pnlRevenue.PerformLayout();
            pnlLowStock.ResumeLayout(false);
            pnlLowStock.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblDashboard;
        private System.Windows.Forms.TableLayoutPanel tblKpi;
        private System.Windows.Forms.Panel pnlSales;
        private System.Windows.Forms.Panel pnlOrders;
        private System.Windows.Forms.Panel pnlRevenue;
        private System.Windows.Forms.Label lblSalesV;
        private System.Windows.Forms.Label lblSalesT;
        private System.Windows.Forms.Label lblOrderV;
        private System.Windows.Forms.Label lblOrderT;
        private System.Windows.Forms.Label lblRevenueV;
        private System.Windows.Forms.Label lblRevenueT;
        private System.Windows.Forms.Panel pnlLowStock;
        private System.Windows.Forms.ListView lvLowStock;
        private System.Windows.Forms.ColumnHeader colProduct;
        private System.Windows.Forms.Label lblLowStock;
        private System.Windows.Forms.Panel pnlRecentOrders;
        private System.Windows.Forms.ListView lvRecentOrders;
        private System.Windows.Forms.ColumnHeader colOrderId;
        private System.Windows.Forms.ColumnHeader colCustomers;
        private System.Windows.Forms.Label lblRecentOrders;
        private System.Windows.Forms.ColumnHeader colStock;
        private System.Windows.Forms.ColumnHeader colTotal;
        private System.Windows.Forms.ColumnHeader colStatus;
    }
}
