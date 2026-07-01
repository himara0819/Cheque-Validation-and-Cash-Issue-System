using System;
using System.Drawing.Printing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Tesseract;

namespace ChequeValidationSystem
{
    public partial class ScanChequeForm : Form
    {
        private string selectedImagePath = "";

        public ScanChequeForm()
        {
            InitializeComponent();
        }

        private void ScanChequeForm_Load(object sender, EventArgs e)
        {

        }

        private void btnUploadCheque_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = ofd.FileName;

                picChequeImage.ImageLocation = selectedImagePath;
                picChequeImage.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void btnScanCheque_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedImagePath))
            {
                MessageBox.Show(
                    "Please upload cheque image first.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string tessPath = Application.StartupPath + @"\tessdata";

                using (var engine = new TesseractEngine(
                    tessPath,
                    "eng",
                    EngineMode.LstmOnly))
                {
                    // Improve OCR accuracy
                    engine.SetVariable(
                        "tessedit_char_whitelist",
                        "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789/:.,- ");

                    using (var img = Pix.LoadFromFile(selectedImagePath))
                    using (var page = engine.Process(
                        img,
                        PageSegMode.Auto))
                    {
                        string ocrText = page.GetText();

                        // Show OCR text for debugging
                        MessageBox.Show(
                            ocrText,
                            "RAW OCR OUTPUT",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        txtOCRResult.Text = ocrText;

                        // Extract fields
                        ExtractChequeDetails(ocrText);
                    }
                }

                MessageBox.Show(
                    "Cheque scanned successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "OCR Error:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ExtractChequeDetails(string text)
        {
            txtOCRResult.Text = text;

            // ================= ACCOUNT NUMBER =================

            txtAccountNo.Clear();

            string accountNo = "";

            // First search: Account No: ACC004
            Match accMatch = Regex.Match(
                text,
                @"ACCO?\d{3,6}",
                RegexOptions.IgnoreCase);

            if (accMatch.Success)
            {
                if (accMatch.Success)
                {
                    accountNo = accMatch.Value.ToUpper();

                    // OCR correction
                    accountNo = accountNo.Replace("ACCO", "ACC");

                    Match accValue = Regex.Match(
                        accountNo,
                        @"ACC\d+",
                        RegexOptions.IgnoreCase);

                    if (accValue.Success)
                    {
                        accountNo = accValue.Value.ToUpper();
                    }
                }
            }

            // Backup search anywhere in OCR text
            if (string.IsNullOrEmpty(accountNo))
            {
                accMatch = Regex.Match(
                    text,
                    @"\bACC\d{3,6}\b",
                    RegexOptions.IgnoreCase);

                if (accMatch.Success)
                    accountNo = accMatch.Value.ToUpper();
            }

            // OCR corrections
            accountNo = accountNo
                .Replace("O", "0")
                .Replace("I", "1")
                .Replace("L", "1")
                .Replace("S", "5");

            txtAccountNo.Text = accountNo;

            // ================= CHEQUE NUMBER =================

            txtChequeNo.Clear();

            string chequeNo = "";

            Match chqMatch = Regex.Match(
                text,
                @"CHQ[0-9A-Z]{2,10}",
                RegexOptions.IgnoreCase);

            if (chqMatch.Success)
            {
                chequeNo = chqMatch.Value.ToUpper();

                chequeNo = chequeNo
                    .Replace("O", "")
                    .Replace("D", "")
                    .Replace("E", "")
                    .Replace("S", "")
                    .Replace("I", "")
                    .Replace("L", "");

                Match finalMatch = Regex.Match(
                    chequeNo,
                    @"CHQ\d{3,6}",
                    RegexOptions.IgnoreCase);

                if (finalMatch.Success)
                {
                    txtChequeNo.Text = finalMatch.Value.ToUpper();
                }
                else
                {
                    txtChequeNo.Text = chequeNo;
                }
            }
            else
            {
                Match micrMatch = Regex.Match(
                    text,
                    @"\bCHQ[0-9]{3,6}\b",
                    RegexOptions.IgnoreCase);

                if (micrMatch.Success)
                {
                    txtChequeNo.Text = micrMatch.Value.ToUpper();
                }
            }

            // ================= AMOUNT =================

            txtAmount.Clear();

            // OCR corrections
            text = text.Replace("5.000.00", "5000.00");
            text = text.Replace("10.000.00", "10000.00");
            text = text.Replace("20.000.00", "20000.00");

            Match amountMatch = Regex.Match(
                text,
                @"\b\d{4,6}\.\d{2}\b");

            if (amountMatch.Success)
            {
                txtAmount.Text = amountMatch.Value;
            }
            else
            {
                if (text.IndexOf("Five Thousand",
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    txtAmount.Text = "5000.00";
                }
                else if (text.IndexOf("Ten Thousand",
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    txtAmount.Text = "10000.00";
                }
                else if (text.IndexOf("Twenty Thousand",
                    StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    txtAmount.Text = "20000.00";
                }
            }

            // ================= DATE =================

            txtChequeDate.Clear();

            Match dateMatch = Regex.Match(
                text,
                @"\d{2}/\d{2}/\d{4}");

            if (dateMatch.Success)
            {
                if (DateTime.TryParseExact(
                    dateMatch.Value,
                    "dd/MM/yyyy",
                    null,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime chequeDate))
                {
                    txtChequeDate.Text =
                        chequeDate.ToString("yyyy-MM-dd");
                }
            }
        }

        private void btnSaveCheque_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtChequeNo.Text) ||
                string.IsNullOrWhiteSpace(txtAccountNo.Text) ||
                string.IsNullOrWhiteSpace(txtAmount.Text) ||
                string.IsNullOrWhiteSpace(txtChequeDate.Text))
            {
                MessageBox.Show("Please scan cheque first.");
                return;
            }

            try
            {
                decimal amount = Convert.ToDecimal(txtAmount.Text);
                DateTime chequeDate = Convert.ToDateTime(txtChequeDate.Text);

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string chequeNo = txtChequeNo.Text.Trim().ToUpper();
                    string accountNo = txtAccountNo.Text.Trim().ToUpper();

                    string checkQuery = @"
                SELECT COUNT(*)
                FROM Cheques
                WHERE ChequeNo = @ChequeNo
                AND AccountNo = @AccountNo";

                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);

                    checkCmd.Parameters.AddWithValue("@ChequeNo", chequeNo);
                    checkCmd.Parameters.AddWithValue("@AccountNo", accountNo);

                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count == 0)
                    {
                        MessageBox.Show(
                            "Cheque not found in issued cheque records.");
                        return;
                    }

                    string updateQuery = @"
                UPDATE Cheques
                SET
                    ChequeDate = @ChequeDate,
                    Amount = @Amount,
                    Status = 'Scanned'
                WHERE
                    ChequeNo = @ChequeNo
                    AND AccountNo = @AccountNo";

                    SqlCommand cmd = new SqlCommand(updateQuery, con);

                    cmd.Parameters.AddWithValue("@ChequeDate", chequeDate);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@ChequeNo", chequeNo);
                    cmd.Parameters.AddWithValue("@AccountNo", accountNo);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show(
                            "Cheque details saved successfully.");
                    }
                    else
                    {
                        MessageBox.Show(
                            "No records updated.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Save Error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtChequeNo.Clear();
            txtAccountNo.Clear();
            txtAmount.Clear();
            txtChequeDate.Clear();
            txtOCRResult.Clear();

            picChequeImage.Image = null;

            selectedImagePath = "";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnlChequeDetails_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}