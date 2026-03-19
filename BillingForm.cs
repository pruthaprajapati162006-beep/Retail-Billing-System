using System;
using System.Data;
using System.Windows.Forms;

namespace RetailBillingSystem
{
    public partial class BillingForm : Form
    {
        private DataTable _productsTable;
        private const decimal GstRate = 0.18m; // 18% GST

        public BillingForm()
        {
            InitializeComponent();
        }

        private void BillingForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
            InitializeBillGrid();
            lblDateTime.Text = DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss");
            timerDateTime.Start();
        }

        private void timerDateTime_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss");
        }

        private void LoadProducts()
        {
            try
            {
                using (var db = new Database())
                {
                    _productsTable = db.GetProducts();
                }

                cboProducts.DataSource = _productsTable;
                cboProducts.DisplayMember = "ProductName";
                cboProducts.ValueMember = "ProductID";
                cboProducts.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeBillGrid()
        {
            dgvBill.AutoGenerateColumns = false;
            dgvBill.Columns.Clear();

            var colProductId = new DataGridViewTextBoxColumn
            {
                HeaderText = "ProductID",
                Name = "ProductID",
                DataPropertyName = "ProductID",
                Visible = false
            };

            var colProductName = new DataGridViewTextBoxColumn
            {
                HeaderText = "Product",
                Name = "ProductName",
                DataPropertyName = "ProductName",
                Width = 150
            };

            var colPrice = new DataGridViewTextBoxColumn
            {
                HeaderText = "Price",
                Name = "Price",
                DataPropertyName = "Price",
                Width = 80
            };

            var colQuantity = new DataGridViewTextBoxColumn
            {
                HeaderText = "Quantity",
                Name = "Quantity",
                DataPropertyName = "Quantity",
                Width = 80
            };

            var colTotal = new DataGridViewTextBoxColumn
            {
                HeaderText = "Total",
                Name = "Total",
                DataPropertyName = "Total",
                Width = 100
            };

            dgvBill.Columns.Add(colProductId);
            dgvBill.Columns.Add(colProductName);
            dgvBill.Columns.Add(colPrice);
            dgvBill.Columns.Add(colQuantity);
            dgvBill.Columns.Add(colTotal);
        }

        private void cboProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboProducts.SelectedIndex < 0 || _productsTable == null)
            {
                txtPrice.Text = string.Empty;
                return;
            }

            DataRowView drv = cboProducts.SelectedItem as DataRowView;
            if (drv != null)
            {
                txtPrice.Text = drv["Price"].ToString();
                CalculateItemTotal();
            }
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            CalculateItemTotal();
        }

        private void CalculateItemTotal()
        {
            if (decimal.TryParse(txtPrice.Text, out decimal price) &&
                int.TryParse(txtQuantity.Text, out int qty))
            {
                decimal total = price * qty;
                lblItemTotal.Text = total.ToString("0.00");
            }
            else
            {
                lblItemTotal.Text = "0.00";
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboProducts.SelectedIndex < 0)
                {
                    MessageBox.Show("Please select a product.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out decimal price) ||
                    !int.TryParse(txtQuantity.Text, out int quantity) ||
                    quantity <= 0)
                {
                    MessageBox.Show("Please enter a valid quantity and price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataRowView drv = cboProducts.SelectedItem as DataRowView;
                if (drv == null)
                {
                    MessageBox.Show("Unable to read selected product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int productId = Convert.ToInt32(drv["ProductID"]);
                string productName = drv["ProductName"].ToString();

                int availableQuantity = 0;
                if (drv.Row.Table.Columns.Contains("Quantity") &&
                    !Convert.IsDBNull(drv["Quantity"]))
                {
                    availableQuantity = Convert.ToInt32(drv["Quantity"]);
                }

                if (availableQuantity <= 0)
                {
                    MessageBox.Show("Insufficient stock available.", "Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataGridViewRow existingRow = null;
                int existingQtyInGrid = 0;

                foreach (DataGridViewRow row in dgvBill.Rows)
                {
                    if (row.IsNewRow) continue;

                    if (row.Cells["ProductID"].Value != null &&
                        Convert.ToInt32(row.Cells["ProductID"].Value) == productId)
                    {
                        existingRow = row;
                        existingQtyInGrid = Convert.ToInt32(row.Cells["Quantity"].Value);
                        break;
                    }
                }

                int totalRequestedQty = existingQtyInGrid + quantity;

                if (totalRequestedQty > availableQuantity + existingQtyInGrid)
                {
                    MessageBox.Show("Insufficient stock available.", "Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (existingRow != null)
                {
                    existingRow.Cells["Quantity"].Value = totalRequestedQty;
                    existingRow.Cells["Total"].Value = price * totalRequestedQty;
                }
                else
                {
                    decimal total = price * quantity;
                    dgvBill.Rows.Add(productId, productName, price, quantity, total);
                }

                drv["Quantity"] = availableQuantity - quantity;

                UpdateTotals();
                ClearItemInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding item: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearItemInputs()
        {
            cboProducts.SelectedIndex = -1;
            txtPrice.Text = string.Empty;
            txtQuantity.Text = string.Empty;
            lblItemTotal.Text = "0.00";
        }

        private void chkGST_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            decimal subtotal = 0m;
            foreach (DataGridViewRow row in dgvBill.Rows)
            {
                if (row.Cells["Total"].Value != null &&
                    decimal.TryParse(row.Cells["Total"].Value.ToString(), out decimal lineTotal))
                {
                    subtotal += lineTotal;
                }
            }

            decimal gstAmount = chkGST.Checked ? subtotal * GstRate : 0m;
            decimal finalTotal = subtotal + gstAmount;

            lblSubtotal.Text = subtotal.ToString("0.00");
            lblGST.Text = gstAmount.ToString("0.00");
            lblFinalTotal.Text = finalTotal.ToString("0.00");
        }

        private void btnGenerateBill_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBill.Rows.Count == 0)
                {
                    MessageBox.Show("Please add at least one item to the bill.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal finalTotal = decimal.Parse(lblFinalTotal.Text);

                DataTable items = new DataTable();
                items.Columns.Add("ProductID", typeof(int));
                items.Columns.Add("Quantity", typeof(int));
                items.Columns.Add("Price", typeof(decimal));

                foreach (DataGridViewRow row in dgvBill.Rows)
                {
                    if (row.IsNewRow) continue;

                    int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
                    int qty = Convert.ToInt32(row.Cells["Quantity"].Value);
                    decimal price = Convert.ToDecimal(row.Cells["Price"].Value);

                    items.Rows.Add(productId, qty, price);
                }

                using (var db = new Database())
                {
                    int billId = db.SaveBill(DateTime.Now, finalTotal, items);
                    MessageBox.Show("Bill generated successfully. Bill ID: " + billId, "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                ClearBill();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating bill: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearBill_Click(object sender, EventArgs e)
        {
            ClearBill();
        }

        private void ClearBill()
        {
            dgvBill.Rows.Clear();
            lblSubtotal.Text = "0.00";
            lblGST.Text = "0.00";
            lblFinalTotal.Text = "0.00";
            ClearItemInputs();
        }
    }
}

