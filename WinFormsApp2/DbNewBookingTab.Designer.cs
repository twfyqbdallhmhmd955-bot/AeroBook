namespace WinFormsApp2
{
    partial class DbNewBookingTab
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
            this.newCard = new WinFormsApp2.GlassPanel();
            this.newTable = new System.Windows.Forms.TableLayoutPanel();
            this.lblNewTitle = new System.Windows.Forms.Label();
            this.lblFlight = new System.Windows.Forms.Label();
            this.boxFlight = new WinFormsApp2.GlassPanel();
            this.cmbFlight = new System.Windows.Forms.ComboBox();
            this.lblNewDate = new System.Windows.Forms.Label();
            this.lblSeat = new System.Windows.Forms.Label();
            this.boxNewDate = new WinFormsApp2.GlassPanel();
            this.dtpNewDate = new System.Windows.Forms.DateTimePicker();
            this.boxSeat = new WinFormsApp2.GlassPanel();
            this.cmbSeat = new System.Windows.Forms.ComboBox();
            this.lblNFirst = new System.Windows.Forms.Label();
            this.lblNLast = new System.Windows.Forms.Label();
            this.boxNFirst = new WinFormsApp2.GlassPanel();
            this.txtNFirst = new System.Windows.Forms.TextBox();
            this.boxNLast = new WinFormsApp2.GlassPanel();
            this.txtNLast = new System.Windows.Forms.TextBox();
            this.lblNPassport = new System.Windows.Forms.Label();
            this.lblNPhone = new System.Windows.Forms.Label();
            this.boxNPassport = new WinFormsApp2.GlassPanel();
            this.txtNPassport = new System.Windows.Forms.TextBox();
            this.boxNPhone = new WinFormsApp2.GlassPanel();
            this.txtNPhone = new System.Windows.Forms.TextBox();
            this.lblNEmail = new System.Windows.Forms.Label();
            this.lblPay = new System.Windows.Forms.Label();
            this.boxNEmail = new WinFormsApp2.GlassPanel();
            this.txtNEmail = new System.Windows.Forms.TextBox();
            this.boxPay = new WinFormsApp2.GlassPanel();
            this.cmbPay = new System.Windows.Forms.ComboBox();
            this.lblDetail = new System.Windows.Forms.Label();
            this.boxDetail = new WinFormsApp2.GlassPanel();
            this.txtNDetail = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.btnSave = new WinFormsApp2.PillButton();
            this.btnClear = new WinFormsApp2.PillButton();
            this.lblNewStatus = new System.Windows.Forms.Label();
            this.newCard.SuspendLayout();
            this.newTable.SuspendLayout();
            this.boxFlight.SuspendLayout();
            this.boxNewDate.SuspendLayout();
            this.boxSeat.SuspendLayout();
            this.boxNFirst.SuspendLayout();
            this.boxNLast.SuspendLayout();
            this.boxNPassport.SuspendLayout();
            this.boxNPhone.SuspendLayout();
            this.boxNEmail.SuspendLayout();
            this.boxPay.SuspendLayout();
            this.boxDetail.SuspendLayout();
            this.SuspendLayout();
            // 
            // newCard
            // 
            this.newCard.Controls.Add(this.newTable);
            this.newCard.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.newCard.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.newCard.Fill = System.Drawing.Color.FromArgb(190, 14, 22, 46);
            this.newCard.Location = new System.Drawing.Point(192, 39);
            this.newCard.Padding = new System.Windows.Forms.Padding(36, 18, 36, 14);
            this.newCard.Radius = 30;
            this.newCard.Size = new System.Drawing.Size(760, 544);
            this.newCard.Name = "newCard";
            // 
            // newTable
            // 
            this.newTable.ColumnCount = 2;
            this.newTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.newTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.newTable.Controls.Add(this.lblNewTitle, 0, 0);
            this.newTable.Controls.Add(this.lblFlight, 0, 1);
            this.newTable.Controls.Add(this.boxFlight, 0, 2);
            this.newTable.Controls.Add(this.lblNewDate, 0, 3);
            this.newTable.Controls.Add(this.lblSeat, 1, 3);
            this.newTable.Controls.Add(this.boxNewDate, 0, 4);
            this.newTable.Controls.Add(this.boxSeat, 1, 4);
            this.newTable.Controls.Add(this.lblNFirst, 0, 5);
            this.newTable.Controls.Add(this.lblNLast, 1, 5);
            this.newTable.Controls.Add(this.boxNFirst, 0, 6);
            this.newTable.Controls.Add(this.boxNLast, 1, 6);
            this.newTable.Controls.Add(this.lblNPassport, 0, 7);
            this.newTable.Controls.Add(this.lblNPhone, 1, 7);
            this.newTable.Controls.Add(this.boxNPassport, 0, 8);
            this.newTable.Controls.Add(this.boxNPhone, 1, 8);
            this.newTable.Controls.Add(this.lblNEmail, 0, 9);
            this.newTable.Controls.Add(this.lblPay, 1, 9);
            this.newTable.Controls.Add(this.boxNEmail, 0, 10);
            this.newTable.Controls.Add(this.boxPay, 1, 10);
            this.newTable.Controls.Add(this.lblDetail, 0, 11);
            this.newTable.Controls.Add(this.boxDetail, 0, 12);
            this.newTable.Controls.Add(this.lblPrice, 1, 12);
            this.newTable.Controls.Add(this.btnSave, 0, 13);
            this.newTable.Controls.Add(this.btnClear, 1, 13);
            this.newTable.Controls.Add(this.lblNewStatus, 0, 14);
            this.newTable.RowCount = 15;
            this.newTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.newTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.newTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.newTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.newTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.newTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.newTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.newTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.newTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.newTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.newTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.newTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.newTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.newTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.newTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.newTable.SetColumnSpan(this.lblNewTitle, 2);
            this.newTable.SetColumnSpan(this.lblFlight, 2);
            this.newTable.SetColumnSpan(this.boxFlight, 2);
            this.newTable.SetColumnSpan(this.lblNewStatus, 2);
            this.newTable.BackColor = System.Drawing.Color.Transparent;
            this.newTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.newTable.Name = "newTable";
            // 
            // lblNewTitle
            // 
            this.lblNewTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblNewTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNewTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblNewTitle.ForeColor = System.Drawing.Color.White;
            this.lblNewTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblNewTitle.Text = "New booking  (saved with a transaction)";
            this.lblNewTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNewTitle.UseMnemonic = false;
            this.lblNewTitle.Name = "lblNewTitle";
            // 
            // lblFlight
            // 
            this.lblFlight.BackColor = System.Drawing.Color.Transparent;
            this.lblFlight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFlight.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFlight.ForeColor = System.Drawing.Color.White;
            this.lblFlight.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblFlight.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblFlight.Text = "Flight";
            this.lblFlight.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblFlight.Name = "lblFlight";
            // 
            // boxFlight
            // 
            this.boxFlight.Controls.Add(this.cmbFlight);
            this.boxFlight.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxFlight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxFlight.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxFlight.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.boxFlight.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
            this.boxFlight.Radius = 14;
            this.boxFlight.Name = "boxFlight";
            // 
            // cmbFlight
            // 
            this.cmbFlight.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.cmbFlight.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbFlight.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFlight.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFlight.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbFlight.ForeColor = System.Drawing.Color.White;
            this.cmbFlight.Name = "cmbFlight";
            // 
            // lblNewDate
            // 
            this.lblNewDate.BackColor = System.Drawing.Color.Transparent;
            this.lblNewDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNewDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNewDate.ForeColor = System.Drawing.Color.White;
            this.lblNewDate.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblNewDate.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblNewDate.Text = "Departure date";
            this.lblNewDate.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblNewDate.Name = "lblNewDate";
            // 
            // lblSeat
            // 
            this.lblSeat.BackColor = System.Drawing.Color.Transparent;
            this.lblSeat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSeat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSeat.ForeColor = System.Drawing.Color.White;
            this.lblSeat.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblSeat.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblSeat.Text = "Seat (free seats only)";
            this.lblSeat.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblSeat.Name = "lblSeat";
            // 
            // boxNewDate
            // 
            this.boxNewDate.Controls.Add(this.dtpNewDate);
            this.boxNewDate.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxNewDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxNewDate.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxNewDate.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.boxNewDate.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
            this.boxNewDate.Radius = 14;
            this.boxNewDate.Name = "boxNewDate";
            // 
            // dtpNewDate
            // 
            this.dtpNewDate.CustomFormat = "dd/MM/yyyy";
            this.dtpNewDate.Dock = System.Windows.Forms.DockStyle.Top;
            this.dtpNewDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpNewDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNewDate.Name = "dtpNewDate";
            // 
            // boxSeat
            // 
            this.boxSeat.Controls.Add(this.cmbSeat);
            this.boxSeat.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxSeat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxSeat.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxSeat.Margin = new System.Windows.Forms.Padding(8, 0, 0, 4);
            this.boxSeat.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
            this.boxSeat.Radius = 14;
            this.boxSeat.Name = "boxSeat";
            // 
            // cmbSeat
            // 
            this.cmbSeat.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.cmbSeat.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbSeat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSeat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSeat.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbSeat.ForeColor = System.Drawing.Color.White;
            this.cmbSeat.Name = "cmbSeat";
            // 
            // lblNFirst
            // 
            this.lblNFirst.BackColor = System.Drawing.Color.Transparent;
            this.lblNFirst.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNFirst.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNFirst.ForeColor = System.Drawing.Color.White;
            this.lblNFirst.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblNFirst.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblNFirst.Text = "First name";
            this.lblNFirst.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblNFirst.Name = "lblNFirst";
            // 
            // lblNLast
            // 
            this.lblNLast.BackColor = System.Drawing.Color.Transparent;
            this.lblNLast.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNLast.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNLast.ForeColor = System.Drawing.Color.White;
            this.lblNLast.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblNLast.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblNLast.Text = "Last name";
            this.lblNLast.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblNLast.Name = "lblNLast";
            // 
            // boxNFirst
            // 
            this.boxNFirst.Controls.Add(this.txtNFirst);
            this.boxNFirst.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxNFirst.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxNFirst.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxNFirst.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.boxNFirst.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
            this.boxNFirst.Radius = 14;
            this.boxNFirst.Name = "boxNFirst";
            // 
            // txtNFirst
            // 
            this.txtNFirst.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtNFirst.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNFirst.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtNFirst.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNFirst.ForeColor = System.Drawing.Color.White;
            this.txtNFirst.MaxLength = 30;
            this.txtNFirst.Name = "txtNFirst";
            // 
            // boxNLast
            // 
            this.boxNLast.Controls.Add(this.txtNLast);
            this.boxNLast.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxNLast.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxNLast.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxNLast.Margin = new System.Windows.Forms.Padding(8, 0, 0, 4);
            this.boxNLast.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
            this.boxNLast.Radius = 14;
            this.boxNLast.Name = "boxNLast";
            // 
            // txtNLast
            // 
            this.txtNLast.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtNLast.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNLast.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtNLast.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNLast.ForeColor = System.Drawing.Color.White;
            this.txtNLast.MaxLength = 30;
            this.txtNLast.Name = "txtNLast";
            // 
            // lblNPassport
            // 
            this.lblNPassport.BackColor = System.Drawing.Color.Transparent;
            this.lblNPassport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNPassport.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNPassport.ForeColor = System.Drawing.Color.White;
            this.lblNPassport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblNPassport.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblNPassport.Text = "Passport";
            this.lblNPassport.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblNPassport.Name = "lblNPassport";
            // 
            // lblNPhone
            // 
            this.lblNPhone.BackColor = System.Drawing.Color.Transparent;
            this.lblNPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNPhone.ForeColor = System.Drawing.Color.White;
            this.lblNPhone.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblNPhone.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblNPhone.Text = "Phone";
            this.lblNPhone.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblNPhone.Name = "lblNPhone";
            // 
            // boxNPassport
            // 
            this.boxNPassport.Controls.Add(this.txtNPassport);
            this.boxNPassport.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxNPassport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxNPassport.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxNPassport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.boxNPassport.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
            this.boxNPassport.Radius = 14;
            this.boxNPassport.Name = "boxNPassport";
            // 
            // txtNPassport
            // 
            this.txtNPassport.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtNPassport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNPassport.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtNPassport.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNPassport.ForeColor = System.Drawing.Color.White;
            this.txtNPassport.MaxLength = 9;
            this.txtNPassport.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNPassport.Name = "txtNPassport";
            // 
            // boxNPhone
            // 
            this.boxNPhone.Controls.Add(this.txtNPhone);
            this.boxNPhone.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxNPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxNPhone.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxNPhone.Margin = new System.Windows.Forms.Padding(8, 0, 0, 4);
            this.boxNPhone.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
            this.boxNPhone.Radius = 14;
            this.boxNPhone.Name = "boxNPhone";
            // 
            // txtNPhone
            // 
            this.txtNPhone.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtNPhone.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNPhone.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtNPhone.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNPhone.ForeColor = System.Drawing.Color.White;
            this.txtNPhone.MaxLength = 18;
            this.txtNPhone.Name = "txtNPhone";
            // 
            // lblNEmail
            // 
            this.lblNEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblNEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNEmail.ForeColor = System.Drawing.Color.White;
            this.lblNEmail.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblNEmail.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblNEmail.Text = "Email (optional)";
            this.lblNEmail.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblNEmail.Name = "lblNEmail";
            // 
            // lblPay
            // 
            this.lblPay.BackColor = System.Drawing.Color.Transparent;
            this.lblPay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPay.ForeColor = System.Drawing.Color.White;
            this.lblPay.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblPay.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblPay.Text = "Payment method";
            this.lblPay.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblPay.Name = "lblPay";
            // 
            // boxNEmail
            // 
            this.boxNEmail.Controls.Add(this.txtNEmail);
            this.boxNEmail.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxNEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxNEmail.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxNEmail.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.boxNEmail.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
            this.boxNEmail.Radius = 14;
            this.boxNEmail.Name = "boxNEmail";
            // 
            // txtNEmail
            // 
            this.txtNEmail.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtNEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNEmail.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtNEmail.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNEmail.ForeColor = System.Drawing.Color.White;
            this.txtNEmail.MaxLength = 60;
            this.txtNEmail.Name = "txtNEmail";
            // 
            // boxPay
            // 
            this.boxPay.Controls.Add(this.cmbPay);
            this.boxPay.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxPay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxPay.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxPay.Margin = new System.Windows.Forms.Padding(8, 0, 0, 4);
            this.boxPay.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
            this.boxPay.Radius = 14;
            this.boxPay.Name = "boxPay";
            // 
            // cmbPay
            // 
            this.cmbPay.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.cmbPay.Dock = System.Windows.Forms.DockStyle.Top;
            this.cmbPay.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPay.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbPay.ForeColor = System.Drawing.Color.White;
            this.cmbPay.Items.AddRange(new object[] {"Credit / Debit card", "Mobile wallet", "Cash at airport"});
            this.cmbPay.Name = "cmbPay";
            // 
            // lblDetail
            // 
            this.lblDetail.BackColor = System.Drawing.Color.Transparent;
            this.lblDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDetail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDetail.ForeColor = System.Drawing.Color.White;
            this.lblDetail.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblDetail.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblDetail.Text = "Payment detail";
            this.lblDetail.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblDetail.Name = "lblDetail";
            // 
            // boxDetail
            // 
            this.boxDetail.Controls.Add(this.txtNDetail);
            this.boxDetail.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxDetail.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxDetail.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.boxDetail.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
            this.boxDetail.Radius = 14;
            this.boxDetail.Name = "boxDetail";
            // 
            // txtNDetail
            // 
            this.txtNDetail.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtNDetail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNDetail.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtNDetail.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNDetail.ForeColor = System.Drawing.Color.White;
            this.txtNDetail.MaxLength = 18;
            this.txtNDetail.Name = "txtNDetail";
            // 
            // lblPrice
            // 
            this.lblPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblPrice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(41, 171, 255);
            this.lblPrice.Margin = new System.Windows.Forms.Padding(8, 0, 0, 4);
            this.lblPrice.Text = "Price: -";
            this.lblPrice.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblPrice.UseMnemonic = false;
            this.lblPrice.Name = "lblPrice";
            // 
            // btnSave
            // 
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSave.Fill = System.Drawing.Color.FromArgb(46, 160, 90);
            this.btnSave.Glyph = "\u2713";
            this.btnSave.IconBack = System.Drawing.Color.White;
            this.btnSave.IconFore = System.Drawing.Color.FromArgb(46, 160, 90);
            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 4, 6, 4);
            this.btnSave.Text = "Save booking";
            this.btnSave.TextColor = System.Drawing.Color.White;
            this.btnSave.Name = "btnSave";
            // 
            // btnClear
            // 
            this.btnClear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClear.Fill = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.btnClear.Margin = new System.Windows.Forms.Padding(6, 4, 0, 4);
            this.btnClear.ShowIcon = false;
            this.btnClear.Text = "Clear";
            this.btnClear.TextColor = System.Drawing.Color.White;
            this.btnClear.Name = "btnClear";
            // 
            // lblNewStatus
            // 
            this.lblNewStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblNewStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNewStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNewStatus.ForeColor = System.Drawing.Color.FromArgb(255, 138, 128);
            this.lblNewStatus.Margin = new System.Windows.Forms.Padding(0);
            this.lblNewStatus.Text = "";
            this.lblNewStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNewStatus.UseMnemonic = false;
            this.lblNewStatus.Name = "lblNewStatus";
            // 
            // DbNewBookingTab
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Controls.Add(this.newCard);
            this.Name = "DbNewBookingTab";
            this.Size = new System.Drawing.Size(1144, 622);
            this.newCard.ResumeLayout(false);
            this.newTable.ResumeLayout(false);
            this.boxFlight.ResumeLayout(false);
            this.boxNewDate.ResumeLayout(false);
            this.boxSeat.ResumeLayout(false);
            this.boxNFirst.ResumeLayout(false);
            this.boxNLast.ResumeLayout(false);
            this.boxNPassport.ResumeLayout(false);
            this.boxNPhone.ResumeLayout(false);
            this.boxNEmail.ResumeLayout(false);
            this.boxPay.ResumeLayout(false);
            this.boxDetail.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal WinFormsApp2.GlassPanel newCard;
        internal System.Windows.Forms.TableLayoutPanel newTable;
        internal System.Windows.Forms.Label lblNewTitle;
        internal System.Windows.Forms.Label lblFlight;
        internal WinFormsApp2.GlassPanel boxFlight;
        internal System.Windows.Forms.ComboBox cmbFlight;
        internal System.Windows.Forms.Label lblNewDate;
        internal System.Windows.Forms.Label lblSeat;
        internal WinFormsApp2.GlassPanel boxNewDate;
        internal System.Windows.Forms.DateTimePicker dtpNewDate;
        internal WinFormsApp2.GlassPanel boxSeat;
        internal System.Windows.Forms.ComboBox cmbSeat;
        internal System.Windows.Forms.Label lblNFirst;
        internal System.Windows.Forms.Label lblNLast;
        internal WinFormsApp2.GlassPanel boxNFirst;
        internal System.Windows.Forms.TextBox txtNFirst;
        internal WinFormsApp2.GlassPanel boxNLast;
        internal System.Windows.Forms.TextBox txtNLast;
        internal System.Windows.Forms.Label lblNPassport;
        internal System.Windows.Forms.Label lblNPhone;
        internal WinFormsApp2.GlassPanel boxNPassport;
        internal System.Windows.Forms.TextBox txtNPassport;
        internal WinFormsApp2.GlassPanel boxNPhone;
        internal System.Windows.Forms.TextBox txtNPhone;
        internal System.Windows.Forms.Label lblNEmail;
        internal System.Windows.Forms.Label lblPay;
        internal WinFormsApp2.GlassPanel boxNEmail;
        internal System.Windows.Forms.TextBox txtNEmail;
        internal WinFormsApp2.GlassPanel boxPay;
        internal System.Windows.Forms.ComboBox cmbPay;
        internal System.Windows.Forms.Label lblDetail;
        internal WinFormsApp2.GlassPanel boxDetail;
        internal System.Windows.Forms.TextBox txtNDetail;
        internal System.Windows.Forms.Label lblPrice;
        internal WinFormsApp2.PillButton btnSave;
        internal WinFormsApp2.PillButton btnClear;
        internal System.Windows.Forms.Label lblNewStatus;
    }
}
