using MunicipalServicesApplication.Data; // To access DataManager
using MunicipalServicesApplication.Models; // To access IssueReport class
using System;
using System.IO; // Required for Path.GetFileName
using System.Linq; // Required for Application.OpenForms
using System.Windows.Forms;

namespace MunicipalServicesApplication
{
    public partial class frmReportIssue : Form
    {
        public frmReportIssue()
        {
            InitializeComponent();
        }

        private void btnAttachMedia_Click(object sender, EventArgs e)
        {
            // Show the OpenFileDialog
            if (ofdAttachMedia.ShowDialog() == DialogResult.OK)
            {
                // Get the full path of the selected file
                string fullPath = ofdAttachMedia.FileName;

                // Store the full path in the Tag property for later use
                lblAttachedFile.Tag = fullPath;

                // Display just the file name to the user
                lblAttachedFile.Text = Path.GetFileName(fullPath);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // 1. Validation
            if (string.IsNullOrWhiteSpace(txtLocation.Text) || cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Please fill in both Location and Category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Stop the submission
            }

            // 2. Create and Populate the IssueReport object
            IssueReport newReport = new IssueReport
            {
                Location = txtLocation.Text,
                Category = cmbCategory.SelectedItem.ToString(),
                Description = rtxDescription.Text,
                AttachedFilePath = lblAttachedFile.Tag as string // Get full path from Tag
            };

            // 3. Store the new report
            DataManager.AllIssueReports.Add(newReport);

            // 4. Gamification Logic
            DataManager.CurrentCitizen.Points += 10;
            progReportingProgress.Value = Math.Min(100, progReportingProgress.Value + 20); // Increase progress bar

            // 5. User Feedback
            MessageBox.Show("Report submitted successfully! You earned 10 points.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // 6. Clear the form for the next entry
            ClearForm();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close(); // This will trigger the FormClosing event
        }

        private void frmReportIssue_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Find the main menu form among the open forms
            var mainMenu = Application.OpenForms.OfType<frmMainMenu>().FirstOrDefault();
            if (mainMenu != null)
            {
                // Update its points display and show it
                mainMenu.UpdatePointsDisplay();
                mainMenu.Show();
            }
        }

        private void ClearForm()
        {
            txtLocation.Clear();
            cmbCategory.SelectedIndex = -1; // Deselect item
            rtxDescription.Clear();
            lblAttachedFile.Text = "No file attached";
            lblAttachedFile.Tag = null;
        }

        private void btnAttachMedia_Click_1(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click_1(object sender, EventArgs e)
        {

        }

        private void progReportingProgress_Click(object sender, EventArgs e)
        {

        }

        private void frmReportIssue_FormClosing_1(object sender, FormClosingEventArgs e)
        {

        }
    }
}