namespace WinFormsApp2
{
    partial class SummaryPage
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
            this.sumCard = new WinFormsApp2.GlassPanel();
            this.sumTable = new System.Windows.Forms.TableLayoutPanel();
            this.lblSumHeader = new System.Windows.Forms.Label();
            this.lblSumRoute = new System.Windows.Forms.Label();
            this.lblSumRefCap = new System.Windows.Forms.Label();
            this.lblSumRef = new System.Windows.Forms.Label();
            this.lblSumPassengerCap = new System.Windows.Forms.Label();
            this.lblSumPassenger = new System.Windows.Forms.Label();
            this.lblSumPassportCap = new System.Windows.Forms.Label();
            this.lblSumPassport = new System.Windows.Forms.Label();
            this.lblSumPhoneCap = new System.Windows.Forms.Label();
            this.lblSumPhone = new System.Windows.Forms.Label();
            this.lblSumEmailCap = new System.Windows.Forms.Label();
            this.lblSumEmail = new System.Windows.Forms.Label();
            this.lblSumFlightCap = new System.Windows.Forms.Label();
            this.lblSumFlight = new System.Windows.Forms.Label();
            this.lblSumDateCap = new System.Windows.Forms.Label();
            this.lblSumDate = new System.Windows.Forms.Label();
            this.lblSumTimeCap = new System.Windows.Forms.Label();
            this.lblSumTime = new System.Windows.Forms.Label();
            this.lblSumSeatCap = new System.Windows.Forms.Label();
            this.lblSumSeat = new System.Windows.Forms.Label();
            this.lblSumPaymentCap = new System.Windows.Forms.Label();
            this.lblSumPayment = new System.Windows.Forms.Label();
            this.lblSumTotalCap = new System.Windows.Forms.Label();
            this.lblSumTotal = new System.Windows.Forms.Label();
            this.btnAnother = new WinFormsApp2.PillButton();
            this.sumCard.SuspendLayout();
            this.sumTable.SuspendLayout();
            this.SuspendLayout();
            // 
            // topBar
            // 
            this.topBar.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.topBar.BackColor = System.Drawing.Color.Transparent;
            this.topBar.BackGlyph = "\u2302";
            this.topBar.BackText = "Home";
            this.topBar.Location = new System.Drawing.Point(40, 28);
            this.topBar.Size = new System.Drawing.Size(1200, 68);
            this.topBar.Title = "Step 3 of 3  \u00B7  Booking summary";
            this.topBar.Name = "topBar";
            // 
            // sumCard
            // 
            this.sumCard.Controls.Add(this.sumTable);
            this.sumCard.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.sumCard.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.sumCard.Fill = System.Drawing.Color.FromArgb(190, 14, 22, 46);
            this.sumCard.Location = new System.Drawing.Point(360, 186);
            this.sumCard.Padding = new System.Windows.Forms.Padding(36, 22, 36, 22);
            this.sumCard.Radius = 32;
            this.sumCard.Size = new System.Drawing.Size(560, 512);
            this.sumCard.Name = "sumCard";
            // 
            // sumTable
            // 
            this.sumTable.ColumnCount = 2;
            this.sumTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.sumTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.sumTable.Controls.Add(this.lblSumHeader, 0, 0);
            this.sumTable.Controls.Add(this.lblSumRoute, 0, 1);
            this.sumTable.Controls.Add(this.lblSumRefCap, 0, 3);
            this.sumTable.Controls.Add(this.lblSumRef, 1, 3);
            this.sumTable.Controls.Add(this.lblSumPassengerCap, 0, 4);
            this.sumTable.Controls.Add(this.lblSumPassenger, 1, 4);
            this.sumTable.Controls.Add(this.lblSumPassportCap, 0, 5);
            this.sumTable.Controls.Add(this.lblSumPassport, 1, 5);
            this.sumTable.Controls.Add(this.lblSumPhoneCap, 0, 6);
            this.sumTable.Controls.Add(this.lblSumPhone, 1, 6);
            this.sumTable.Controls.Add(this.lblSumEmailCap, 0, 7);
            this.sumTable.Controls.Add(this.lblSumEmail, 1, 7);
            this.sumTable.Controls.Add(this.lblSumFlightCap, 0, 8);
            this.sumTable.Controls.Add(this.lblSumFlight, 1, 8);
            this.sumTable.Controls.Add(this.lblSumDateCap, 0, 9);
            this.sumTable.Controls.Add(this.lblSumDate, 1, 9);
            this.sumTable.Controls.Add(this.lblSumTimeCap, 0, 10);
            this.sumTable.Controls.Add(this.lblSumTime, 1, 10);
            this.sumTable.Controls.Add(this.lblSumSeatCap, 0, 11);
            this.sumTable.Controls.Add(this.lblSumSeat, 1, 11);
            this.sumTable.Controls.Add(this.lblSumPaymentCap, 0, 12);
            this.sumTable.Controls.Add(this.lblSumPayment, 1, 12);
            this.sumTable.Controls.Add(this.lblSumTotalCap, 0, 13);
            this.sumTable.Controls.Add(this.lblSumTotal, 1, 13);
            this.sumTable.Controls.Add(this.btnAnother, 0, 14);
            this.sumTable.RowCount = 15;
            this.sumTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.sumTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.sumTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.sumTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.sumTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.sumTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.sumTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.sumTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.sumTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.sumTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.sumTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.sumTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.sumTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.sumTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.sumTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.sumTable.SetColumnSpan(this.lblSumHeader, 2);
            this.sumTable.SetColumnSpan(this.lblSumRoute, 2);
            this.sumTable.SetColumnSpan(this.btnAnother, 2);
            this.sumTable.BackColor = System.Drawing.Color.Transparent;
            this.sumTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sumTable.Name = "sumTable";
            // 
            // lblSumHeader
            // 
            this.lblSumHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblSumHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumHeader.Font = new System.Drawing.Font("Segoe UI Symbol", 16F, System.Drawing.FontStyle.Bold);
            this.lblSumHeader.ForeColor = System.Drawing.Color.FromArgb(102, 214, 130);
            this.lblSumHeader.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumHeader.Text = "\u2713  Booking confirmed";
            this.lblSumHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSumHeader.Name = "lblSumHeader";
            // 
            // lblSumRoute
            // 
            this.lblSumRoute.BackColor = System.Drawing.Color.Transparent;
            this.lblSumRoute.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumRoute.Font = new System.Drawing.Font("Segoe UI Symbol", 20F, System.Drawing.FontStyle.Bold);
            this.lblSumRoute.ForeColor = System.Drawing.Color.White;
            this.lblSumRoute.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumRoute.Text = "Cairo   \u2708   Dubai";
            this.lblSumRoute.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSumRoute.UseMnemonic = false;
            this.lblSumRoute.Name = "lblSumRoute";
            // 
            // lblSumRefCap
            // 
            this.lblSumRefCap.BackColor = System.Drawing.Color.Transparent;
            this.lblSumRefCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumRefCap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSumRefCap.ForeColor = System.Drawing.Color.FromArgb(160, 175, 205);
            this.lblSumRefCap.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumRefCap.Text = "Booking reference";
            this.lblSumRefCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSumRefCap.Name = "lblSumRefCap";
            // 
            // lblSumRef
            // 
            this.lblSumRef.BackColor = System.Drawing.Color.Transparent;
            this.lblSumRef.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumRef.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblSumRef.ForeColor = System.Drawing.Color.FromArgb(41, 171, 255);
            this.lblSumRef.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumRef.Text = "-";
            this.lblSumRef.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSumRef.AutoEllipsis = true;
            this.lblSumRef.UseMnemonic = false;
            this.lblSumRef.Name = "lblSumRef";
            // 
            // lblSumPassengerCap
            // 
            this.lblSumPassengerCap.BackColor = System.Drawing.Color.Transparent;
            this.lblSumPassengerCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumPassengerCap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSumPassengerCap.ForeColor = System.Drawing.Color.FromArgb(160, 175, 205);
            this.lblSumPassengerCap.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumPassengerCap.Text = "Passenger";
            this.lblSumPassengerCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSumPassengerCap.Name = "lblSumPassengerCap";
            // 
            // lblSumPassenger
            // 
            this.lblSumPassenger.BackColor = System.Drawing.Color.Transparent;
            this.lblSumPassenger.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumPassenger.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblSumPassenger.ForeColor = System.Drawing.Color.White;
            this.lblSumPassenger.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumPassenger.Text = "-";
            this.lblSumPassenger.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSumPassenger.AutoEllipsis = true;
            this.lblSumPassenger.UseMnemonic = false;
            this.lblSumPassenger.Name = "lblSumPassenger";
            // 
            // lblSumPassportCap
            // 
            this.lblSumPassportCap.BackColor = System.Drawing.Color.Transparent;
            this.lblSumPassportCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumPassportCap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSumPassportCap.ForeColor = System.Drawing.Color.FromArgb(160, 175, 205);
            this.lblSumPassportCap.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumPassportCap.Text = "Passport";
            this.lblSumPassportCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSumPassportCap.Name = "lblSumPassportCap";
            // 
            // lblSumPassport
            // 
            this.lblSumPassport.BackColor = System.Drawing.Color.Transparent;
            this.lblSumPassport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumPassport.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblSumPassport.ForeColor = System.Drawing.Color.White;
            this.lblSumPassport.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumPassport.Text = "-";
            this.lblSumPassport.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSumPassport.AutoEllipsis = true;
            this.lblSumPassport.UseMnemonic = false;
            this.lblSumPassport.Name = "lblSumPassport";
            // 
            // lblSumPhoneCap
            // 
            this.lblSumPhoneCap.BackColor = System.Drawing.Color.Transparent;
            this.lblSumPhoneCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumPhoneCap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSumPhoneCap.ForeColor = System.Drawing.Color.FromArgb(160, 175, 205);
            this.lblSumPhoneCap.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumPhoneCap.Text = "Phone";
            this.lblSumPhoneCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSumPhoneCap.Name = "lblSumPhoneCap";
            // 
            // lblSumPhone
            // 
            this.lblSumPhone.BackColor = System.Drawing.Color.Transparent;
            this.lblSumPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumPhone.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblSumPhone.ForeColor = System.Drawing.Color.White;
            this.lblSumPhone.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumPhone.Text = "-";
            this.lblSumPhone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSumPhone.AutoEllipsis = true;
            this.lblSumPhone.UseMnemonic = false;
            this.lblSumPhone.Name = "lblSumPhone";
            // 
            // lblSumEmailCap
            // 
            this.lblSumEmailCap.BackColor = System.Drawing.Color.Transparent;
            this.lblSumEmailCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumEmailCap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSumEmailCap.ForeColor = System.Drawing.Color.FromArgb(160, 175, 205);
            this.lblSumEmailCap.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumEmailCap.Text = "Email";
            this.lblSumEmailCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSumEmailCap.Name = "lblSumEmailCap";
            // 
            // lblSumEmail
            // 
            this.lblSumEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblSumEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblSumEmail.ForeColor = System.Drawing.Color.White;
            this.lblSumEmail.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumEmail.Text = "-";
            this.lblSumEmail.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSumEmail.AutoEllipsis = true;
            this.lblSumEmail.UseMnemonic = false;
            this.lblSumEmail.Name = "lblSumEmail";
            // 
            // lblSumFlightCap
            // 
            this.lblSumFlightCap.BackColor = System.Drawing.Color.Transparent;
            this.lblSumFlightCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumFlightCap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSumFlightCap.ForeColor = System.Drawing.Color.FromArgb(160, 175, 205);
            this.lblSumFlightCap.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumFlightCap.Text = "Flight";
            this.lblSumFlightCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSumFlightCap.Name = "lblSumFlightCap";
            // 
            // lblSumFlight
            // 
            this.lblSumFlight.BackColor = System.Drawing.Color.Transparent;
            this.lblSumFlight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumFlight.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblSumFlight.ForeColor = System.Drawing.Color.White;
            this.lblSumFlight.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumFlight.Text = "-";
            this.lblSumFlight.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSumFlight.AutoEllipsis = true;
            this.lblSumFlight.UseMnemonic = false;
            this.lblSumFlight.Name = "lblSumFlight";
            // 
            // lblSumDateCap
            // 
            this.lblSumDateCap.BackColor = System.Drawing.Color.Transparent;
            this.lblSumDateCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumDateCap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSumDateCap.ForeColor = System.Drawing.Color.FromArgb(160, 175, 205);
            this.lblSumDateCap.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumDateCap.Text = "Departure date";
            this.lblSumDateCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSumDateCap.Name = "lblSumDateCap";
            // 
            // lblSumDate
            // 
            this.lblSumDate.BackColor = System.Drawing.Color.Transparent;
            this.lblSumDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumDate.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblSumDate.ForeColor = System.Drawing.Color.White;
            this.lblSumDate.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumDate.Text = "-";
            this.lblSumDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSumDate.AutoEllipsis = true;
            this.lblSumDate.UseMnemonic = false;
            this.lblSumDate.Name = "lblSumDate";
            // 
            // lblSumTimeCap
            // 
            this.lblSumTimeCap.BackColor = System.Drawing.Color.Transparent;
            this.lblSumTimeCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumTimeCap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSumTimeCap.ForeColor = System.Drawing.Color.FromArgb(160, 175, 205);
            this.lblSumTimeCap.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumTimeCap.Text = "Departure time";
            this.lblSumTimeCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSumTimeCap.Name = "lblSumTimeCap";
            // 
            // lblSumTime
            // 
            this.lblSumTime.BackColor = System.Drawing.Color.Transparent;
            this.lblSumTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumTime.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblSumTime.ForeColor = System.Drawing.Color.White;
            this.lblSumTime.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumTime.Text = "-";
            this.lblSumTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSumTime.AutoEllipsis = true;
            this.lblSumTime.UseMnemonic = false;
            this.lblSumTime.Name = "lblSumTime";
            // 
            // lblSumSeatCap
            // 
            this.lblSumSeatCap.BackColor = System.Drawing.Color.Transparent;
            this.lblSumSeatCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumSeatCap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSumSeatCap.ForeColor = System.Drawing.Color.FromArgb(160, 175, 205);
            this.lblSumSeatCap.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumSeatCap.Text = "Seat";
            this.lblSumSeatCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSumSeatCap.Name = "lblSumSeatCap";
            // 
            // lblSumSeat
            // 
            this.lblSumSeat.BackColor = System.Drawing.Color.Transparent;
            this.lblSumSeat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumSeat.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblSumSeat.ForeColor = System.Drawing.Color.White;
            this.lblSumSeat.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumSeat.Text = "-";
            this.lblSumSeat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSumSeat.AutoEllipsis = true;
            this.lblSumSeat.UseMnemonic = false;
            this.lblSumSeat.Name = "lblSumSeat";
            // 
            // lblSumPaymentCap
            // 
            this.lblSumPaymentCap.BackColor = System.Drawing.Color.Transparent;
            this.lblSumPaymentCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumPaymentCap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSumPaymentCap.ForeColor = System.Drawing.Color.FromArgb(160, 175, 205);
            this.lblSumPaymentCap.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumPaymentCap.Text = "Payment";
            this.lblSumPaymentCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSumPaymentCap.Name = "lblSumPaymentCap";
            // 
            // lblSumPayment
            // 
            this.lblSumPayment.BackColor = System.Drawing.Color.Transparent;
            this.lblSumPayment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumPayment.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblSumPayment.ForeColor = System.Drawing.Color.White;
            this.lblSumPayment.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumPayment.Text = "-";
            this.lblSumPayment.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSumPayment.AutoEllipsis = true;
            this.lblSumPayment.UseMnemonic = false;
            this.lblSumPayment.Name = "lblSumPayment";
            // 
            // lblSumTotalCap
            // 
            this.lblSumTotalCap.BackColor = System.Drawing.Color.Transparent;
            this.lblSumTotalCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumTotalCap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSumTotalCap.ForeColor = System.Drawing.Color.FromArgb(160, 175, 205);
            this.lblSumTotalCap.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumTotalCap.Text = "Total";
            this.lblSumTotalCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSumTotalCap.Name = "lblSumTotalCap";
            // 
            // lblSumTotal
            // 
            this.lblSumTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblSumTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSumTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.lblSumTotal.ForeColor = System.Drawing.Color.White;
            this.lblSumTotal.Margin = new System.Windows.Forms.Padding(0);
            this.lblSumTotal.Text = "-";
            this.lblSumTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSumTotal.AutoEllipsis = true;
            this.lblSumTotal.UseMnemonic = false;
            this.lblSumTotal.Name = "lblSumTotal";
            // 
            // btnAnother
            // 
            this.btnAnother.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAnother.Fill = System.Drawing.Color.FromArgb(41, 171, 255);
            this.btnAnother.Glyph = "\u2192";
            this.btnAnother.IconBack = System.Drawing.Color.White;
            this.btnAnother.IconFore = System.Drawing.Color.Black;
            this.btnAnother.Margin = new System.Windows.Forms.Padding(60, 6, 60, 4);
            this.btnAnother.Text = "Book another flight";
            this.btnAnother.TextColor = System.Drawing.Color.FromArgb(10, 20, 40);
            this.btnAnother.Name = "btnAnother";
            // 
            // SummaryPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(30, 34, 48);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.OverlayStrength = 1.4F;
            this.Controls.Add(this.topBar);
            this.Controls.Add(this.sumCard);
            this.Name = "SummaryPage";
            this.Size = new System.Drawing.Size(1280, 780);
            this.sumCard.ResumeLayout(false);
            this.sumTable.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal WinFormsApp2.TopBar topBar;
        internal WinFormsApp2.GlassPanel sumCard;
        internal System.Windows.Forms.TableLayoutPanel sumTable;
        internal System.Windows.Forms.Label lblSumHeader;
        internal System.Windows.Forms.Label lblSumRoute;
        internal System.Windows.Forms.Label lblSumRefCap;
        internal System.Windows.Forms.Label lblSumRef;
        internal System.Windows.Forms.Label lblSumPassengerCap;
        internal System.Windows.Forms.Label lblSumPassenger;
        internal System.Windows.Forms.Label lblSumPassportCap;
        internal System.Windows.Forms.Label lblSumPassport;
        internal System.Windows.Forms.Label lblSumPhoneCap;
        internal System.Windows.Forms.Label lblSumPhone;
        internal System.Windows.Forms.Label lblSumEmailCap;
        internal System.Windows.Forms.Label lblSumEmail;
        internal System.Windows.Forms.Label lblSumFlightCap;
        internal System.Windows.Forms.Label lblSumFlight;
        internal System.Windows.Forms.Label lblSumDateCap;
        internal System.Windows.Forms.Label lblSumDate;
        internal System.Windows.Forms.Label lblSumTimeCap;
        internal System.Windows.Forms.Label lblSumTime;
        internal System.Windows.Forms.Label lblSumSeatCap;
        internal System.Windows.Forms.Label lblSumSeat;
        internal System.Windows.Forms.Label lblSumPaymentCap;
        internal System.Windows.Forms.Label lblSumPayment;
        internal System.Windows.Forms.Label lblSumTotalCap;
        internal System.Windows.Forms.Label lblSumTotal;
        internal WinFormsApp2.PillButton btnAnother;
    }
}
