using System;
using System.Windows.Forms;

namespace RetailBillingSystem
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            using (var productForm = new ProductForm())
            {
                productForm.ShowDialog();
            }
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            using (var billingForm = new BillingForm())
            {
                billingForm.ShowDialog();
            }
        }

        private void btnSalesHistory_Click(object sender, EventArgs e)
        {
            using (var historyForm = new SalesHistoryForm())
            {
                historyForm.ShowDialog();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

