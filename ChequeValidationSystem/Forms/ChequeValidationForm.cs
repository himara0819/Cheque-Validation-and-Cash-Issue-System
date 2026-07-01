using System;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ChequeValidationSystem
{
    public partial class ChequeValidationForm : Form
    {
        private string scannedChequeImagePath = "";
        private string storedSignaturePath = "";

        public ChequeValidationForm()
        {
            InitializeComponent();
        }

        private void ChequeValidationForm_Load(object sender, EventArgs e)
        {
            ClearDetailsOnly();
        }

        private void btnSearchCheque_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtChequeNo.Text))
            {
                MessageBox.Show("Please enter cheque number.");
                return;
            }

            ClearDetailsOnly();

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        SELECT 
                            ch.ChequeNo,
                            ch.AccountNo,
                            ch.ChequeDate,
                            ch.Amount,
                            ch.Status,
                            a.Balance,
                            a.SignaturePath,
                            c.CustomerName
                        FROM Cheques ch
                        INNER JOIN Accounts a ON ch.AccountNo = a.AccountNo
                        INNER JOIN Customers c ON a.CustomerID = c.CustomerID
                        WHERE ch.ChequeNo = @ChequeNo";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ChequeNo", txtChequeNo.Text.Trim());

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtAccountNo.Text = SafeText(reader["AccountNo"]);
                        txtCustomerName.Text = SafeText(reader["CustomerName"]);
                        txtChequeStatus.Text = SafeText(reader["Status"]);

                        if (reader["ChequeDate"] != DBNull.Value)
                            txtChequeDate.Text = Convert.ToDateTime(reader["ChequeDate"]).ToString("yyyy-MM-dd");
                        else
                            txtChequeDate.Text = "";

                        if (reader["Amount"] != DBNull.Value)
                            txtAmount.Text = Convert.ToDecimal(reader["Amount"]).ToString("0.00");
                        else
                            txtAmount.Text = "";

                        if (reader["Balance"] != DBNull.Value)
                            txtBalance.Text = Convert.ToDecimal(reader["Balance"]).ToString("0.00");
                        else
                            txtBalance.Text = "0.00";

                        storedSignaturePath = SafeText(reader["SignaturePath"]);

                        if (!string.IsNullOrWhiteSpace(storedSignaturePath) && File.Exists(storedSignaturePath))
                        {
                            picStoredSignature.ImageLocation = storedSignaturePath;
                            picStoredSignature.SizeMode = PictureBoxSizeMode.Zoom;
                        }

                        MessageBox.Show("Cheque details loaded successfully.");
                    }
                    else
                    {
                        MessageBox.Show("Cheque not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Error: " + ex.Message);
            }
        }

        private string SafeText(object value)
        {
            if (value == null || value == DBNull.Value)
                return "";

            return value.ToString() ?? "";
        }

        private void btnUploadChequeImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                scannedChequeImagePath = ofd.FileName;

                picChequeImage.ImageLocation = scannedChequeImagePath;
                picChequeImage.SizeMode = PictureBoxSizeMode.Zoom;

                picChequeSignature.ImageLocation = scannedChequeImagePath;
                picChequeSignature.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void btnValidateCheque_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAccountNo.Text))
            {
                MessageBox.Show("Please search cheque first.");
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Invalid cheque amount. Scan and save cheque first.");
                return;
            }

            if (!decimal.TryParse(txtBalance.Text, out decimal balance))
            {
                MessageBox.Show("Invalid account balance.");
                return;
            }

            if (!DateTime.TryParse(txtChequeDate.Text, out DateTime chequeDate))
            {
                MessageBox.Show("Invalid cheque date. Scan and save cheque first.");
                return;
            }

            bool balanceOk = balance >= amount;
            bool dateOk = chequeDate >= DateTime.Today.AddMonths(-3);
            bool statusOk = txtChequeStatus.Text.Equals("Scanned", StringComparison.OrdinalIgnoreCase)
                            || txtChequeStatus.Text.Equals("Issued", StringComparison.OrdinalIgnoreCase);

            bool signatureOk = !string.IsNullOrWhiteSpace(storedSignaturePath);

            lblSignatureResult.Text = signatureOk ? "Passed" : "Pending";
            lblBalanceResult.Text = balanceOk ? "Passed" : "Failed";
            lblChequeStatusResult.Text = statusOk && dateOk ? "Passed" : "Failed";

            if (balanceOk && dateOk && statusOk)
            {
                lblFinalResult.Text = "Cheque Valid";
                SaveValidationResult("Valid", "All checks passed");
                MessageBox.Show("Cheque is valid.");
            }
            else
            {
                string reason = "";

                if (!balanceOk) reason += "Insufficient balance. ";
                if (!dateOk) reason += "Cheque date expired. ";
                if (!statusOk) reason += "Invalid cheque status. ";

                lblFinalResult.Text = "Cheque Returned";
                SaveValidationResult("Returned", reason);
                MessageBox.Show("Cheque validation failed: " + reason);
            }
        }

        private void SaveValidationResult(string result, string reason)
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();

                string query = @"INSERT INTO ChequeValidations
                                (ChequeNo, AccountNo, Amount, ValidationDate, Result, Reason)
                                VALUES
                                (@ChequeNo, @AccountNo, @Amount, GETDATE(), @Result, @Reason)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ChequeNo", txtChequeNo.Text.Trim());
                cmd.Parameters.AddWithValue("@AccountNo", txtAccountNo.Text.Trim());
                cmd.Parameters.AddWithValue("@Amount", Convert.ToDecimal(txtAmount.Text));
                cmd.Parameters.AddWithValue("@Result", result);
                cmd.Parameters.AddWithValue("@Reason", reason);

                cmd.ExecuteNonQuery();
            }
        }

        private void btnProceedCashIssue_Click(object sender, EventArgs e)
        {
            if (lblFinalResult.Text != "Cheque Valid")
            {
                MessageBox.Show("Validate cheque first.");
                return;
            }

            try
            {
                decimal amount = Convert.ToDecimal(txtAmount.Text);
                decimal balance = Convert.ToDecimal(txtBalance.Text);

                CashIssueForm cashForm = new CashIssueForm(
                    txtChequeNo.Text.Trim(),
                    txtAccountNo.Text.Trim(),
                    txtCustomerName.Text.Trim(),
                    amount,
                    balance);

                cashForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error opening Cash Issue Form: " + ex.Message);
            }
        }

        private void btnReturnCheque_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtChequeNo.Text))
            {
                MessageBox.Show("Please search cheque first.");
                return;
            }

            ReturnChequeForm frm = new ReturnChequeForm(
                txtChequeNo.Text,
                txtAccountNo.Text,
                txtCustomerName.Text,
                Convert.ToDecimal(txtAmount.Text)
            );

            frm.ShowDialog();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearAll()
        {
            txtChequeNo.Clear();
            ClearDetailsOnly();
        }

        private void ClearDetailsOnly()
        {
            txtAccountNo.Clear();
            txtCustomerName.Clear();
            txtChequeDate.Clear();
            txtAmount.Clear();
            txtBalance.Clear();
            txtChequeStatus.Clear();

            picChequeImage.Image = null;
            picStoredSignature.Image = null;
            picChequeSignature.Image = null;

            scannedChequeImagePath = "";
            storedSignaturePath = "";

            lblSignatureResult.Text = "Pending";
            lblBalanceResult.Text = "Pending";
            lblChequeStatusResult.Text = "Pending";
            lblFinalResult.Text = "Pending";
        }

        private void txtBranch_TextChanged(object sender, EventArgs e) { }
        private void lblCustomerName_Click(object sender, EventArgs e) { }
        private void lblAmount_Click(object sender, EventArgs e) { }
        private void lblBranch_Click(object sender, EventArgs e) { }
        private void lblChequeDate_Click(object sender, EventArgs e) { }
        private void lblChequeNo_Click(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void lblStoredSignature_Click(object sender, EventArgs e) { }
        private void lblFinalResult_Click(object sender, EventArgs e) { }
        private void lblSignatureResult_Click(object sender, EventArgs e) { }
        private void lblBalanceResult_Click(object sender, EventArgs e) { }

        private void lblAccountNo_Click(object sender, EventArgs e)
        {

        }
    }
}