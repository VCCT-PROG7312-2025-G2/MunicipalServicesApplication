using MunicipalServicesApplication.Data; // To access DataManager
using System;
using System.Windows.Forms;

namespace MunicipalServicesApplication
{
    public partial class frmMainMenu : Form
    {
        public frmMainMenu()
        {
            InitializeComponent();
        }

        private void frmMainMenu_Load(object sender, EventArgs e)
        {
            // Disable buttons for features that are not yet implemented
            btnViewEvents.Enabled = false;
            btnCheckStatus.Enabled = false;

            // Update the points display when the form loads
            UpdatePointsDisplay();
        }

        private void btnReportIssue_Click(object sender, EventArgs e)
        {
            // Create an instance of the report issue form
            frmReportIssue reportForm = new frmReportIssue();

            // Show the report form and hide the main menu
            reportForm.Show();
            this.Hide();
        }

        // This method will be called when we return to the main menu
        public void UpdatePointsDisplay()
        {
            lblPointsDisplay.Text = DataManager.CurrentCitizen.Points.ToString();
        }

        private void frmMainMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Ensure the entire application exits when the main menu is closed
            Application.Exit();
        }

        private void frmMainMenu_Load_1(object sender, EventArgs e)
        {

        }

        private void frmMainMenu_FormClosing_1(object sender, FormClosingEventArgs e)
        {

        }
    }
}