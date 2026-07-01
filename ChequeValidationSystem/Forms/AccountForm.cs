using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ChequeValidationSystem
{
    public partial class AccountForm : Form
    {
        string signaturePath = "";

        public AccountForm()
        {
            InitializeComponent();
        }

        private void AccountForm_Load(object sender, EventArgs e)
        {
            LoadAccounts();

            cmbAccountType.Items.Clear();
            cmbAccountType.Items.Add("Savings");
            cmbAccountType.Items.Add("Current");
            cmbAccountType.Items.Add("Fixed Deposit");
        }

        private void btnUploadSignature_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                signaturePath = ofd.FileName;
                picSignature.Image = Image.FromFile(signaturePath);
            }
        }

        private void btnSaveAccount_Click(object sender, EventArgs e)
        {
            if (txtAccountNo.Text == "" ||
                txtCustomerID.Text == "" ||
                cmbAccountType.Text == "" ||
                txtBalance.Text == "")
            {
                MessageBox.Show("Please fill all account details.");
                return;
            }

            if (!decimal.TryParse(txtBalance.Text, out decimal balance))
            {
                MessageBox.Show("Invalid balance.");
                return;
            }

            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = @"INSERT INTO Accounts
                                (AccountNo, CustomerID, AccountType, Balance, SignaturePath)
                                VALUES
                                (@AccountNo,@CustomerID,@AccountType,@Balance,@SignaturePath)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@AccountNo", txtAccountNo.Text.Trim());
                cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text.Trim());
                cmd.Parameters.AddWithValue("@AccountType", cmbAccountType.Text);
                cmd.Parameters.AddWithValue("@Balance", balance);
                cmd.Parameters.AddWithValue("@SignaturePath", signaturePath);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Account Saved Successfully!");

            ClearFields();
            LoadAccounts();
        }

        private void LoadAccounts()
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = @"SELECT
                                AccountNo,
                                CustomerID,
                                AccountType,
                                Balance,
                                SignaturePath
                                FROM Accounts";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvAccounts.DataSource = dt;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtAccountNo.Text == "")
            {
                MessageBox.Show("Select an account first.");
                return;
            }

            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = @"UPDATE Accounts
                                SET CustomerID=@CustomerID,
                                    AccountType=@AccountType,
                                    Balance=@Balance,
                                    SignaturePath=@SignaturePath
                                WHERE AccountNo=@AccountNo";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@AccountNo", txtAccountNo.Text.Trim());
                cmd.Parameters.AddWithValue("@CustomerID", txtCustomerID.Text.Trim());
                cmd.Parameters.AddWithValue("@AccountType", cmbAccountType.Text);
                cmd.Parameters.AddWithValue("@Balance", txtBalance.Text.Trim());
                cmd.Parameters.AddWithValue("@SignaturePath", signaturePath);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Account Updated Successfully!");

            LoadAccounts();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtAccountNo.Text == "")
            {
                MessageBox.Show("Select an account first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete this account?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = "DELETE FROM Accounts WHERE AccountNo=@AccountNo";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@AccountNo", txtAccountNo.Text.Trim());

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Account Deleted Successfully!");

            ClearFields();
            LoadAccounts();
        }

        private void dgvAccounts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvAccounts.Rows[e.RowIndex];

            txtAccountNo.Text = row.Cells["AccountNo"].Value?.ToString();
            txtCustomerID.Text = row.Cells["CustomerID"].Value?.ToString();
            cmbAccountType.Text = row.Cells["AccountType"].Value?.ToString();
            txtBalance.Text = row.Cells["Balance"].Value?.ToString();

            signaturePath = row.Cells["SignaturePath"].Value?.ToString();

            if (!string.IsNullOrEmpty(signaturePath) &&
                File.Exists(signaturePath))
            {
                picSignature.Image = Image.FromFile(signaturePath);
            }
            else
            {
                picSignature.Image = null;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = @"SELECT *
                                 FROM Accounts
                                 WHERE AccountNo LIKE @Search
                                 OR CustomerID LIKE @Search";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                da.SelectCommand.Parameters.AddWithValue(
                    "@Search",
                    "%" + txtSearch.Text.Trim() + "%");

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvAccounts.DataSource = dt;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtAccountNo.Clear();
            txtCustomerID.Clear();
            txtBalance.Clear();

            cmbAccountType.SelectedIndex = -1;

            picSignature.Image = null;

            signaturePath = "";
        }

        private void lblSubTitle_Click(object sender, EventArgs e)
        {
        }

        private void pnlAccountList_Paint(object sender, PaintEventArgs e)
        {
        }

        private void pnlAccountDetails_Paint(object sender, PaintEventArgs e)
        {
        }

        private void dgvAccounts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}