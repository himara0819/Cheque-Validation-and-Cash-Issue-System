using System;
using System.Drawing;
using System.Windows.Forms;

namespace ChequeValidationSystem.Forms
{
    public partial class MainForm : Form
    {
        private Form activeForm = null;

        public MainForm()
        {
            InitializeComponent();
        }

        private void ResetMenu()
        {
            btnDashboard.FillColor = Color.FromArgb(0, 18, 50);
            btnCustomers.FillColor = Color.FromArgb(0, 18, 50);
            btnAccounts.FillColor = Color.FromArgb(0, 18, 50);
            btnChequeBooks.FillColor = Color.FromArgb(0, 18, 50);
            btnScanCheque.FillColor = Color.FromArgb(0, 18, 50);
            btnValidation.FillColor = Color.FromArgb(0, 18, 50);
            btnCashIssue.FillColor = Color.FromArgb(0, 18, 50);
            btnReturned.FillColor = Color.FromArgb(0, 18, 50);
            btnReports.FillColor = Color.FromArgb(0, 18, 50);
        }

        private void HighlightMenu(Guna.UI2.WinForms.Guna2Button activeButton)
        {
            ResetMenu();

            activeButton.FillColor = Color.FromArgb(60, 80, 120);
        }
        private void MainForm_Load(object sender, EventArgs e)
        {

            lblClock.Text = DateTime.Now.ToString("HH:mm:ss");

            timerClock.Start();

            lblAdmin.Text = "Administrator";

            if (btnDashboard != null)
                btnDashboard.PerformClick();
        }

        private void OpenForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();

            activeForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);

            childForm.BringToFront();
            childForm.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            HighlightMenu(btnDashboard);
            lblSystemTitle.Text = "Dashboard";
            OpenForm(new DashboardForm());
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            HighlightMenu(btnCustomers);
            lblSystemTitle.Text = "Customer Management";
            OpenForm(new CustomerForm());
        }

        private void btnAccounts_Click(object sender, EventArgs e)
        {
            HighlightMenu(btnAccounts);
            lblSystemTitle.Text = "Account Management";
            OpenForm(new AccountForm());
        }

        private void btnChequeBooks_Click(object sender, EventArgs e)
        {
            HighlightMenu(btnChequeBooks);
            lblSystemTitle.Text = "Cheque Book Management";
            OpenForm(new ChequeBookForm());
        }

        private void btnScanCheque_Click(object sender, EventArgs e)
        {
            HighlightMenu(btnScanCheque);
            lblSystemTitle.Text = "Cheque OCR Scanner";
            OpenForm(new ScanChequeForm());
        }

        private void btnValidation_Click(object sender, EventArgs e)
        {
            HighlightMenu(btnValidation);
            lblSystemTitle.Text = "Cheque Validation";
            OpenForm(new ChequeValidationForm());
        }

        private void btnCashIssue_Click(object sender, EventArgs e)
        {
            HighlightMenu(btnCashIssue);
            lblSystemTitle.Text = "Cash Issue";
            OpenForm(new CashIssueForm());
        }

        private void btnReturned_Click(object sender, EventArgs e)
        {
            HighlightMenu(btnReturned);
            lblSystemTitle.Text = "Returned Cheques";
            OpenForm(new ReturnChequeForm());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            HighlightMenu(btnReports);
            lblSystemTitle.Text = "Reports & Analytics";
            OpenForm(new ReportsForm());
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();
                login.Show();
                this.Hide();
            }
        }

        private void picLogo_Click(object sender, EventArgs e)
        {
        }

        private void lblBankName_Click(object sender, EventArgs e)
        {
        }

        private void lblSystemTitle_Click(object sender, EventArgs e)
        {
        }

        private void lblAdmin_Click(object sender, EventArgs e)
        {
        }

        private void lblUser_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("HH:mm:ss");
            this.Text = DateTime.Now.ToString("HH:mm:ss");
        }


        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}