namespace WinFormsApp2
{
    partial class DbBookingsTab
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.editTips = new System.Windows.Forms.ToolTip(this.components);
            this.mainTable = new System.Windows.Forms.TableLayoutPanel();
            this.gridPanel = new WinFormsApp2.GlassPanel();
            this.dgvBookings = new System.Windows.Forms.DataGridView();
            this.toolbar = new System.Windows.Forms.Panel();
            this.searchBox = new WinFormsApp2.GlassPanel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbCity = new System.Windows.Forms.ComboBox();
            this.cmbMethod = new System.Windows.Forms.ComboBox();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.editPanel = new WinFormsApp2.GlassPanel();
            this.editTable = new System.Windows.Forms.TableLayoutPanel();
            this.lblEditTitle = new System.Windows.Forms.Label();
            this.lblSelected = new System.Windows.Forms.Label();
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
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.boxEmail = new WinFormsApp2.GlassPanel();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.boxDate = new WinFormsApp2.GlassPanel();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.btnUpdate = new WinFormsApp2.PillButton();
            this.btnDelete = new WinFormsApp2.PillButton();
            this.btnReload = new WinFormsApp2.PillButton();
            this.btnRollback = new WinFormsApp2.PillButton();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).BeginInit();
            this.mainTable.SuspendLayout();
            this.gridPanel.SuspendLayout();
            this.toolbar.SuspendLayout();
            this.searchBox.SuspendLayout();
            this.editPanel.SuspendLayout();
            this.editTable.SuspendLayout();
            this.boxFirst.SuspendLayout();
            this.boxLast.SuspendLayout();
            this.boxPassport.SuspendLayout();
            this.boxPhone.SuspendLayout();
            this.boxEmail.SuspendLayout();
            this.boxDate.SuspendLayout();
            this.SuspendLayout();
            // 
            // editTips
            // 
            this.editTips.InitialDelay = 300;
            // 
            // mainTable
            // 
            this.mainTable.ColumnCount = 2;
            this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64F));
            this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.mainTable.Controls.Add(this.gridPanel, 0, 0);
            this.mainTable.Controls.Add(this.editPanel, 1, 0);
            this.mainTable.RowCount = 1;
            this.mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainTable.BackColor = System.Drawing.Color.Transparent;
            this.mainTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainTable.Name = "mainTable";
            // 
            // gridPanel
            // 
            this.gridPanel.Controls.Add(this.dgvBookings);
            this.gridPanel.Controls.Add(this.toolbar);
            this.gridPanel.Controls.Add(this.lblGridTitle);
            this.gridPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPanel.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.gridPanel.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.gridPanel.Padding = new System.Windows.Forms.Padding(20, 14, 20, 16);
            this.gridPanel.Radius = 28;
            this.gridPanel.Name = "gridPanel";
            // 
            // dgvBookings
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(20, 24, 38);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(150, 215, 255);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(20, 24, 38);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(150, 215, 255);
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBookings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(28, 32, 48);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(33, 150, 243);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBookings.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvBookings.AllowUserToAddRows = false;
            this.dgvBookings.AllowUserToDeleteRows = false;
            this.dgvBookings.AllowUserToResizeRows = false;
            this.dgvBookings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgvBookings.BackgroundColor = System.Drawing.Color.FromArgb(28, 32, 48);
            this.dgvBookings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBookings.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvBookings.ColumnHeadersHeight = 36;
            this.dgvBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvBookings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBookings.EnableHeadersVisualStyles = false;
            this.dgvBookings.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvBookings.GridColor = System.Drawing.Color.FromArgb(52, 58, 80);
            this.dgvBookings.MultiSelect = false;
            this.dgvBookings.ReadOnly = true;
            this.dgvBookings.RowHeadersVisible = false;
            this.dgvBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBookings.RowTemplate.Height = 32;
            this.dgvBookings.Name = "dgvBookings";
            // 
            // toolbar
            // 
            this.toolbar.Controls.Add(this.searchBox);
            this.toolbar.Controls.Add(this.cmbCity);
            this.toolbar.Controls.Add(this.cmbMethod);
            this.toolbar.BackColor = System.Drawing.Color.Transparent;
            this.toolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolbar.Height = 48;
            this.toolbar.Name = "toolbar";
            // 
            // searchBox
            // 
            this.searchBox.Controls.Add(this.txtSearch);
            this.searchBox.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.searchBox.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.searchBox.Location = new System.Drawing.Point(0, 2);
            this.searchBox.Margin = new System.Windows.Forms.Padding(0);
            this.searchBox.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
            this.searchBox.Radius = 14;
            this.searchBox.Size = new System.Drawing.Size(250, 40);
            this.searchBox.Name = "searchBox";
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSearch.ForeColor = System.Drawing.Color.White;
            this.txtSearch.MaxLength = 40;
            this.txtSearch.PlaceholderText = "Search name, passport or reference";
            this.txtSearch.Name = "txtSearch";
            // 
            // cmbCity
            // 
            this.cmbCity.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.cmbCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCity.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbCity.ForeColor = System.Drawing.Color.White;
            this.cmbCity.Location = new System.Drawing.Point(262, 9);
            this.cmbCity.Size = new System.Drawing.Size(130, 28);
            this.cmbCity.Items.AddRange(new object[] {"All cities", "Cairo", "Alexandria", "Dubai", "London", "Riyadh", "Paris", "Istanbul"});
            this.cmbCity.Name = "cmbCity";
            // 
            // cmbMethod
            // 
            this.cmbMethod.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.cmbMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMethod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMethod.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbMethod.ForeColor = System.Drawing.Color.White;
            this.cmbMethod.Location = new System.Drawing.Point(402, 9);
            this.cmbMethod.Size = new System.Drawing.Size(170, 28);
            this.cmbMethod.Items.AddRange(new object[] {"All payments", "Credit / Debit card", "Mobile wallet", "Cash at airport"});
            this.cmbMethod.Name = "cmbMethod";
            // 
            // lblGridTitle
            // 
            this.lblGridTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblGridTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblGridTitle.ForeColor = System.Drawing.Color.White;
            this.lblGridTitle.Height = 34;
            this.lblGridTitle.Text = "All bookings (from the database)";
            this.lblGridTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGridTitle.UseMnemonic = false;
            this.lblGridTitle.Name = "lblGridTitle";
            // 
            // editPanel
            // 
            this.editPanel.Controls.Add(this.editTable);
            this.editPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.editPanel.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.editPanel.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.editPanel.Padding = new System.Windows.Forms.Padding(20, 14, 20, 14);
            this.editPanel.Radius = 28;
            this.editPanel.Name = "editPanel";
            // 
            // editTable
            // 
            this.editTable.ColumnCount = 2;
            this.editTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.editTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.editTable.Controls.Add(this.lblEditTitle, 0, 0);
            this.editTable.Controls.Add(this.lblSelected, 0, 1);
            this.editTable.Controls.Add(this.lblFirst, 0, 2);
            this.editTable.Controls.Add(this.lblLast, 1, 2);
            this.editTable.Controls.Add(this.boxFirst, 0, 3);
            this.editTable.Controls.Add(this.boxLast, 1, 3);
            this.editTable.Controls.Add(this.lblPassport, 0, 4);
            this.editTable.Controls.Add(this.lblPhone, 1, 4);
            this.editTable.Controls.Add(this.boxPassport, 0, 5);
            this.editTable.Controls.Add(this.boxPhone, 1, 5);
            this.editTable.Controls.Add(this.lblEmail, 0, 6);
            this.editTable.Controls.Add(this.lblDate, 1, 6);
            this.editTable.Controls.Add(this.boxEmail, 0, 7);
            this.editTable.Controls.Add(this.boxDate, 1, 7);
            this.editTable.Controls.Add(this.btnUpdate, 0, 8);
            this.editTable.Controls.Add(this.btnDelete, 1, 8);
            this.editTable.Controls.Add(this.btnReload, 0, 9);
            this.editTable.Controls.Add(this.btnRollback, 1, 9);
            this.editTable.Controls.Add(this.lblStatus, 0, 10);
            this.editTable.RowCount = 11;
            this.editTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.editTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.editTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.editTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.editTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.editTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.editTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.editTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.editTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.editTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.editTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.editTable.SetColumnSpan(this.lblEditTitle, 2);
            this.editTable.SetColumnSpan(this.lblSelected, 2);
            this.editTable.SetColumnSpan(this.lblStatus, 2);
            this.editTable.BackColor = System.Drawing.Color.Transparent;
            this.editTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.editTable.Name = "editTable";
            // 
            // lblEditTitle
            // 
            this.lblEditTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblEditTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEditTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblEditTitle.ForeColor = System.Drawing.Color.White;
            this.lblEditTitle.Text = "Edit the selected booking";
            this.lblEditTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEditTitle.UseMnemonic = false;
            this.lblEditTitle.Name = "lblEditTitle";
            // 
            // lblSelected
            // 
            this.lblSelected.BackColor = System.Drawing.Color.Transparent;
            this.lblSelected.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSelected.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSelected.ForeColor = System.Drawing.Color.FromArgb(41, 171, 255);
            this.lblSelected.Text = "Select a booking from the table";
            this.lblSelected.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSelected.UseMnemonic = false;
            this.lblSelected.Name = "lblSelected";
            // 
            // lblFirst
            // 
            this.lblFirst.BackColor = System.Drawing.Color.Transparent;
            this.lblFirst.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFirst.Font = new System.Drawing.Font("Segoe UI", 10F);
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
            this.lblLast.Font = new System.Drawing.Font("Segoe UI", 10F);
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
            this.boxFirst.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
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
            this.boxLast.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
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
            this.lblPassport.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPassport.ForeColor = System.Drawing.Color.White;
            this.lblPassport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblPassport.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblPassport.Text = "Passport";
            this.lblPassport.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblPassport.Name = "lblPassport";
            // 
            // lblPhone
            // 
            this.lblPhone.BackColor = System.Drawing.Color.Transparent;
            this.lblPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPhone.ForeColor = System.Drawing.Color.White;
            this.lblPhone.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblPhone.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblPhone.Text = "Phone";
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
            this.boxPassport.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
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
            this.boxPhone.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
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
            // lblEmail
            // 
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEmail.ForeColor = System.Drawing.Color.White;
            this.lblEmail.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblEmail.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblEmail.Text = "Email (optional)";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblEmail.Name = "lblEmail";
            // 
            // lblDate
            // 
            this.lblDate.BackColor = System.Drawing.Color.Transparent;
            this.lblDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDate.ForeColor = System.Drawing.Color.White;
            this.lblDate.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblDate.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblDate.Text = "Departure date";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblDate.Name = "lblDate";
            // 
            // boxEmail
            // 
            this.boxEmail.Controls.Add(this.txtEmail);
            this.boxEmail.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxEmail.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxEmail.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.boxEmail.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
            this.boxEmail.Radius = 14;
            this.boxEmail.Name = "boxEmail";
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtEmail.ForeColor = System.Drawing.Color.White;
            this.txtEmail.MaxLength = 60;
            this.txtEmail.Name = "txtEmail";
            // 
            // boxDate
            // 
            this.boxDate.Controls.Add(this.dtpDate);
            this.boxDate.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxDate.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxDate.Margin = new System.Windows.Forms.Padding(8, 0, 0, 4);
            this.boxDate.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
            this.boxDate.Radius = 14;
            this.boxDate.Name = "boxDate";
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "dd/MM/yyyy";
            this.dtpDate.Dock = System.Windows.Forms.DockStyle.Top;
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Name = "dtpDate";
            // 
            // btnUpdate
            // 
            this.btnUpdate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUpdate.Fill = System.Drawing.Color.FromArgb(46, 160, 90);
            this.btnUpdate.Glyph = "\u2713";
            this.btnUpdate.IconBack = System.Drawing.Color.White;
            this.btnUpdate.IconFore = System.Drawing.Color.FromArgb(46, 160, 90);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(0, 4, 6, 4);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.TextColor = System.Drawing.Color.White;
            this.btnUpdate.Name = "btnUpdate";
            this.editTips.SetToolTip(this.btnUpdate, "Save the changes of the selected booking to the database");
            // 
            // btnDelete
            // 
            this.btnDelete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDelete.Fill = System.Drawing.Color.FromArgb(214, 66, 66);
            this.btnDelete.Glyph = "\u2715";
            this.btnDelete.IconBack = System.Drawing.Color.White;
            this.btnDelete.IconFore = System.Drawing.Color.FromArgb(214, 66, 66);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(6, 4, 0, 4);
            this.btnDelete.Text = "Delete";
            this.btnDelete.TextColor = System.Drawing.Color.White;
            this.btnDelete.Name = "btnDelete";
            this.editTips.SetToolTip(this.btnDelete, "Delete the selected booking from the database");
            // 
            // btnReload
            // 
            this.btnReload.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnReload.Fill = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.btnReload.Margin = new System.Windows.Forms.Padding(0, 4, 6, 4);
            this.btnReload.ShowIcon = false;
            this.btnReload.Text = "Reload";
            this.btnReload.TextColor = System.Drawing.Color.White;
            this.btnReload.Name = "btnReload";
            // 
            // btnRollback
            // 
            this.btnRollback.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRollback.Fill = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.btnRollback.Margin = new System.Windows.Forms.Padding(6, 4, 0, 4);
            this.btnRollback.ShowIcon = false;
            this.btnRollback.Text = "Test rollback";
            this.btnRollback.TextColor = System.Drawing.Color.White;
            this.btnRollback.Name = "btnRollback";
            this.editTips.SetToolTip(this.btnRollback, "Transaction demo: step 2 fails, so step 1 is rolled back");
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(190, 205, 230);
            this.lblStatus.Text = "";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStatus.UseMnemonic = false;
            this.lblStatus.Name = "lblStatus";
            // 
            // DbBookingsTab
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Controls.Add(this.mainTable);
            this.Name = "DbBookingsTab";
            this.Size = new System.Drawing.Size(1144, 622);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).EndInit();
            this.mainTable.ResumeLayout(false);
            this.gridPanel.ResumeLayout(false);
            this.toolbar.ResumeLayout(false);
            this.searchBox.ResumeLayout(false);
            this.editPanel.ResumeLayout(false);
            this.editTable.ResumeLayout(false);
            this.boxFirst.ResumeLayout(false);
            this.boxLast.ResumeLayout(false);
            this.boxPassport.ResumeLayout(false);
            this.boxPhone.ResumeLayout(false);
            this.boxEmail.ResumeLayout(false);
            this.boxDate.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.ToolTip editTips;
        internal System.Windows.Forms.TableLayoutPanel mainTable;
        internal WinFormsApp2.GlassPanel gridPanel;
        internal System.Windows.Forms.DataGridView dgvBookings;
        internal System.Windows.Forms.Panel toolbar;
        internal WinFormsApp2.GlassPanel searchBox;
        internal System.Windows.Forms.TextBox txtSearch;
        internal System.Windows.Forms.ComboBox cmbCity;
        internal System.Windows.Forms.ComboBox cmbMethod;
        internal System.Windows.Forms.Label lblGridTitle;
        internal WinFormsApp2.GlassPanel editPanel;
        internal System.Windows.Forms.TableLayoutPanel editTable;
        internal System.Windows.Forms.Label lblEditTitle;
        internal System.Windows.Forms.Label lblSelected;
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
        internal System.Windows.Forms.Label lblEmail;
        internal System.Windows.Forms.Label lblDate;
        internal WinFormsApp2.GlassPanel boxEmail;
        internal System.Windows.Forms.TextBox txtEmail;
        internal WinFormsApp2.GlassPanel boxDate;
        internal System.Windows.Forms.DateTimePicker dtpDate;
        internal WinFormsApp2.PillButton btnUpdate;
        internal WinFormsApp2.PillButton btnDelete;
        internal WinFormsApp2.PillButton btnReload;
        internal WinFormsApp2.PillButton btnRollback;
        internal System.Windows.Forms.Label lblStatus;
    }
}
