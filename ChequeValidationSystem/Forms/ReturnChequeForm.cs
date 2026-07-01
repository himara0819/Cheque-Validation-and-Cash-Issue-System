using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.IO;

namespace ChequeValidationSystem
{
    public partial class ReturnChequeForm : Form
    {
        public ReturnChequeForm()
        {
            InitializeComponent();
        }

        public ReturnChequeForm(string chequeNo,
                                string accountNo,
                                string customerName,
                                decimal amount)
        {
            InitializeComponent();

            txtChequeNo.Text = chequeNo;
            txtAccountNo.Text = accountNo;
            txtCustomerName.Text = customerName;
            txtAmount.Text = amount.ToString("0.00");
        }

        private void ReturnChequeForm_Load(object sender, EventArgs e)
        {
            cmbReason.Items.Clear();

            cmbReason.Items.Add("Insufficient Balance");
            cmbReason.Items.Add("Signature Mismatch");
            cmbReason.Items.Add("Invalid Cheque Status");
            cmbReason.Items.Add("OCR Details Mismatch");
            cmbReason.Items.Add("Other");

            cmbReason.SelectedIndex = 0;

            txtChequeNo.ReadOnly = true;
            txtAccountNo.ReadOnly = true;
            txtCustomerName.ReadOnly = true;
            txtAmount.ReadOnly = true;
        }

        private void btnSaveReturn_Click(object sender, EventArgs e)
        {
            try
            {
                string reason;

                if (cmbReason.Text == "Other")
                {
                    reason = txtOtherReason.Text.Trim();

                    if (reason == "")
                    {
                        MessageBox.Show("Please enter return reason.");
                        return;
                    }
                }
                else
                {
                    reason = cmbReason.Text;
                }

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlTransaction trans = con.BeginTransaction();

                    try
                    {
                        string updateCheque =
                        @"UPDATE Cheques
                          SET Status = 'Returned'
                          WHERE ChequeNo = @ChequeNo";

                        SqlCommand cmd1 =
                            new SqlCommand(updateCheque, con, trans);

                        cmd1.Parameters.AddWithValue(
                            "@ChequeNo",
                            txtChequeNo.Text.Trim());

                        cmd1.ExecuteNonQuery();

                        string insertReturn =
                        @"INSERT INTO ReturnedCheques
                          (ChequeNo,
                           AccountNo,
                           Amount,
                           Reason,
                           ReturnDate,
                           ReturnedBy)
                          VALUES
                          (@ChequeNo,
                           @AccountNo,
                           @Amount,
                           @Reason,
                           @ReturnDate,
                           @ReturnedBy)";

                        SqlCommand cmd2 =
                            new SqlCommand(insertReturn, con, trans);

                        cmd2.Parameters.AddWithValue(
                            "@ChequeNo",
                            txtChequeNo.Text.Trim());

                        cmd2.Parameters.AddWithValue(
                            "@AccountNo",
                            txtAccountNo.Text.Trim());

                        cmd2.Parameters.AddWithValue(
                            "@Amount",
                            Convert.ToDecimal(txtAmount.Text));

                        cmd2.Parameters.AddWithValue(
                            "@Reason",
                            reason);

                        cmd2.Parameters.AddWithValue(
                            "@ReturnDate",
                            DateTime.Now);

                        cmd2.Parameters.AddWithValue(
                            "@ReturnedBy",
                            "Administrator");

                        cmd2.ExecuteNonQuery();
                        trans.Commit();

                        Bitmap bmp = new Bitmap(
                            picReturnCheque.Width,
                            picReturnCheque.Height);

                        using (Graphics g = Graphics.FromImage(bmp))
                        {
                            g.Clear(Color.White);

                            Font title =
                                new Font("Segoe UI", 11, FontStyle.Bold);

                            Font body =
                                new Font("Segoe UI", 9);

                            g.DrawString(
                                "✗ CHEQUE RETURNED",
                                title,
                                Brushes.Red,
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
                                $"Reason : {reason}",
                                body,
                                Brushes.Black,
                                10,
                                190);

                            g.DrawString(
                                $"Date : {DateTime.Now:dd/MM/yyyy}",
                                body,
                                Brushes.Black,
                                10,
                                220);
                        }

                        picReturnCheque.Image = bmp;
                        picReturnCheque.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();

                        MessageBox.Show(
                            ex.Message,
                            "Database Error",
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

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbReason.SelectedIndex = 0;
            txtOtherReason.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtOtherReason_TextChanged(object sender, EventArgs e)
        {
        }

        private void pnlSummary_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}