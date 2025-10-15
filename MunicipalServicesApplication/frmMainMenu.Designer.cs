namespace MunicipalServicesApplication
{
    partial class frmMainMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnReportIssue = new System.Windows.Forms.Button();
            this.btnViewEvents = new System.Windows.Forms.Button();
            this.btnCheckStatus = new System.Windows.Forms.Button();
            this.lblPointsTitle = new System.Windows.Forms.Label();
            this.lblPointsDisplay = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnReportIssue
            // 
            this.btnReportIssue.Location = new System.Drawing.Point(293, 31);
            this.btnReportIssue.Name = "btnReportIssue";
            this.btnReportIssue.Size = new System.Drawing.Size(163, 23);
            this.btnReportIssue.TabIndex = 0;
            this.btnReportIssue.Text = "Report an Issue";
            this.btnReportIssue.UseVisualStyleBackColor = true;
            this.btnReportIssue.Click += new System.EventHandler(this.btnReportIssue_Click);
            // 
            // btnViewEvents
            // 
            this.btnViewEvents.Location = new System.Drawing.Point(241, 194);
            this.btnViewEvents.Name = "btnViewEvents";
            this.btnViewEvents.Size = new System.Drawing.Size(248, 23);
            this.btnViewEvents.TabIndex = 1;
            this.btnViewEvents.Text = "Local Events & Announcements";
            this.btnViewEvents.UseVisualStyleBackColor = true;
            // 
            // btnCheckStatus
            // 
            this.btnCheckStatus.Location = new System.Drawing.Point(241, 397);
            this.btnCheckStatus.Name = "btnCheckStatus";
            this.btnCheckStatus.Size = new System.Drawing.Size(243, 23);
            this.btnCheckStatus.TabIndex = 2;
            this.btnCheckStatus.Text = "Check Service Request Status";
            this.btnCheckStatus.UseVisualStyleBackColor = true;
            // 
            // lblPointsTitle
            // 
            this.lblPointsTitle.AutoSize = true;
            this.lblPointsTitle.Location = new System.Drawing.Point(318, 348);
            this.lblPointsTitle.Name = "lblPointsTitle";
            this.lblPointsTitle.Size = new System.Drawing.Size(78, 16);
            this.lblPointsTitle.TabIndex = 3;
            this.lblPointsTitle.Text = "Your Points:";
            // 
            // lblPointsDisplay
            // 
            this.lblPointsDisplay.AutoSize = true;
            this.lblPointsDisplay.Location = new System.Drawing.Point(412, 348);
            this.lblPointsDisplay.Name = "lblPointsDisplay";
            this.lblPointsDisplay.Size = new System.Drawing.Size(14, 16);
            this.lblPointsDisplay.TabIndex = 4;
            this.lblPointsDisplay.Text = "0";
            // 
            // frmMainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblPointsDisplay);
            this.Controls.Add(this.lblPointsTitle);
            this.Controls.Add(this.btnCheckStatus);
            this.Controls.Add(this.btnViewEvents);
            this.Controls.Add(this.btnReportIssue);
            this.Name = "frmMainMenu";
            this.Text = "Municipal Services Main Menu";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMainMenu_FormClosing_1);
            this.Load += new System.EventHandler(this.frmMainMenu_Load_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnReportIssue;
        private System.Windows.Forms.Button btnViewEvents;
        private System.Windows.Forms.Button btnCheckStatus;
        private System.Windows.Forms.Label lblPointsTitle;
        private System.Windows.Forms.Label lblPointsDisplay;
    }
}

