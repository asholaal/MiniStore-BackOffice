namespace App.WindowsApp.Forms
{
    partial class ProductForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            pnlMain = new Panel();
            flpbtn = new FlowLayoutPanel();
            btnSave = new Button();
            btnCancel = new Button();
            tblProducts = new TableLayoutPanel();
            lblId = new Label();
            lblStatus = new Label();
            lblStock = new Label();
            lblPrice = new Label();
            lblCategory = new Label();
            lblName = new Label();
            nudPrice = new NumericUpDown();
            nudStock = new NumericUpDown();
            cmbCategory = new ComboBox();
            tbId = new TextBox();
            tbName = new TextBox();
            cmbStatus = new ComboBox();
            panel1.SuspendLayout();
            pnlMain.SuspendLayout();
            flpbtn.SuspendLayout();
            tblProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(pnlMain);
            panel1.Controls.Add(tblProducts);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(16, 16);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(18);
            panel1.Size = new Size(835, 518);
            panel1.TabIndex = 0;
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(flpbtn);
            pnlMain.Dock = DockStyle.Bottom;
            pnlMain.Location = new Point(18, 394);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(16);
            pnlMain.Size = new Size(799, 106);
            pnlMain.TabIndex = 1;
            // 
            // flpbtn
            // 
            flpbtn.Controls.Add(btnSave);
            flpbtn.Controls.Add(btnCancel);
            flpbtn.Dock = DockStyle.Fill;
            flpbtn.FlowDirection = FlowDirection.RightToLeft;
            flpbtn.Location = new Point(16, 16);
            flpbtn.Name = "flpbtn";
            flpbtn.Padding = new Padding(10);
            flpbtn.Size = new Size(767, 74);
            flpbtn.TabIndex = 0;
            // 
            // btnSave
            // 
            btnSave.Image = Properties.Resources.downal;
            btnSave.Location = new Point(632, 13);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 50);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Image = Properties.Resources.cncle;
            btnCancel.Location = new Point(514, 13);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 50);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // tblProducts
            // 
            tblProducts.BackColor = Color.White;
            tblProducts.ColumnCount = 2;
            tblProducts.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tblProducts.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tblProducts.Controls.Add(lblId, 0, 5);
            tblProducts.Controls.Add(lblStatus, 0, 4);
            tblProducts.Controls.Add(lblStock, 0, 3);
            tblProducts.Controls.Add(lblPrice, 0, 2);
            tblProducts.Controls.Add(lblCategory, 0, 1);
            tblProducts.Controls.Add(lblName, 0, 0);
            tblProducts.Controls.Add(nudPrice, 1, 2);
            tblProducts.Controls.Add(nudStock, 1, 3);
            tblProducts.Controls.Add(cmbCategory, 1, 1);
            tblProducts.Controls.Add(tbId, 1, 5);
            tblProducts.Controls.Add(tbName, 1, 0);
            tblProducts.Controls.Add(cmbStatus, 1, 4);
            tblProducts.Dock = DockStyle.Top;
            tblProducts.Location = new Point(18, 18);
            tblProducts.Name = "tblProducts";
            tblProducts.Padding = new Padding(11, 0, 0, 0);
            tblProducts.RowCount = 6;
            tblProducts.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66824F));
            tblProducts.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6682415F));
            tblProducts.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6640759F));
            tblProducts.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6682415F));
            tblProducts.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66824F));
            tblProducts.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6629639F));
            tblProducts.Size = new Size(799, 314);
            tblProducts.TabIndex = 0;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Dock = DockStyle.Fill;
            lblId.Location = new Point(14, 260);
            lblId.Name = "lblId";
            lblId.Size = new Size(114, 54);
            lblId.TabIndex = 5;
            lblId.Text = "ID";
            lblId.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Location = new Point(14, 208);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(114, 52);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Dock = DockStyle.Fill;
            lblStock.Location = new Point(14, 156);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(114, 52);
            lblStock.TabIndex = 3;
            lblStock.Text = "Stock";
            lblStock.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Dock = DockStyle.Fill;
            lblPrice.Location = new Point(14, 104);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(114, 52);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "Price";
            lblPrice.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Dock = DockStyle.Fill;
            lblCategory.Location = new Point(14, 52);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(114, 52);
            lblCategory.TabIndex = 1;
            lblCategory.Text = "Category";
            lblCategory.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Dock = DockStyle.Fill;
            lblName.Location = new Point(14, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(114, 52);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // nudPrice
            // 
            nudPrice.Dock = DockStyle.Fill;
            nudPrice.Location = new Point(134, 107);
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(662, 31);
            nudPrice.TabIndex = 7;
            nudPrice.ValueChanged += nudPrice_ValueChanged;
            // 
            // nudStock
            // 
            nudStock.Dock = DockStyle.Fill;
            nudStock.Location = new Point(134, 159);
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(662, 31);
            nudStock.TabIndex = 8;
            // 
            // cmbCategory
            // 
            cmbCategory.Dock = DockStyle.Fill;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(134, 55);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(662, 33);
            cmbCategory.TabIndex = 9;
            // 
            // tbId
            // 
            tbId.Dock = DockStyle.Fill;
            tbId.Location = new Point(134, 263);
            tbId.Name = "tbId";
            tbId.ReadOnly = true;
            tbId.Size = new Size(662, 31);
            tbId.TabIndex = 11;
            // 
            // tbName
            // 
            tbName.Dock = DockStyle.Fill;
            tbName.Location = new Point(134, 3);
            tbName.Name = "tbName";
            tbName.Size = new Size(662, 31);
            tbName.TabIndex = 12;
            // 
            // cmbStatus
            // 
            cmbStatus.Dock = DockStyle.Fill;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(134, 211);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(662, 33);
            cmbStatus.TabIndex = 13;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(867, 550);
            Controls.Add(panel1);
            Name = "ProductForm";
            Padding = new Padding(16);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ProductForm";
            panel1.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            flpbtn.ResumeLayout(false);
            tblProducts.ResumeLayout(false);
            tblProducts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TableLayoutPanel tblProducts;
        private Label lblId;
        private Label lblStatus;
        private Label lblStock;
        private Label lblPrice;
        private Label lblCategory;
        private Label lblName;
        private NumericUpDown nudPrice;
        private NumericUpDown nudStock;
        private ComboBox cmbCategory;
        private TextBox tbId;
        private Panel pnlMain;
        private FlowLayoutPanel flpbtn;
        private Button btnSave;
        private Button btnCancel;
        private TextBox tbName;
        private ComboBox cmbStatus;
    }
}