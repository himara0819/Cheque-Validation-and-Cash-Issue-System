using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Drawing;

namespace ChequeValidationSystem
{
    public partial class CashIssueForm : Form
    {
        public CashIssueForm()
        {
            InitializeComponent();
        }

        public CashIssueForm(string chequeNo,
                             string accountNo,
                             string customerName,
                             decimal amount,
                             decimal balance)
        {
            InitializeComponent();

            txtChequeNo.Text = chequeNo;
            txtAccountNo.Text = accountNo;
            txtCustomerName.Text = customerName;
            txtAmount.Text = amount.ToString("0.00");
            txtCurrentBalance.Text = balance.ToString("0.00");

            decimal newBalance = balance - amount;
            txtNewBalance.Text = newBalance.ToString("0.00");
        }

        private void CashIssueForm_Load(object sender, EventArgs e)
        {
            txtChequeNo.ReadOnly = true;
            txtAccountNo.ReadOnly = true;
            txtCustomerName.ReadOnly = true;
            txtAmount.ReadOnly = true;
            txtCurrentBalance.ReadOnly = true;
            txtNewBalance.ReadOnly = true;
        }

        private void btnConfirmCashIssue_Click(object sender, EventArgs e)
        {
            try
            {
                decimal amount = Convert.ToDecimal(txtAmount.Text);
                decimal balance = Convert.ToDecimal(txtCurrentBalance.Text);

                if (amount > balance)
                {
                    MessageBox.Show(
                        "Insufficient balance.",
                        "Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        // Update account balance
                        string updateBalanceQuery =
                        @"UPDATE Accounts
                          SET Balance = Balance - @Amount
                          WHERE AccountNo = @AccountNo";

                        SqlCommand updateBalanceCmd =
                            new SqlCommand(updateBalanceQuery, con, transaction);

                        updateBalanceCmd.Parameters.AddWithValue("@Amount", amount);
                        updateBalanceCmd.Parameters.AddWithValue("@AccountNo", txtAccountNo.Text);

                        updateBalanceCmd.ExecuteNonQuery();

                        // Update cheque status
                        string updateChequeQuery =
                        @"UPDATE Cheques
                          SET Status = 'Used'
                          WHERE ChequeNo = @ChequeNo";

                        SqlCommand updateChequeCmd =
                            new SqlCommand(updateChequeQuery, con, transaction);

                        updateChequeCmd.Parameters.AddWithValue("@ChequeNo", txtChequeNo.Text);

                        updateChequeCmd.ExecuteNonQuery();

                        // Save transaction
                        string insertTransactionQuery =
                        @"INSERT INTO CashTransactions
                        (ChequeNo, AccountNo, CustomerName, Amount, IssuedBy)
                        VALUES
                        (@ChequeNo, @AccountNo, @CustomerName, @Amount, @IssuedBy)";
                        SqlCommand transactionCmd =
                            new SqlCommand(insertTransactionQuery, con, transaction);

                        transactionCmd.Parameters.AddWithValue("@ChequeNo", txtChequeNo.Text);
                        transactionCmd.Parameters.AddWithValue("@AccountNo", txtAccountNo.Text);
                        transactionCmd.Parameters.AddWithValue("@CustomerName", txtCustomerName.Text);
                        transactionCmd.Parameters.AddWithValue("@Amount", amount);
                        transactionCmd.Parameters.AddWithValue("@IssuedBy", "Cashier");

                        transactionCmd.ExecuteNonQuery();

                        transaction.Commit();
                        ShowSuccessReceipt();

                        MessageBox.Show(
                            "Cash issued successfully.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        btnConfirmCashIssue.Enabled = false;

                        txtChequeNo.ReadOnly = true;
                        txtAccountNo.ReadOnly = true;
                        txtCustomerName.ReadOnly = true;
                        txtAmount.ReadOnly = true;
                        txtCurrentBalance.ReadOnly = true;
                        txtNewBalance.ReadOnly = true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "Database Error: " + ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void ShowSuccessReceipt()
        {
            Bitmap bmp = new Bitmap(
                picCashIssue.Width,
                picCashIssue.Height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                Font title =
                    new Font("Segoe UI", 11, FontStyle.Bold);

                Font body =
                    new Font("Segoe UI", 9);

                g.DrawString(
                    "✓ CASH ISSUED SUCCESSFULLY",
                    title,
                    Brushes.Green,
                    10,
                    20);

                g.DrawString(
                    $"Cheque No : {txtChequeNo.Text}",
                    body,
                    Brushes.Black,
                    10,
                    70);

                g.DrawString(
                    $"Account : {txtAccountNo.Text}",
                    body,
                    Brushes.Black,
                    10,
                    100);

                g.DrawString(
                    $"Customer : {txtCustomerName.Text}",
                    body,
                    Brushes.Black,
                    10,
                    130);

                g.DrawString(
                    $"Amount : Rs. {txtAmount.Text}",
                    body,
                    Brushes.Black,
                    10,
                    160);

                g.DrawString(
                    $"Date : {DateTime.Now:dd/MM/yyyy}",
                    body,
                    Brushes.Black,
                    10,
                    190);
            }

            picCashIssue.Image = bmp;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtChequeNo.Clear();
            txtAccountNo.Clear();
            txtCustomerName.Clear();
            txtAmount.Clear();
            txtCurrentBalance.Clear();
            txtNewBalance.Clear();

            btnConfirmCashIssue.Enabled = true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void lblSubTitle_Click(object sender, EventArgs e)
        {

        }

        
    }
}