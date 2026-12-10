namespace WinFormsApp2
{
    partial class DatabaseForm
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
            this.root = new WinFormsApp2.SkyPanel();
            this.host = new System.Windows.Forms.Panel();
            this.tabBookings = new WinFormsApp2.DbBookingsTab();
            this.tabNew = new WinFormsApp2.DbNewBookingTab();
            this.tabReports = new WinFormsApp2.DbReportsTab();
            this.header = new WinFormsApp2.GlassPanel();
            this.btnClose = new WinFormsApp2.PillButton();
            this.btnTabReports = new WinFormsApp2.PillButton();
            this.btnTabNew = new WinFormsApp2.PillButton();
            this.btnTabBookings = new WinFormsApp2.PillButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.root.SuspendLayout();
            this.host.SuspendLayout();
            this.header.SuspendLayout();
            this.SuspendLayout();
            // 
            // root
            // 
            this.root.Controls.Add(this.host);
            this.root.Controls.Add(this.header);
            this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.Location = new System.Drawing.Point(0, 0);
            this.root.OverlayStrength = 1.5F;
            this.root.Padding = new System.Windows.Forms.Padding(28, 18, 28, 22);
            this.root.Size = new System.Drawing.Size(1200, 740);
            this.root.Name = "root";
            // 
            // host
            // 
            this.host.Controls.Add(this.tabBookings);
            this.host.Controls.Add(this.tabNew);
            this.host.Controls.Add(this.tabReports);
            this.host.BackColor = System.Drawing.Color.Transparent;
            this.host.Dock = System.Windows.Forms.DockStyle.Fill;
            this.host.Location = new System.Drawing.Point(28, 82);
            this.host.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.host.Size = new System.Drawing.Size(1144, 636);
            this.host.Name = "host";
            // 
            // tabBookings
            // 
            this.tabBookings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabBookings.Location = new System.Drawing.Point(0, 14);
            this.tabBookings.Size = new System.Drawing.Size(1144, 622);
            this.tabBookings.Name = "tabBookings";
            // 
            // tabNew
            // 
            this.tabNew.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabNew.Location = new System.Drawing.Point(0, 14);
            this.tabNew.Size = new System.Drawing.Size(1144, 622);
            this.tabNew.Name = "tabNew";
            // 
            // tabReports
            // 
            this.tabReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabReports.Location = new System.Drawing.Point(0, 14);
            this.tabReports.Size = new System.Drawing.Size(1144, 622);
            this.tabReports.Name = "tabReports";
            // 
            // header
            // 
            this.header.Controls.Add(this.btnClose);
            this.header.Controls.Add(this.btnTabReports);
            this.header.Controls.Add(this.btnTabNew);
            this.header.Controls.Add(this.btnTabBookings);
            this.header.Controls.Add(this.lblTitle);
            this.header.Border = System.Drawing.Color.FromArgb(50, 255, 255, 255);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Fill = System.Drawing.Color.FromArgb(60, 255, 255, 255);
            this.header.Location = new System.Drawing.Point(28, 18);
            this.header.Radius = 32;
            this.header.Size = new System.Drawing.Size(1144, 64);
            this.header.Name = "header";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnClose.Fill = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(1030, 12);
            this.btnClose.ShowIcon = false;
            this.btnClose.Size = new System.Drawing.Size(100, 40);
            this.btnClose.Text = "Close";
            this.btnClose.TextColor = System.Drawing.Color.FromArgb(24, 18, 80);
            this.btnClose.Name = "btnClose";
            // 
            // btnTabReports
            // 
            this.btnTabReports.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnTabReports.Fill = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.btnTabReports.Location = new System.Drawing.Point(862, 12);
            this.btnTabReports.ShowIcon = false;
            this.btnTabReports.Size = new System.Drawing.Size(140, 40);
            this.btnTabReports.Text = "Reports";
            this.btnTabReports.TextColor = System.Drawing.Color.White;
            this.btnTabReports.Name = "btnTabReports";
            // 
            // btnTabNew
            // 
            this.btnTabNew.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnTabNew.Fill = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.btnTabNew.Location = new System.Drawing.Point(714, 12);
            this.btnTabNew.ShowIcon = false;
            this.btnTabNew.Size = new System.Drawing.Size(140, 40);
            this.btnTabNew.Text = "New booking";
            this.btnTabNew.TextColor = System.Drawing.Color.White;
            this.btnTabNew.Name = "btnTabNew";
            // 
            // btnTabBookings
            // 
            this.btnTabBookings.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnTabBookings.Fill = System.Drawing.Color.FromArgb(41, 171, 255);
            this.btnTabBookings.Location = new System.Drawing.Point(566, 12);
            this.btnTabBookings.ShowIcon = false;
            this.btnTabBookings.Size = new System.Drawing.Size(140, 40);
            this.btnTabBookings.Text = "Bookings";
            this.btnTabBookings.TextColor = System.Drawing.Color.FromArgb(10, 20, 40);
            this.btnTabBookings.Name = "btnTabBookings";
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Symbol", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(26, 0);
            this.lblTitle.Size = new System.Drawing.Size(420, 64);
            this.lblTitle.Text = "\u2708  AeroBook  \u00B7  Database";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            // 
            // DatabaseForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(30, 34, 48);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AeroBook - Database";
            this.ClientSize = new System.Drawing.Size(1200, 740);
            this.Controls.Add(this.root);
            this.Name = "DatabaseForm";
            this.root.ResumeLayout(false);
            this.host.ResumeLayout(false);
            this.header.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal WinFormsApp2.SkyPanel root;
        internal System.Windows.Forms.Panel host;
        internal WinFormsApp2.DbBookingsTab tabBookings;
        internal WinFormsApp2.DbNewBookingTab tabNew;
        internal WinFormsApp2.DbReportsTab tabReports;
        internal WinFormsApp2.GlassPanel header;
        internal WinFormsApp2.PillButton btnClose;
        internal WinFormsApp2.PillButton btnTabReports;
        internal WinFormsApp2.PillButton btnTabNew;
        internal WinFormsApp2.PillButton btnTabBookings;
        internal System.Windows.Forms.Label lblTitle;
    }
}
