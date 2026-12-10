namespace WinFormsApp2
{
    partial class Form1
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
            this.pageLogin = new WinFormsApp2.LoginPage();
            this.pageHome = new WinFormsApp2.HomePage();
            this.pageBooking = new WinFormsApp2.BookingPage();
            this.pagePassenger = new WinFormsApp2.PassengerPage();
            this.pagePayment = new WinFormsApp2.PaymentPage();
            this.pageSummary = new WinFormsApp2.SummaryPage();
            this.pageStats = new WinFormsApp2.StatsPage();
            this.SuspendLayout();
            // 
            // pageLogin
            // 
            this.pageLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageLogin.Location = new System.Drawing.Point(0, 0);
            this.pageLogin.Size = new System.Drawing.Size(1280, 780);
            this.pageLogin.Name = "pageLogin";
            // 
            // pageHome
            // 
            this.pageHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageHome.Location = new System.Drawing.Point(0, 0);
            this.pageHome.Size = new System.Drawing.Size(1280, 780);
            this.pageHome.Name = "pageHome";
            // 
            // pageBooking
            // 
            this.pageBooking.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageBooking.Location = new System.Drawing.Point(0, 0);
            this.pageBooking.Size = new System.Drawing.Size(1280, 780);
            this.pageBooking.Name = "pageBooking";
            // 
            // pagePassenger
            // 
            this.pagePassenger.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pagePassenger.Location = new System.Drawing.Point(0, 0);
            this.pagePassenger.Size = new System.Drawing.Size(1280, 780);
            this.pagePassenger.Name = "pagePassenger";
            // 
            // pagePayment
            // 
            this.pagePayment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pagePayment.Location = new System.Drawing.Point(0, 0);
            this.pagePayment.Size = new System.Drawing.Size(1280, 780);
            this.pagePayment.Name = "pagePayment";
            // 
            // pageSummary
            // 
            this.pageSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageSummary.Location = new System.Drawing.Point(0, 0);
            this.pageSummary.Size = new System.Drawing.Size(1280, 780);
            this.pageSummary.Name = "pageSummary";
            // 
            // pageStats
            // 
            this.pageStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageStats.Location = new System.Drawing.Point(0, 0);
            this.pageStats.Size = new System.Drawing.Size(1280, 780);
            this.pageStats.Name = "pageStats";
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(30, 34, 48);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1200, 740);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AeroBook - Flight Reservation Simulation";
            this.ClientSize = new System.Drawing.Size(1280, 780);
            this.Controls.Add(this.pageLogin);
            this.Controls.Add(this.pageHome);
            this.Controls.Add(this.pageBooking);
            this.Controls.Add(this.pagePassenger);
            this.Controls.Add(this.pagePayment);
            this.Controls.Add(this.pageSummary);
            this.Controls.Add(this.pageStats);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private WinFormsApp2.LoginPage pageLogin;
        private WinFormsApp2.HomePage pageHome;
        private WinFormsApp2.BookingPage pageBooking;
        private WinFormsApp2.PassengerPage pagePassenger;
        private WinFormsApp2.PaymentPage pagePayment;
        private WinFormsApp2.SummaryPage pageSummary;
        private WinFormsApp2.StatsPage pageStats;
    }
}
