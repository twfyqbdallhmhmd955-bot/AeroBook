namespace WinFormsApp2
{
    partial class TopBar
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel = new WinFormsApp2.GlassPanel();
            this.btnBack = new WinFormsApp2.PillButton();
            this.btnLogout = new WinFormsApp2.PillButton();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel
            // 
            this.panel.Controls.Add(this.btnBack);
            this.panel.Controls.Add(this.btnLogout);
            this.panel.Controls.Add(this.lblLogo);
            this.panel.Controls.Add(this.lblTitle);
            this.panel.Border = System.Drawing.Color.FromArgb(50, 255, 255, 255);
            this.panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel.Fill = System.Drawing.Color.FromArgb(60, 255, 255, 255);
            this.panel.Location = new System.Drawing.Point(0, 0);
            this.panel.Radius = 34;
            this.panel.Size = new System.Drawing.Size(1200, 68);
            this.panel.Name = "panel";
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnBack.Glyph = "\u2190";
            this.btnBack.Location = new System.Drawing.Point(1058, 11);
            this.btnBack.Size = new System.Drawing.Size(130, 46);
            this.btnBack.Text = "Back";
            this.btnBack.Name = "btnBack";
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnLogout.Fill = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.btnLogout.Location = new System.Drawing.Point(938, 11);
            this.btnLogout.ShowIcon = false;
            this.btnLogout.Size = new System.Drawing.Size(110, 46);
            this.btnLogout.Text = "Logout";
            this.btnLogout.TextColor = System.Drawing.Color.White;
            this.btnLogout.Name = "btnLogout";
            // 
            // lblLogo
            // 
            this.lblLogo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblLogo.BackColor = System.Drawing.Color.Transparent;
            this.lblLogo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI Symbol", 16F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(26, 0);
            this.lblLogo.Size = new System.Drawing.Size(220, 68);
            this.lblLogo.Text = "\u2708  AeroBook";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLogo.Name = "lblLogo";
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Text = "Title";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Name = "lblTitle";
            // 
            // TopBar
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Controls.Add(this.panel);
            this.Name = "TopBar";
            this.Size = new System.Drawing.Size(1200, 68);
            this.panel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal WinFormsApp2.GlassPanel panel;
        internal WinFormsApp2.PillButton btnBack;
        internal WinFormsApp2.PillButton btnLogout;
        internal System.Windows.Forms.Label lblLogo;
        internal System.Windows.Forms.Label lblTitle;
    }
}
