using System;
using System.Data;
using System.Windows.Forms;

namespace RetailBillingSystem
{
    public partial class SalesHistoryForm : Form
    {
        public SalesHistoryForm()
        {
            InitializeComponent();
        }

        private void SalesHistoryForm_Load(object sender, EventArgs e)
        {
            LoadBills();
        }

        private void LoadBills()
        {
            try
            {
                using (var db = new Database())
                {
                    DataTable bills = db.GetBills();
                    dgvBills.DataSource = bills;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales history: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

