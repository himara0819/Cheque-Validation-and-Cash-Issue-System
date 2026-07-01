using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ChequeValidationSystem
{
    public partial class CustomerForm : Form
    {
        private void pnlCustomerDetails_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnSaveCustomer_Click_1(object sender, EventArgs e)
        {
            btnSaveCustomer_Click(sender, e);
        }
        public CustomerForm()
        {
            InitializeComponent();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = "SELECT * FROM Customers";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvCustomers.DataSource = dt;
            }
        }

        private void btnSaveCustomer_Click(object sender, EventArgs e)
        {
            if (txtCustomerName.Text.Trim() == "" ||
                txtNIC.Text.Trim() == "" ||
                txtPhone.Text.Trim() == "" ||
                txtAddress.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all customer details.");
                return;
            }

            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = @"
                    INSERT INTO Customers
                    (CustomerName, NIC, Phone, Address)
                    VALUES
                    (@name, @nic, @phone, @address)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", txtCustomerName.Text.Trim());
                cmd.Parameters.AddWithValue("@nic", txtNIC.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Customer Saved Successfully!");

            ClearFields();
            LoadCustomers();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtCustomerName.Clear();
            txtNIC.Clear();
            txtPhone.Clear();
            txtAddress.Clear();

            txtCustomerName.Focus();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query;

                    if (string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        query = "SELECT * FROM Customers";
                    }
                    else
                    {
                        query = @"SELECT *
                          FROM Customers
                          WHERE CustomerName LIKE @search
                          OR NIC LIKE @search";
                    }

                    SqlDataAdapter da = new SqlDataAdapter(query, con);

                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        da.SelectCommand.Parameters.AddWithValue(
                            "@search",
                            "%" + txtSearch.Text.Trim() + "%");
                    }

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvCustomers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Error: " + ex.Message);
            }
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];

                    txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString() ?? "";
                    txtNIC.Text = row.Cells["NIC"].Value?.ToString() ?? "";
                    txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                    txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customer details: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtNIC.Text.Trim() == "")
            {
                MessageBox.Show("Please select a customer first.");
                return;
            }

            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = @"UPDATE Customers
                         SET CustomerName=@name,
                             Phone=@phone,
                             Address=@address
                         WHERE NIC=@nic";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", txtCustomerName.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                cmd.Parameters.AddWithValue("@nic", txtNIC.Text.Trim());

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Customer updated successfully.");

            LoadCustomers();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtNIC.Text.Trim() == "")
            {
                MessageBox.Show("Please select a customer first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this customer?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = "DELETE FROM Customers WHERE NIC=@nic";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@nic", txtNIC.Text.Trim());

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Customer deleted successfully.");

                LoadCustomers();
                ClearFields();
            }
        }
    }
}