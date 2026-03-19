namespace RetailBillingSystem
{
    partial class BillingForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.Label lblPriceLabel;
        private System.Windows.Forms.Label lblQuantityLabel;
        private System.Windows.Forms.Label lblItemTotalLabel;
        private System.Windows.Forms.ComboBox cboProducts;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblItemTotal;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.DataGridView dgvBill;
        private System.Windows.Forms.Label lblSubtotalLabel;
        private System.Windows.Forms.Label lblGSTLabel;
        private System.Windows.Forms.Label lblFinalTotalLabel;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblGST;
        private System.Windows.Forms.Label lblFinalTotal;
        private System.Windows.Forms.CheckBox chkGST;
        private System.Windows.Forms.Button btnGenerateBill;
        private System.Windows.Forms.Button btnClearBill;
        private System.Windows.Forms.Timer timerDateTime;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.lblProduct = new System.Windows.Forms.Label();
            this.lblPriceLabel = new System.Windows.Forms.Label();
            this.lblQuantityLabel = new System.Windows.Forms.Label();
            this.lblItemTotalLabel = new System.Windows.Forms.Label();
            this.cboProducts = new System.Windows.Forms.ComboBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblItemTotal = new System.Windows.Forms.Label();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.dgvBill = new System.Windows.Forms.DataGridView();
            this.lblSubtotalLabel = new System.Windows.Forms.Label();
            this.lblGSTLabel = new System.Windows.Forms.Label();
            this.lblFinalTotalLabel = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblGST = new System.Windows.Forms.Label();
            this.lblFinalTotal = new System.Windows.Forms.Label();
            this.chkGST = new System.Windows.Forms.CheckBox();
            this.btnGenerateBill = new System.Windows.Forms.Button();
            this.btnClearBill = new System.Windows.Forms.Button();
            this.timerDateTime = new System.Windows.Forms.Timer(this.components);
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBill)).BeginInit();
            this.panelContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.panelHeader.Controls.Add(this.lblDateTime);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(584, 70);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(138, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Billing Form";
            // 
            // lblDateTime
            // 
            this.lblDateTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDateTime.AutoSize = true;
            this.lblDateTime.ForeColor = System.Drawing.Color.White;
            this.lblDateTime.Location = new System.Drawing.Point(420, 26);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(63, 15);
            this.lblDateTime.TabIndex = 1;
            this.lblDateTime.Text = "Date/Time";
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.panelContent.Controls.Add(this.lblProduct);
            this.panelContent.Controls.Add(this.lblPriceLabel);
            this.panelContent.Controls.Add(this.lblQuantityLabel);
            this.panelContent.Controls.Add(this.lblItemTotalLabel);
            this.panelContent.Controls.Add(this.cboProducts);
            this.panelContent.Controls.Add(this.txtPrice);
            this.panelContent.Controls.Add(this.txtQuantity);
            this.panelContent.Controls.Add(this.lblItemTotal);
            this.panelContent.Controls.Add(this.btnAddItem);
            this.panelContent.Controls.Add(this.dgvBill);
            this.panelContent.Controls.Add(this.lblSubtotalLabel);
            this.panelContent.Controls.Add(this.lblGSTLabel);
            this.panelContent.Controls.Add(this.lblFinalTotalLabel);
            this.panelContent.Controls.Add(this.lblSubtotal);
            this.panelContent.Controls.Add(this.lblGST);
            this.panelContent.Controls.Add(this.lblFinalTotal);
            this.panelContent.Controls.Add(this.chkGST);
            this.panelContent.Controls.Add(this.btnGenerateBill);
            this.panelContent.Controls.Add(this.btnClearBill);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 70);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(20);
            this.panelContent.Size = new System.Drawing.Size(584, 501);
            this.panelContent.TabIndex = 1;
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.Location = new System.Drawing.Point(20, 20);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(53, 15);
            this.lblProduct.TabIndex = 1;
            this.lblProduct.Text = "Product:";
            // 
            // lblPriceLabel
            // 
            this.lblPriceLabel.AutoSize = true;
            this.lblPriceLabel.Location = new System.Drawing.Point(20, 50);
            this.lblPriceLabel.Name = "lblPriceLabel";
            this.lblPriceLabel.Size = new System.Drawing.Size(36, 15);
            this.lblPriceLabel.TabIndex = 2;
            this.lblPriceLabel.Text = "Price:";
            // 
            // lblQuantityLabel
            // 
            this.lblQuantityLabel.AutoSize = true;
            this.lblQuantityLabel.Location = new System.Drawing.Point(20, 80);
            this.lblQuantityLabel.Name = "lblQuantityLabel";
            this.lblQuantityLabel.Size = new System.Drawing.Size(56, 15);
            this.lblQuantityLabel.TabIndex = 3;
            this.lblQuantityLabel.Text = "Quantity:";
            // 
            // lblItemTotalLabel
            // 
            this.lblItemTotalLabel.AutoSize = true;
            this.lblItemTotalLabel.Location = new System.Drawing.Point(20, 110);
            this.lblItemTotalLabel.Name = "lblItemTotalLabel";
            this.lblItemTotalLabel.Size = new System.Drawing.Size(63, 15);
            this.lblItemTotalLabel.TabIndex = 4;
            this.lblItemTotalLabel.Text = "Item Total:";
            // 
            // cboProducts
            // 
            this.cboProducts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProducts.FormattingEnabled = true;
            this.cboProducts.Location = new System.Drawing.Point(110, 17);
            this.cboProducts.Name = "cboProducts";
            this.cboProducts.Size = new System.Drawing.Size(220, 23);
            this.cboProducts.TabIndex = 5;
            this.cboProducts.SelectedIndexChanged += new System.EventHandler(this.cboProducts_SelectedIndexChanged);
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(110, 47);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.ReadOnly = true;
            this.txtPrice.Size = new System.Drawing.Size(100, 23);
            this.txtPrice.TabIndex = 6;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(110, 77);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(100, 23);
            this.txtQuantity.TabIndex = 7;
            this.txtQuantity.TextChanged += new System.EventHandler(this.txtQuantity_TextChanged);
            // 
            // lblItemTotal
            // 
            this.lblItemTotal.AutoSize = true;
            this.lblItemTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblItemTotal.Location = new System.Drawing.Point(110, 110);
            this.lblItemTotal.Name = "lblItemTotal";
            this.lblItemTotal.Size = new System.Drawing.Size(32, 15);
            this.lblItemTotal.TabIndex = 8;
            this.lblItemTotal.Text = "0.00";
            // 
            // btnAddItem
            // 
            this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnAddItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddItem.FlatAppearance.BorderSize = 0;
            this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddItem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnAddItem.ForeColor = System.Drawing.Color.White;
            this.btnAddItem.Location = new System.Drawing.Point(250, 75);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(90, 28);
            this.btnAddItem.TabIndex = 9;
            this.btnAddItem.Text = "Add Item";
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // dgvBill
            // 
            this.dgvBill.AllowUserToAddRows = false;
            this.dgvBill.AllowUserToDeleteRows = true;
            this.dgvBill.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBill.BackgroundColor = System.Drawing.Color.White;
            this.dgvBill.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBill.Location = new System.Drawing.Point(20, 150);
            this.dgvBill.Name = "dgvBill";
            this.dgvBill.Size = new System.Drawing.Size(540, 200);
            this.dgvBill.TabIndex = 10;
            // 
            // lblSubtotalLabel
            // 
            this.lblSubtotalLabel.AutoSize = true;
            this.lblSubtotalLabel.Location = new System.Drawing.Point(20, 360);
            this.lblSubtotalLabel.Name = "lblSubtotalLabel";
            this.lblSubtotalLabel.Size = new System.Drawing.Size(56, 15);
            this.lblSubtotalLabel.TabIndex = 11;
            this.lblSubtotalLabel.Text = "Subtotal:";
            // 
            // lblGSTLabel
            // 
            this.lblGSTLabel.AutoSize = true;
            this.lblGSTLabel.Location = new System.Drawing.Point(20, 385);
            this.lblGSTLabel.Name = "lblGSTLabel";
            this.lblGSTLabel.Size = new System.Drawing.Size(30, 15);
            this.lblGSTLabel.TabIndex = 12;
            this.lblGSTLabel.Text = "GST:";
            // 
            // lblFinalTotalLabel
            // 
            this.lblFinalTotalLabel.AutoSize = true;
            this.lblFinalTotalLabel.Location = new System.Drawing.Point(20, 410);
            this.lblFinalTotalLabel.Name = "lblFinalTotalLabel";
            this.lblFinalTotalLabel.Size = new System.Drawing.Size(64, 15);
            this.lblFinalTotalLabel.TabIndex = 13;
            this.lblFinalTotalLabel.Text = "Final Total:";
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSubtotal.Location = new System.Drawing.Point(90, 360);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(32, 15);
            this.lblSubtotal.TabIndex = 14;
            this.lblSubtotal.Text = "0.00";
            // 
            // lblGST
            // 
            this.lblGST.AutoSize = true;
            this.lblGST.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGST.Location = new System.Drawing.Point(90, 385);
            this.lblGST.Name = "lblGST";
            this.lblGST.Size = new System.Drawing.Size(32, 15);
            this.lblGST.TabIndex = 15;
            this.lblGST.Text = "0.00";
            // 
            // lblFinalTotal
            // 
            this.lblFinalTotal.AutoSize = true;
            this.lblFinalTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFinalTotal.Location = new System.Drawing.Point(90, 410);
            this.lblFinalTotal.Name = "lblFinalTotal";
            this.lblFinalTotal.Size = new System.Drawing.Size(32, 15);
            this.lblFinalTotal.TabIndex = 16;
            this.lblFinalTotal.Text = "0.00";
            // 
            // chkGST
            // 
            this.chkGST.AutoSize = true;
            this.chkGST.Location = new System.Drawing.Point(180, 359);
            this.chkGST.Name = "chkGST";
            this.chkGST.Size = new System.Drawing.Size(100, 19);
            this.chkGST.TabIndex = 17;
            this.chkGST.Text = "Apply 18% GST";
            this.chkGST.UseVisualStyleBackColor = true;
            this.chkGST.CheckedChanged += new System.EventHandler(this.chkGST_CheckedChanged);
            // 
            // btnGenerateBill
            // 
            this.btnGenerateBill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnGenerateBill.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerateBill.FlatAppearance.BorderSize = 0;
            this.btnGenerateBill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateBill.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnGenerateBill.ForeColor = System.Drawing.Color.White;
            this.btnGenerateBill.Location = new System.Drawing.Point(360, 358);
            this.btnGenerateBill.Name = "btnGenerateBill";
            this.btnGenerateBill.Size = new System.Drawing.Size(110, 32);
            this.btnGenerateBill.TabIndex = 18;
            this.btnGenerateBill.Text = "Generate Bill";
            this.btnGenerateBill.UseVisualStyleBackColor = false;
            this.btnGenerateBill.Click += new System.EventHandler(this.btnGenerateBill_Click);
            // 
            // btnClearBill
            // 
            this.btnClearBill.BackColor = System.Drawing.Color.White;
            this.btnClearBill.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearBill.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.btnClearBill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearBill.Location = new System.Drawing.Point(485, 358);
            this.btnClearBill.Name = "btnClearBill";
            this.btnClearBill.Size = new System.Drawing.Size(75, 32);
            this.btnClearBill.TabIndex = 19;
            this.btnClearBill.Text = "Clear";
            this.btnClearBill.UseVisualStyleBackColor = false;
            this.btnClearBill.Click += new System.EventHandler(this.btnClearBill_Click);
            // 
            // timerDateTime
            // 
            this.timerDateTime.Interval = 1000;
            this.timerDateTime.Tick += new System.EventHandler(this.timerDateTime_Tick);
            // 
            // BillingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(584, 571);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "BillingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Billing - Retail Billing System";
            this.Load += new System.EventHandler(this.BillingForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBill)).EndInit();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}

