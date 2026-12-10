namespace WinFormsApp2
{
    partial class PassengerPage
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
            this.topBar = new WinFormsApp2.TopBar();
            this.passCard = new WinFormsApp2.GlassPanel();
            this.passTable = new System.Windows.Forms.TableLayoutPanel();
            this.lblPassTitle = new System.Windows.Forms.Label();
            this.lblPassFlight = new System.Windows.Forms.Label();
            this.lblFirst = new System.Windows.Forms.Label();
            this.lblLast = new System.Windows.Forms.Label();
            this.boxFirst = new WinFormsApp2.GlassPanel();
            this.txtFirst = new System.Windows.Forms.TextBox();
            this.boxLast = new WinFormsApp2.GlassPanel();
            this.txtLast = new System.Windows.Forms.TextBox();
            this.lblPassport = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.boxPassport = new WinFormsApp2.GlassPanel();
            this.txtPassport = new System.Windows.Forms.TextBox();
            this.boxPhone = new WinFormsApp2.GlassPanel();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPassEmail = new System.Windows.Forms.Label();
            this.boxPassEmail = new WinFormsApp2.GlassPanel();
            this.txtPassEmail = new System.Windows.Forms.TextBox();
            this.lblPassError = new System.Windows.Forms.Label();
            this.btnNext = new WinFormsApp2.PillButton();
            this.passCard.SuspendLayout();
            this.passTable.SuspendLayout();
            this.boxFirst.SuspendLayout();
            this.boxLast.SuspendLayout();
            this.boxPassport.SuspendLayout();
            this.boxPhone.SuspendLayout();
            this.boxPassEmail.SuspendLayout();
            this.SuspendLayout();
            // 
            // topBar
            // 
            this.topBar.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.topBar.BackColor = System.Drawing.Color.Transparent;
            this.topBar.BackGlyph = "\u2190";
            this.topBar.BackText = "Back";
            this.topBar.Location = new System.Drawing.Point(40, 28);
            this.topBar.Size = new System.Drawing.Size(1200, 68);
            this.topBar.Title = "Step 1 of 3  \u00B7  Passenger details";
            this.topBar.Name = "topBar";
            // 
            // passCard
            // 
            this.passCard.Controls.Add(this.passTable);
            this.passCard.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.passCard.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.passCard.Fill = System.Drawing.Color.FromArgb(190, 14, 22, 46);
            this.passCard.Location = new System.Drawing.Point(360, 216);
            this.passCard.Padding = new System.Windows.Forms.Padding(36, 24, 36, 22);
            this.passCard.Radius = 32;
            this.passCard.Size = new System.Drawing.Size(560, 452);
            this.passCard.Name = "passCard";
            // 
            // passTable
            // 
            this.passTable.ColumnCount = 2;
            this.passTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.passTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.passTable.Controls.Add(this.lblPassTitle, 0, 0);
            this.passTable.Controls.Add(this.lblPassFlight, 0, 1);
            this.passTable.Controls.Add(this.lblFirst, 0, 2);
            this.passTable.Controls.Add(this.lblLast, 1, 2);
            this.passTable.Controls.Add(this.boxFirst, 0, 3);
            this.passTable.Controls.Add(this.boxLast, 1, 3);
            this.passTable.Controls.Add(this.lblPassport, 0, 4);
            this.passTable.Controls.Add(this.lblPhone, 1, 4);
            this.passTable.Controls.Add(this.boxPassport, 0, 5);
            this.passTable.Controls.Add(this.boxPhone, 1, 5);
            this.passTable.Controls.Add(this.lblPassEmail, 0, 6);
            this.passTable.Controls.Add(this.boxPassEmail, 0, 7);
            this.passTable.Controls.Add(this.lblPassError, 0, 8);
            this.passTable.Controls.Add(this.btnNext, 0, 9);
            this.passTable.RowCount = 10;
            this.passTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.passTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.passTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.passTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.passTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.passTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.passTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.passTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.passTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.passTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.passTable.SetColumnSpan(this.lblPassTitle, 2);
            this.passTable.SetColumnSpan(this.lblPassFlight, 2);
            this.passTable.SetColumnSpan(this.lblPassEmail, 2);
            this.passTable.SetColumnSpan(this.boxPassEmail, 2);
            this.passTable.SetColumnSpan(this.lblPassError, 2);
            this.passTable.SetColumnSpan(this.btnNext, 2);
            this.passTable.BackColor = System.Drawing.Color.Transparent;
            this.passTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.passTable.Name = "passTable";
            // 
            // lblPassTitle
            // 
            this.lblPassTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPassTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPassTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblPassTitle.ForeColor = System.Drawing.Color.White;
            this.lblPassTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblPassTitle.Text = "Passenger details";
            this.lblPassTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPassTitle.Name = "lblPassTitle";
            // 
            // lblPassFlight
            // 
            this.lblPassFlight.BackColor = System.Drawing.Color.Transparent;
            this.lblPassFlight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPassFlight.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPassFlight.ForeColor = System.Drawing.Color.FromArgb(190, 205, 230);
            this.lblPassFlight.Margin = new System.Windows.Forms.Padding(0);
            this.lblPassFlight.Text = "";
            this.lblPassFlight.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblPassFlight.UseMnemonic = false;
            this.lblPassFlight.Name = "lblPassFlight";
            // 
            // lblFirst
            // 
            this.lblFirst.BackColor = System.Drawing.Color.Transparent;
            this.lblFirst.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFirst.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblFirst.ForeColor = System.Drawing.Color.White;
            this.lblFirst.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblFirst.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblFirst.Text = "First name";
            this.lblFirst.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblFirst.Name = "lblFirst";
            // 
            // lblLast
            // 
            this.lblLast.BackColor = System.Drawing.Color.Transparent;
            this.lblLast.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLast.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblLast.ForeColor = System.Drawing.Color.White;
            this.lblLast.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblLast.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblLast.Text = "Last name";
            this.lblLast.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblLast.Name = "lblLast";
            // 
            // boxFirst
            // 
            this.boxFirst.Controls.Add(this.txtFirst);
            this.boxFirst.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxFirst.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxFirst.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxFirst.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.boxFirst.Padding = new System.Windows.Forms.Padding(14, 14, 14, 0);
            this.boxFirst.Radius = 14;
            this.boxFirst.Name = "boxFirst";
            // 
            // txtFirst
            // 
            this.txtFirst.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtFirst.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFirst.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtFirst.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtFirst.ForeColor = System.Drawing.Color.White;
            this.txtFirst.MaxLength = 30;
            this.txtFirst.Name = "txtFirst";
            // 
            // boxLast
            // 
            this.boxLast.Controls.Add(this.txtLast);
            this.boxLast.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxLast.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxLast.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxLast.Margin = new System.Windows.Forms.Padding(8, 0, 0, 4);
            this.boxLast.Padding = new System.Windows.Forms.Padding(14, 14, 14, 0);
            this.boxLast.Radius = 14;
            this.boxLast.Name = "boxLast";
            // 
            // txtLast
            // 
            this.txtLast.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtLast.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLast.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtLast.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtLast.ForeColor = System.Drawing.Color.White;
            this.txtLast.MaxLength = 30;
            this.txtLast.Name = "txtLast";
            // 
            // lblPassport
            // 
            this.lblPassport.BackColor = System.Drawing.Color.Transparent;
            this.lblPassport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPassport.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblPassport.ForeColor = System.Drawing.Color.White;
            this.lblPassport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblPassport.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblPassport.Text = "Passport number";
            this.lblPassport.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblPassport.Name = "lblPassport";
            // 
            // lblPhone
            // 
            this.lblPhone.BackColor = System.Drawing.Color.Transparent;
            this.lblPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblPhone.ForeColor = System.Drawing.Color.White;
            this.lblPhone.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblPhone.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblPhone.Text = "Phone number";
            this.lblPhone.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblPhone.Name = "lblPhone";
            // 
            // boxPassport
            // 
            this.boxPassport.Controls.Add(this.txtPassport);
            this.boxPassport.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxPassport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxPassport.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxPassport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.boxPassport.Padding = new System.Windows.Forms.Padding(14, 14, 14, 0);
            this.boxPassport.Radius = 14;
            this.boxPassport.Name = "boxPassport";
            // 
            // txtPassport
            // 
            this.txtPassport.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtPassport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassport.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtPassport.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassport.ForeColor = System.Drawing.Color.White;
            this.txtPassport.MaxLength = 9;
            this.txtPassport.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPassport.Name = "txtPassport";
            // 
            // boxPhone
            // 
            this.boxPhone.Controls.Add(this.txtPhone);
            this.boxPhone.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxPhone.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxPhone.Margin = new System.Windows.Forms.Padding(8, 0, 0, 4);
            this.boxPhone.Padding = new System.Windows.Forms.Padding(14, 14, 14, 0);
            this.boxPhone.Radius = 14;
            this.boxPhone.Name = "boxPhone";
            // 
            // txtPhone
            // 
            this.txtPhone.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPhone.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPhone.ForeColor = System.Drawing.Color.White;
            this.txtPhone.MaxLength = 18;
            this.txtPhone.Name = "txtPhone";
            // 
            // lblPassEmail
            // 
            this.lblPassEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblPassEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPassEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblPassEmail.ForeColor = System.Drawing.Color.White;
            this.lblPassEmail.Margin = new System.Windows.Forms.Padding(0);
            this.lblPassEmail.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblPassEmail.Text = "Email (optional)";
            this.lblPassEmail.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblPassEmail.Name = "lblPassEmail";
            // 
            // boxPassEmail
            // 
            this.boxPassEmail.Controls.Add(this.txtPassEmail);
            this.boxPassEmail.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxPassEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxPassEmail.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxPassEmail.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.boxPassEmail.Padding = new System.Windows.Forms.Padding(14, 14, 14, 0);
            this.boxPassEmail.Radius = 14;
            this.boxPassEmail.Name = "boxPassEmail";
            // 
            // txtPassEmail
            // 
            this.txtPassEmail.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtPassEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassEmail.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtPassEmail.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassEmail.ForeColor = System.Drawing.Color.White;
            this.txtPassEmail.MaxLength = 60;
            this.txtPassEmail.Name = "txtPassEmail";
            // 
            // lblPassError
            // 
            this.lblPassError.BackColor = System.Drawing.Color.Transparent;
            this.lblPassError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPassError.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPassError.ForeColor = System.Drawing.Color.FromArgb(255, 138, 128);
            this.lblPassError.Margin = new System.Windows.Forms.Padding(0);
            this.lblPassError.Text = "";
            this.lblPassError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPassError.Name = "lblPassError";
            // 
            // btnNext
            // 
            this.btnNext.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNext.Fill = System.Drawing.Color.FromArgb(41, 171, 255);
            this.btnNext.Glyph = "\u2192";
            this.btnNext.IconBack = System.Drawing.Color.White;
            this.btnNext.IconFore = System.Drawing.Color.Black;
            this.btnNext.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.btnNext.Text = "Continue to payment";
            this.btnNext.TextColor = System.Drawing.Color.FromArgb(10, 20, 40);
            this.btnNext.Name = "btnNext";
            // 
            // PassengerPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(30, 34, 48);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.OverlayStrength = 1.4F;
            this.Controls.Add(this.topBar);
            this.Controls.Add(this.passCard);
            this.Name = "PassengerPage";
            this.Size = new System.Drawing.Size(1280, 780);
            this.passCard.ResumeLayout(false);
            this.passTable.ResumeLayout(false);
            this.boxFirst.ResumeLayout(false);
            this.boxLast.ResumeLayout(false);
            this.boxPassport.ResumeLayout(false);
            this.boxPhone.ResumeLayout(false);
            this.boxPassEmail.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal WinFormsApp2.TopBar topBar;
        internal WinFormsApp2.GlassPanel passCard;
        internal System.Windows.Forms.TableLayoutPanel passTable;
        internal System.Windows.Forms.Label lblPassTitle;
        internal System.Windows.Forms.Label lblPassFlight;
        internal System.Windows.Forms.Label lblFirst;
        internal System.Windows.Forms.Label lblLast;
        internal WinFormsApp2.GlassPanel boxFirst;
        internal System.Windows.Forms.TextBox txtFirst;
        internal WinFormsApp2.GlassPanel boxLast;
        internal System.Windows.Forms.TextBox txtLast;
        internal System.Windows.Forms.Label lblPassport;
        internal System.Windows.Forms.Label lblPhone;
        internal WinFormsApp2.GlassPanel boxPassport;
        internal System.Windows.Forms.TextBox txtPassport;
        internal WinFormsApp2.GlassPanel boxPhone;
        internal System.Windows.Forms.TextBox txtPhone;
        internal System.Windows.Forms.Label lblPassEmail;
        internal WinFormsApp2.GlassPanel boxPassEmail;
        internal System.Windows.Forms.TextBox txtPassEmail;
        internal System.Windows.Forms.Label lblPassError;
        internal WinFormsApp2.PillButton btnNext;
    }
}
