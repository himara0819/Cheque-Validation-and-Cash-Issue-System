using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ChequeValidationSystem
{
    public partial class ChequeBookForm : Form
    {
        private int selectedBookID = 0;

        public ChequeBookForm()
        {
            InitializeComponent();
        }

        private void ChequeBookForm_Load(object sender, EventArgs e)
        {
            LoadChequeBooks();
        }

        private void btnIssueChequeBook_Click(object sender, EventArgs e)
        {
            if (txtAccountNo.Text == "" ||
                txtStartCheque.Text == "" ||
                txtChequeCount.Text == "")
            {
                MessageBox.Show("Please fill all details.");
                return;
            }

            if (!int.TryParse(txtChequeCount.Text, out int count))
            {
                MessageBox.Show("Invalid cheque count.");
                return;
            }

            string accountNo = txtAccountNo.Text.Trim();
            string startCheque = txtStartCheque.Text.Trim().ToUpper();

            int startNo = int.Parse(startCheque.Replace("CHQ", ""));

            string endCheque =
                "CHQ" + (startNo + count - 1).ToString("D3");

            txtEndCheque.Text = endCheque;

            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query =
                @"INSERT INTO ChequeBooks
                (
                    AccountNo,
                    IssueDate,
                    StartChequeNo,
                    EndChequeNo
                )
                VALUES
                (
                    @AccountNo,
                    GETDATE(),
                    @StartChequeNo,
                    @EndChequeNo
                )";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@AccountNo", accountNo);
                cmd.Parameters.AddWithValue("@StartChequeNo", startCheque);
                cmd.Parameters.AddWithValue("@EndChequeNo", endCheque);

                cmd.ExecuteNonQuery();

                for (int i = 0; i < count; i++)
                {
                    string chequeNo =
                        "CHQ" + (startNo + i).ToString("D3");

                    string chequeQuery =
                    @"INSERT INTO Cheques
                    (
                        ChequeNo,
                        AccountNo,
                        ChequeDate,
                        Amount,
                        Status
                    )
                    VALUES
                    (
                        @ChequeNo,
                        @AccountNo,
                        NULL,
                        NULL,
                        'Issued'
                    )";

                    SqlCommand chequeCmd =
                        new SqlCommand(chequeQuery, con);

                    chequeCmd.Parameters.AddWithValue(
                        "@ChequeNo", chequeNo);

                    chequeCmd.Parameters.AddWithValue(
                        "@AccountNo", accountNo);

                    chequeCmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Cheque Book Issued Successfully.");

            ClearFields();
            LoadChequeBooks();
        }

        private void LoadChequeBooks()
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query =
                @"SELECT
                    BookID,
                    AccountNo,
                    IssueDate,
                    StartChequeNo,
                    EndChequeNo
                FROM ChequeBooks";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvGeneratedCheques.DataSource = dt;
            }
        }

        private void dgvGeneratedCheques_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvGeneratedCheques.Rows[e.RowIndex];

            selectedBookID =
                Convert.ToInt32(row.Cells["BookID"].Value);

            txtAccountNo.Text =
                row.Cells["AccountNo"].Value.ToString();

            txtStartCheque.Text =
                row.Cells["StartChequeNo"].Value.ToString();

            txtEndCheque.Text =
                row.Cells["EndChequeNo"].Value.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedBookID == 0)
            {
                MessageBox.Show("Select a record first.");
                return;
            }

            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query =
                @"UPDATE ChequeBooks
                  SET
                    AccountNo=@AccountNo,
                    StartChequeNo=@StartChequeNo,
                    EndChequeNo=@EndChequeNo
                  WHERE BookID=@BookID";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@BookID", selectedBookID);

                cmd.Parameters.AddWithValue(
                    "@AccountNo", txtAccountNo.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@StartChequeNo", txtStartCheque.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@EndChequeNo", txtEndCheque.Text.Trim());

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Updated Successfully.");

            LoadChequeBooks();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedBookID == 0)
            {
                MessageBox.Show("Select a record first.");
                return;
            }

            DialogResult result =
                MessageBox.Show(
                    "Delete this cheque book?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query =
                "DELETE FROM ChequeBooks WHERE BookID=@BookID";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@BookID",
                    selectedBookID);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Deleted Successfully.");

            ClearFields();
            LoadChequeBooks();
        }

        private void txtSearch_TextChanged(
            object sender,
            EventArgs e)
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query =
                @"SELECT *
                  FROM ChequeBooks
                  WHERE AccountNo LIKE @Search";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, con);

                da.SelectCommand.Parameters.AddWithValue(
                    "@Search",
                    "%" + txtSearch.Text.Trim() + "%");

                DataTable dt = new DataTable();

                da.Fill(dt);

                dgvGeneratedCheques.DataSource = dt;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedBookID = 0;

            txtAccountNo.Clear();
            txtStartCheque.Clear();
            txtChequeCount.Clear();
            txtEndCheque.Clear();

            txtAccountNo.Focus();
        }
    }
}