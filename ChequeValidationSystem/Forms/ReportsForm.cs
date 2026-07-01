using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace ChequeValidationSystem
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            dgvReports.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvReports.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvReports.ReadOnly = true;
            dgvReports.AllowUserToAddRows = false;
            dgvReports.RowHeadersVisible = false;
        }

        private void LoadReport(string query)
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    SqlDataAdapter da =
                        new SqlDataAdapter(query, con);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvReports.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCashTransactions_Click(object sender, EventArgs e)
        {
            LoadReport("SELECT * FROM CashTransactions");
        }

        private void btnReturnedCheques_Click(object sender, EventArgs e)
        {
            LoadReport("SELECT * FROM ReturnedCheques");
        }

        private void btnAccountBalances_Click(object sender, EventArgs e)
        {
            LoadReport(@"
                SELECT
                    a.AccountNo,
                    c.CustomerName,
                    a.AccountType,
                    a.Balance
                FROM Accounts a
                INNER JOIN Customers c
                ON a.CustomerID = c.CustomerID");
        }

        private void btnAllReports_Click(object sender, EventArgs e)
        {
            LoadReport("SELECT * FROM Cheques");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvReports.DataSource = null;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReports.Rows.Count == 0)
                {
                    MessageBox.Show("No data available to export.");
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Workbook|*.xlsx";
                saveFileDialog.FileName = "ChequeReport.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    XLWorkbook workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Reports");

                    // Column Headers
                    for (int i = 0; i < dgvReports.Columns.Count; i++)
                    {
                        worksheet.Cell(1, i + 1).Value =
                            dgvReports.Columns[i].HeaderText;
                    }

                    // Data Rows
                    for (int i = 0; i < dgvReports.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvReports.Columns.Count; j++)
                        {
                            worksheet.Cell(i + 2, j + 1).Value =
                                dgvReports.Rows[i].Cells[j].Value?.ToString();
                        }
                    }

                    workbook.SaveAs(saveFileDialog.FileName);

                    MessageBox.Show(
                        "Excel report exported successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReports.Rows.Count == 0)
                {
                    MessageBox.Show("No data available to export.");
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "PDF File|*.pdf";
                saveFileDialog.FileName = "ChequeReport.pdf";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    Document document = new Document(PageSize.A4.Rotate());

                    PdfWriter.GetInstance(
                        document,
                        new FileStream(saveFileDialog.FileName, FileMode.Create));

                    document.Open();

                    Paragraph title =
                        new Paragraph("Cheque Validation System Report");

                    title.Alignment = Element.ALIGN_CENTER;

                    document.Add(title);
                    document.Add(new Paragraph(" "));

                    PdfPTable table =
                        new PdfPTable(dgvReports.Columns.Count);

                    table.WidthPercentage = 100;

                    // Headers
                    foreach (DataGridViewColumn column in dgvReports.Columns)
                    {
                        table.AddCell(column.HeaderText);
                    }

                    // Data
                    foreach (DataGridViewRow row in dgvReports.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                table.AddCell(cell.Value?.ToString() ?? "");
                            }
                        }
                    }

                    document.Add(table);
                    document.Close();

                    MessageBox.Show(
                        "PDF report exported successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvReports_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}