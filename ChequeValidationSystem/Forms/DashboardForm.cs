using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ChequeValidationSystem
{
    public partial class DashboardForm : Form
    {
        private string connectionString =
            @"Data Source=.\SQLEXPRESS;
              Initial Catalog=ChequeValidationDB;
              Integrated Security=True;
              Trust Server Certificate=True";

        public DashboardForm()
        {
            InitializeComponent();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            StyleGrid();
            LoadDashboardStats();
            LoadRecentActivity();
        }

        private int GetCount(string query)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);

                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    return 0;

                return Convert.ToInt32(result);
            }
        }

        private decimal GetDecimalValue(string query)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);

                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    return 0;

                return Convert.ToDecimal(result);
            }
        }

        private void LoadDashboardStats()
        {
            try
            {
                lblTotalCustomers.Text =
                    GetCount("SELECT COUNT(*) FROM Customers").ToString();

                lblTotalAccounts.Text =
                    GetCount("SELECT COUNT(*) FROM Accounts").ToString();

                lblCashIssued.Text =
                    GetDecimalValue(
                        "SELECT ISNULL(SUM(Amount),0) FROM CashTransactions")
                    .ToString("N2");

                lblReturned.Text =
                    GetCount(
                        "SELECT COUNT(*) FROM ReturnedCheques")
                    .ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Dashboard Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void StyleGrid()
        {
            dgvRecentActivity.EnableHeadersVisualStyles = false;

            dgvRecentActivity.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(37, 99, 235);

            dgvRecentActivity.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvRecentActivity.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvRecentActivity.RowTemplate.Height = 35;

            dgvRecentActivity.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvRecentActivity.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);

            dgvRecentActivity.BackgroundColor = Color.White;

            dgvRecentActivity.BorderStyle = BorderStyle.None;

            dgvRecentActivity.RowHeadersVisible = false;

            dgvRecentActivity.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvRecentActivity.AllowUserToAddRows = false;

            dgvRecentActivity.AllowUserToResizeRows = false;

            dgvRecentActivity.ReadOnly = true;
        }

        private void LoadRecentActivity()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
            SELECT TOP 10
                ChequeDate,
                ChequeNo,
                AccountNo,
                Amount,
                Status
            FROM Cheques
            ORDER BY ChequeDate DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvRecentActivity.AutoGenerateColumns = false;

                    dgvRecentActivity.Rows.Clear();

                    foreach (DataRow row in dt.Rows)
                    {
                        dgvRecentActivity.Rows.Add(
                            row["ChequeDate"],
                            row["ChequeNo"],
                            row["AccountNo"],
                            row["Amount"],
                            row["Status"]
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Dashboard Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void label1_Click_1(object sender, EventArgs e)
        {
        }

        private void lblSubTitle_Click(object sender, EventArgs e)
        {
        }
    }
}