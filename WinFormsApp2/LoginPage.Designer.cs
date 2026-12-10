namespace WinFormsApp2
{
    partial class LoginPage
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
            this.loginCard = new WinFormsApp2.GlassPanel();
            this.loginTable = new System.Windows.Forms.TableLayoutPanel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblLoginTitle = new System.Windows.Forms.Label();
            this.lblLoginSub = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.boxUser = new WinFormsApp2.GlassPanel();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.boxPass = new WinFormsApp2.GlassPanel();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.boxConfirm = new WinFormsApp2.GlassPanel();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.chkShow = new System.Windows.Forms.CheckBox();
            this.lblLoginError = new System.Windows.Forms.Label();
            this.btnLogin = new WinFormsApp2.PillButton();
            this.lblSwitch = new System.Windows.Forms.Label();
            this.lblDemo = new System.Windows.Forms.Label();
            this.loginCard.SuspendLayout();
            this.loginTable.SuspendLayout();
            this.boxUser.SuspendLayout();
            this.boxPass.SuspendLayout();
            this.boxConfirm.SuspendLayout();
            this.SuspendLayout();
            // 
            // loginCard
            // 
            this.loginCard.Controls.Add(this.loginTable);
            this.loginCard.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loginCard.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.loginCard.Fill = System.Drawing.Color.FromArgb(190, 14, 22, 46);
            this.loginCard.Location = new System.Drawing.Point(420, 134);
            this.loginCard.Padding = new System.Windows.Forms.Padding(36, 26, 36, 22);
            this.loginCard.Radius = 32;
            this.loginCard.Size = new System.Drawing.Size(440, 512);
            this.loginCard.Name = "loginCard";
            // 
            // loginTable
            // 
            this.loginTable.ColumnCount = 1;
            this.loginTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.loginTable.Controls.Add(this.lblLogo, 0, 0);
            this.loginTable.Controls.Add(this.lblLoginTitle, 0, 1);
            this.loginTable.Controls.Add(this.lblLoginSub, 0, 2);
            this.loginTable.Controls.Add(this.lblUser, 0, 3);
            this.loginTable.Controls.Add(this.boxUser, 0, 4);
            this.loginTable.Controls.Add(this.lblPass, 0, 5);
            this.loginTable.Controls.Add(this.boxPass, 0, 6);
            this.loginTable.Controls.Add(this.lblConfirm, 0, 7);
            this.loginTable.Controls.Add(this.boxConfirm, 0, 8);
            this.loginTable.Controls.Add(this.chkShow, 0, 9);
            this.loginTable.Controls.Add(this.lblLoginError, 0, 10);
            this.loginTable.Controls.Add(this.btnLogin, 0, 11);
            this.loginTable.Controls.Add(this.lblSwitch, 0, 12);
            this.loginTable.Controls.Add(this.lblDemo, 0, 13);
            this.loginTable.RowCount = 14;
            this.loginTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.loginTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.loginTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.loginTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.loginTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.loginTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.loginTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.loginTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 0F));
            this.loginTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 0F));
            this.loginTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.loginTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.loginTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.loginTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.loginTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.loginTable.BackColor = System.Drawing.Color.Transparent;
            this.loginTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loginTable.Name = "loginTable";
            // 
            // lblLogo
            // 
            this.lblLogo.BackColor = System.Drawing.Color.Transparent;
            this.lblLogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI Symbol", 18F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Margin = new System.Windows.Forms.Padding(0);
            this.lblLogo.Text = "\u2708  AeroBook";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLogo.Name = "lblLogo";
            // 
            // lblLoginTitle
            // 
            this.lblLoginTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblLoginTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoginTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblLoginTitle.ForeColor = System.Drawing.Color.White;
            this.lblLoginTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblLoginTitle.Text = "Welcome back";
            this.lblLoginTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLoginTitle.Name = "lblLoginTitle";
            // 
            // lblLoginSub
            // 
            this.lblLoginSub.BackColor = System.Drawing.Color.Transparent;
            this.lblLoginSub.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoginSub.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLoginSub.ForeColor = System.Drawing.Color.FromArgb(190, 205, 230);
            this.lblLoginSub.Margin = new System.Windows.Forms.Padding(0);
            this.lblLoginSub.Text = "Sign in to book your next flight";
            this.lblLoginSub.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblLoginSub.Name = "lblLoginSub";
            // 
            // lblUser
            // 
            this.lblUser.BackColor = System.Drawing.Color.Transparent;
            this.lblUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblUser.ForeColor = System.Drawing.Color.White;
            this.lblUser.Margin = new System.Windows.Forms.Padding(0);
            this.lblUser.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblUser.Text = "Username";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblUser.Name = "lblUser";
            // 
            // boxUser
            // 
            this.boxUser.Controls.Add(this.txtUser);
            this.boxUser.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxUser.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxUser.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.boxUser.Padding = new System.Windows.Forms.Padding(14, 14, 14, 0);
            this.boxUser.Radius = 14;
            this.boxUser.Name = "boxUser";
            // 
            // txtUser
            // 
            this.txtUser.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtUser.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUser.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtUser.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtUser.ForeColor = System.Drawing.Color.White;
            this.txtUser.Name = "txtUser";
            // 
            // lblPass
            // 
            this.lblPass.BackColor = System.Drawing.Color.Transparent;
            this.lblPass.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPass.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblPass.ForeColor = System.Drawing.Color.White;
            this.lblPass.Margin = new System.Windows.Forms.Padding(0);
            this.lblPass.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblPass.Text = "Password";
            this.lblPass.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblPass.Name = "lblPass";
            // 
            // boxPass
            // 
            this.boxPass.Controls.Add(this.txtPass);
            this.boxPass.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxPass.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxPass.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxPass.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.boxPass.Padding = new System.Windows.Forms.Padding(14, 14, 14, 0);
            this.boxPass.Radius = 14;
            this.boxPass.Name = "boxPass";
            // 
            // txtPass
            // 
            this.txtPass.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtPass.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPass.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtPass.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPass.ForeColor = System.Drawing.Color.White;
            this.txtPass.UseSystemPasswordChar = true;
            this.txtPass.Name = "txtPass";
            // 
            // lblConfirm
            // 
            this.lblConfirm.BackColor = System.Drawing.Color.Transparent;
            this.lblConfirm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConfirm.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblConfirm.ForeColor = System.Drawing.Color.White;
            this.lblConfirm.Margin = new System.Windows.Forms.Padding(0);
            this.lblConfirm.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblConfirm.Text = "Confirm password";
            this.lblConfirm.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblConfirm.Visible = false;
            this.lblConfirm.Name = "lblConfirm";
            // 
            // boxConfirm
            // 
            this.boxConfirm.Controls.Add(this.txtConfirm);
            this.boxConfirm.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxConfirm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxConfirm.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxConfirm.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.boxConfirm.Padding = new System.Windows.Forms.Padding(14, 14, 14, 0);
            this.boxConfirm.Radius = 14;
            this.boxConfirm.Visible = false;
            this.boxConfirm.Name = "boxConfirm";
            // 
            // txtConfirm
            // 
            this.txtConfirm.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtConfirm.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtConfirm.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtConfirm.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtConfirm.ForeColor = System.Drawing.Color.White;
            this.txtConfirm.UseSystemPasswordChar = true;
            this.txtConfirm.Name = "txtConfirm";
            // 
            // chkShow
            // 
            this.chkShow.BackColor = System.Drawing.Color.Transparent;
            this.chkShow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkShow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkShow.ForeColor = System.Drawing.Color.White;
            this.chkShow.Margin = new System.Windows.Forms.Padding(0);
            this.chkShow.Text = "Show password";
            this.chkShow.Name = "chkShow";
            // 
            // lblLoginError
            // 
            this.lblLoginError.BackColor = System.Drawing.Color.Transparent;
            this.lblLoginError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoginError.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLoginError.ForeColor = System.Drawing.Color.FromArgb(255, 138, 128);
            this.lblLoginError.Margin = new System.Windows.Forms.Padding(0);
            this.lblLoginError.Text = "";
            this.lblLoginError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLoginError.Name = "lblLoginError";
            // 
            // btnLogin
            // 
            this.btnLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLogin.Fill = System.Drawing.Color.FromArgb(41, 171, 255);
            this.btnLogin.Glyph = "\u2192";
            this.btnLogin.IconBack = System.Drawing.Color.White;
            this.btnLogin.IconFore = System.Drawing.Color.Black;
            this.btnLogin.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.btnLogin.Text = "Login";
            this.btnLogin.TextColor = System.Drawing.Color.FromArgb(10, 20, 40);
            this.btnLogin.Name = "btnLogin";
            // 
            // lblSwitch
            // 
            this.lblSwitch.BackColor = System.Drawing.Color.Transparent;
            this.lblSwitch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSwitch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSwitch.ForeColor = System.Drawing.Color.FromArgb(41, 171, 255);
            this.lblSwitch.Margin = new System.Windows.Forms.Padding(0);
            this.lblSwitch.Text = "Don't have an account? Sign up";
            this.lblSwitch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSwitch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblSwitch.Name = "lblSwitch";
            // 
            // lblDemo
            // 
            this.lblDemo.BackColor = System.Drawing.Color.Transparent;
            this.lblDemo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDemo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDemo.ForeColor = System.Drawing.Color.FromArgb(150, 165, 195);
            this.lblDemo.Margin = new System.Windows.Forms.Padding(0);
            this.lblDemo.Text = "Demo account:  admin / 1234";
            this.lblDemo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDemo.Name = "lblDemo";
            // 
            // LoginPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(30, 34, 48);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.OverlayStrength = 1.3F;
            this.Controls.Add(this.loginCard);
            this.Name = "LoginPage";
            this.Size = new System.Drawing.Size(1280, 780);
            this.loginCard.ResumeLayout(false);
            this.loginTable.ResumeLayout(false);
            this.boxUser.ResumeLayout(false);
            this.boxPass.ResumeLayout(false);
            this.boxConfirm.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal WinFormsApp2.GlassPanel loginCard;
        internal System.Windows.Forms.TableLayoutPanel loginTable;
        internal System.Windows.Forms.Label lblLogo;
        internal System.Windows.Forms.Label lblLoginTitle;
        internal System.Windows.Forms.Label lblLoginSub;
        internal System.Windows.Forms.Label lblUser;
        internal WinFormsApp2.GlassPanel boxUser;
        internal System.Windows.Forms.TextBox txtUser;
        internal System.Windows.Forms.Label lblPass;
        internal WinFormsApp2.GlassPanel boxPass;
        internal System.Windows.Forms.TextBox txtPass;
        internal System.Windows.Forms.Label lblConfirm;
        internal WinFormsApp2.GlassPanel boxConfirm;
        internal System.Windows.Forms.TextBox txtConfirm;
        internal System.Windows.Forms.CheckBox chkShow;
        internal System.Windows.Forms.Label lblLoginError;
        internal WinFormsApp2.PillButton btnLogin;
        internal System.Windows.Forms.Label lblSwitch;
        internal System.Windows.Forms.Label lblDemo;
    }
}
