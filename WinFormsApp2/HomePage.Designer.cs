namespace WinFormsApp2
{
    partial class HomePage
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
            this.homeTips = new System.Windows.Forms.ToolTip(this.components);
            this.flowNav = new System.Windows.Forms.FlowLayoutPanel();
            this.navHome = new System.Windows.Forms.Label();
            this.navBook = new System.Windows.Forms.Label();
            this.navPrepare = new System.Windows.Forms.Label();
            this.navContact = new System.Windows.Forms.Label();
            this.navBlog = new System.Windows.Forms.Label();
            this.navServer = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnLogout = new WinFormsApp2.PillButton();
            this.lblNet = new System.Windows.Forms.Label();
            this.tabFlights = new System.Windows.Forms.Label();
            this.tabCar = new System.Windows.Forms.Label();
            this.tabHotel = new System.Windows.Forms.Label();
            this.searchBox = new System.Windows.Forms.TableLayoutPanel();
            this.lblCapFrom = new System.Windows.Forms.Label();
            this.lblCapTo = new System.Windows.Forms.Label();
            this.lblCapDep = new System.Windows.Forms.Label();
            this.lblCapRet = new System.Windows.Forms.Label();
            this.lblCapPax = new System.Windows.Forms.Label();
            this.lblCapEmail = new System.Windows.Forms.Label();
            this.cmbFrom = new System.Windows.Forms.ComboBox();
            this.cmbTo = new System.Windows.Forms.ComboBox();
            this.txtDepDate = new System.Windows.Forms.DateTimePicker();
            this.txtRetDate = new System.Windows.Forms.DateTimePicker();
            this.txtPassengers = new System.Windows.Forms.NumericUpDown();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.txtPassengers)).BeginInit();
            this.flowNav.SuspendLayout();
            this.searchBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // homeTips
            // 
            this.homeTips.InitialDelay = 300;
            // 
            // flowNav
            // 
            this.flowNav.Controls.Add(this.navHome);
            this.flowNav.Controls.Add(this.navBook);
            this.flowNav.Controls.Add(this.navPrepare);
            this.flowNav.Controls.Add(this.navContact);
            this.flowNav.Controls.Add(this.navBlog);
            this.flowNav.Controls.Add(this.navServer);
            this.flowNav.AutoSize = true;
            this.flowNav.BackColor = System.Drawing.Color.Transparent;
            this.flowNav.Location = new System.Drawing.Point(100, 43);
            this.flowNav.Margin = new System.Windows.Forms.Padding(0);
            this.flowNav.WrapContents = false;
            this.flowNav.Name = "flowNav";
            // 
            // navHome
            // 
            this.navHome.AutoSize = true;
            this.navHome.BackColor = System.Drawing.Color.Transparent;
            this.navHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navHome.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.navHome.ForeColor = System.Drawing.Color.White;
            this.navHome.Margin = new System.Windows.Forms.Padding(0, 9, 52, 0);
            this.navHome.Text = "Home";
            this.navHome.UseMnemonic = false;
            this.navHome.Name = "navHome";
            // 
            // navBook
            // 
            this.navBook.AutoSize = true;
            this.navBook.BackColor = System.Drawing.Color.Transparent;
            this.navBook.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navBook.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.navBook.ForeColor = System.Drawing.Color.White;
            this.navBook.Margin = new System.Windows.Forms.Padding(0, 9, 52, 0);
            this.navBook.Text = "Book a flight";
            this.navBook.UseMnemonic = false;
            this.navBook.Name = "navBook";
            // 
            // navPrepare
            // 
            this.navPrepare.AutoSize = true;
            this.navPrepare.BackColor = System.Drawing.Color.Transparent;
            this.navPrepare.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navPrepare.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.navPrepare.ForeColor = System.Drawing.Color.White;
            this.navPrepare.Margin = new System.Windows.Forms.Padding(0, 9, 52, 0);
            this.navPrepare.Text = "Database";
            this.navPrepare.UseMnemonic = false;
            this.navPrepare.Name = "navPrepare";
            // 
            // navContact
            // 
            this.navContact.AutoSize = true;
            this.navContact.BackColor = System.Drawing.Color.Transparent;
            this.navContact.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navContact.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.navContact.ForeColor = System.Drawing.Color.White;
            this.navContact.Margin = new System.Windows.Forms.Padding(0, 9, 52, 0);
            this.navContact.Text = "Contact";
            this.navContact.UseMnemonic = false;
            this.navContact.Name = "navContact";
            // 
            // navBlog
            // 
            this.navBlog.AutoSize = true;
            this.navBlog.BackColor = System.Drawing.Color.Transparent;
            this.navBlog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navBlog.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.navBlog.ForeColor = System.Drawing.Color.White;
            this.navBlog.Margin = new System.Windows.Forms.Padding(0, 9, 52, 0);
            this.navBlog.Text = "Dashboard";
            this.navBlog.UseMnemonic = false;
            this.navBlog.Name = "navBlog";
            this.homeTips.SetToolTip(this.navBlog, "Open the statistics dashboard");
            // 
            // navServer
            // 
            this.navServer.AutoSize = true;
            this.navServer.BackColor = System.Drawing.Color.Transparent;
            this.navServer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navServer.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.navServer.ForeColor = System.Drawing.Color.White;
            this.navServer.Margin = new System.Windows.Forms.Padding(0, 9, 0, 0);
            this.navServer.Text = "Live server";
            this.navServer.UseMnemonic = false;
            this.navServer.Name = "navServer";
            this.homeTips.SetToolTip(this.navServer, "Connect to the AeroBook server (live seats + chat)");
            // 
            // lblWelcome
            // 
            this.lblWelcome.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(734, 43);
            this.lblWelcome.Size = new System.Drawing.Size(320, 40);
            this.lblWelcome.Text = "Signed in as";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblWelcome.UseMnemonic = false;
            this.lblWelcome.Name = "lblWelcome";
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnLogout.Fill = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(1070, 43);
            this.btnLogout.ShowIcon = false;
            this.btnLogout.Size = new System.Drawing.Size(110, 40);
            this.btnLogout.Text = "Logout";
            this.btnLogout.TextColor = System.Drawing.Color.FromArgb(24, 18, 80);
            this.btnLogout.Name = "btnLogout";
            // 
            // lblNet
            // 
            this.lblNet.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblNet.BackColor = System.Drawing.Color.Transparent;
            this.lblNet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblNet.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblNet.ForeColor = System.Drawing.Color.FromArgb(255, 190, 120);
            this.lblNet.Location = new System.Drawing.Point(760, 88);
            this.lblNet.Size = new System.Drawing.Size(420, 22);
            this.lblNet.Text = "\u25CF  Offline  \u00B7  click to connect to the live server";
            this.lblNet.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblNet.UseMnemonic = false;
            this.lblNet.Name = "lblNet";
            this.homeTips.SetToolTip(this.lblNet, "Live server status (click to open)");
            // 
            // tabFlights
            // 
            this.tabFlights.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.tabFlights.BackColor = System.Drawing.Color.White;
            this.tabFlights.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tabFlights.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.tabFlights.ForeColor = System.Drawing.Color.FromArgb(24, 18, 80);
            this.tabFlights.Location = new System.Drawing.Point(100, 562);
            this.tabFlights.Size = new System.Drawing.Size(132, 36);
            this.tabFlights.Text = "Flights";
            this.tabFlights.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.tabFlights.Name = "tabFlights";
            // 
            // tabCar
            // 
            this.tabCar.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.tabCar.BackColor = System.Drawing.Color.FromArgb(28, 18, 100);
            this.tabCar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tabCar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.tabCar.ForeColor = System.Drawing.Color.White;
            this.tabCar.Location = new System.Drawing.Point(232, 562);
            this.tabCar.Size = new System.Drawing.Size(132, 36);
            this.tabCar.Text = "Rental car";
            this.tabCar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.tabCar.Name = "tabCar";
            // 
            // tabHotel
            // 
            this.tabHotel.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.tabHotel.BackColor = System.Drawing.Color.FromArgb(28, 18, 100);
            this.tabHotel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tabHotel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.tabHotel.ForeColor = System.Drawing.Color.White;
            this.tabHotel.Location = new System.Drawing.Point(364, 562);
            this.tabHotel.Size = new System.Drawing.Size(132, 36);
            this.tabHotel.Text = "Hotel";
            this.tabHotel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.tabHotel.Name = "tabHotel";
            // 
            // searchBox
            // 
            this.searchBox.ColumnCount = 6;
            this.searchBox.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
            this.searchBox.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
            this.searchBox.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
            this.searchBox.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
            this.searchBox.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
            this.searchBox.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.6667F));
            this.searchBox.Controls.Add(this.lblCapFrom, 0, 0);
            this.searchBox.Controls.Add(this.lblCapTo, 1, 0);
            this.searchBox.Controls.Add(this.lblCapDep, 2, 0);
            this.searchBox.Controls.Add(this.lblCapRet, 3, 0);
            this.searchBox.Controls.Add(this.lblCapPax, 4, 0);
            this.searchBox.Controls.Add(this.lblCapEmail, 5, 0);
            this.searchBox.Controls.Add(this.cmbFrom, 0, 1);
            this.searchBox.Controls.Add(this.cmbTo, 1, 1);
            this.searchBox.Controls.Add(this.txtDepDate, 2, 1);
            this.searchBox.Controls.Add(this.txtRetDate, 3, 1);
            this.searchBox.Controls.Add(this.txtPassengers, 4, 1);
            this.searchBox.Controls.Add(this.txtEmail, 5, 1);
            this.searchBox.RowCount = 2;
            this.searchBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.searchBox.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.searchBox.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.searchBox.BackColor = System.Drawing.Color.White;
            this.searchBox.Location = new System.Drawing.Point(100, 598);
            this.searchBox.Margin = new System.Windows.Forms.Padding(0);
            this.searchBox.Size = new System.Drawing.Size(1080, 92);
            this.searchBox.Name = "searchBox";
            // 
            // lblCapFrom
            // 
            this.lblCapFrom.BackColor = System.Drawing.Color.White;
            this.lblCapFrom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCapFrom.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            this.lblCapFrom.ForeColor = System.Drawing.Color.FromArgb(130, 132, 160);
            this.lblCapFrom.Margin = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.lblCapFrom.Text = "FROM";
            this.lblCapFrom.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblCapFrom.Name = "lblCapFrom";
            // 
            // lblCapTo
            // 
            this.lblCapTo.BackColor = System.Drawing.Color.White;
            this.lblCapTo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCapTo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            this.lblCapTo.ForeColor = System.Drawing.Color.FromArgb(130, 132, 160);
            this.lblCapTo.Margin = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.lblCapTo.Text = "TO";
            this.lblCapTo.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblCapTo.Name = "lblCapTo";
            // 
            // lblCapDep
            // 
            this.lblCapDep.BackColor = System.Drawing.Color.White;
            this.lblCapDep.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCapDep.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            this.lblCapDep.ForeColor = System.Drawing.Color.FromArgb(130, 132, 160);
            this.lblCapDep.Margin = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.lblCapDep.Text = "DEPARTURE";
            this.lblCapDep.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblCapDep.Name = "lblCapDep";
            // 
            // lblCapRet
            // 
            this.lblCapRet.BackColor = System.Drawing.Color.White;
            this.lblCapRet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCapRet.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            this.lblCapRet.ForeColor = System.Drawing.Color.FromArgb(130, 132, 160);
            this.lblCapRet.Margin = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.lblCapRet.Text = "RETURN";
            this.lblCapRet.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblCapRet.Name = "lblCapRet";
            // 
            // lblCapPax
            // 
            this.lblCapPax.BackColor = System.Drawing.Color.White;
            this.lblCapPax.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCapPax.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            this.lblCapPax.ForeColor = System.Drawing.Color.FromArgb(130, 132, 160);
            this.lblCapPax.Margin = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.lblCapPax.Text = "PASSENGERS";
            this.lblCapPax.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblCapPax.Name = "lblCapPax";
            // 
            // lblCapEmail
            // 
            this.lblCapEmail.BackColor = System.Drawing.Color.White;
            this.lblCapEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCapEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            this.lblCapEmail.ForeColor = System.Drawing.Color.FromArgb(130, 132, 160);
            this.lblCapEmail.Margin = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.lblCapEmail.Text = "EMAIL";
            this.lblCapEmail.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblCapEmail.Name = "lblCapEmail";
            // 
            // cmbFrom
            // 
            this.cmbFrom.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.cmbFrom.BackColor = System.Drawing.Color.White;
            this.cmbFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFrom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFrom.Font = new System.Drawing.Font("Segoe UI Semibold", 12.5F);
            this.cmbFrom.ForeColor = System.Drawing.Color.FromArgb(24, 18, 80);
            this.cmbFrom.Margin = new System.Windows.Forms.Padding(18, 6, 16, 0);
            this.cmbFrom.Items.AddRange(new object[] {"Any", "Cairo", "Alexandria", "Dubai", "London", "Riyadh", "Paris", "Istanbul"});
            this.cmbFrom.Name = "cmbFrom";
            this.homeTips.SetToolTip(this.cmbFrom, "Departure city (Any = all cities)");
            // 
            // cmbTo
            // 
            this.cmbTo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.cmbTo.BackColor = System.Drawing.Color.White;
            this.cmbTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbTo.Font = new System.Drawing.Font("Segoe UI Semibold", 12.5F);
            this.cmbTo.ForeColor = System.Drawing.Color.FromArgb(24, 18, 80);
            this.cmbTo.Margin = new System.Windows.Forms.Padding(18, 6, 16, 0);
            this.cmbTo.Items.AddRange(new object[] {"Any", "Cairo", "Alexandria", "Dubai", "London", "Riyadh", "Paris", "Istanbul"});
            this.cmbTo.Name = "cmbTo";
            this.homeTips.SetToolTip(this.cmbTo, "Arrival city (Any = all cities)");
            // 
            // txtDepDate
            // 
            this.txtDepDate.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.txtDepDate.CustomFormat = "dd/MM/yyyy";
            this.txtDepDate.Font = new System.Drawing.Font("Segoe UI Semibold", 12.5F);
            this.txtDepDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.txtDepDate.Margin = new System.Windows.Forms.Padding(18, 6, 16, 0);
            this.txtDepDate.Name = "txtDepDate";
            this.homeTips.SetToolTip(this.txtDepDate, "Pick the departure date");
            // 
            // txtRetDate
            // 
            this.txtRetDate.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.txtRetDate.CustomFormat = "dd/MM/yyyy";
            this.txtRetDate.Font = new System.Drawing.Font("Segoe UI Semibold", 12.5F);
            this.txtRetDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.txtRetDate.Margin = new System.Windows.Forms.Padding(18, 6, 16, 0);
            this.txtRetDate.Name = "txtRetDate";
            this.homeTips.SetToolTip(this.txtRetDate, "Return date (not before departure)");
            // 
            // txtPassengers
            // 
            this.txtPassengers.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.txtPassengers.BackColor = System.Drawing.Color.White;
            this.txtPassengers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassengers.Font = new System.Drawing.Font("Segoe UI Semibold", 12.5F);
            this.txtPassengers.ForeColor = System.Drawing.Color.FromArgb(24, 18, 80);
            this.txtPassengers.Margin = new System.Windows.Forms.Padding(18, 6, 16, 0);
            this.txtPassengers.Maximum = new decimal(new int[] { 9, 0, 0, 0});
            this.txtPassengers.Minimum = new decimal(new int[] { 1, 0, 0, 0});
            this.txtPassengers.Value = new decimal(new int[] { 1, 0, 0, 0});
            this.txtPassengers.Name = "txtPassengers";
            this.homeTips.SetToolTip(this.txtPassengers, "Number of passengers (1-9)");
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.txtEmail.BackColor = System.Drawing.Color.White;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 12.5F);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(24, 18, 80);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(18, 6, 16, 0);
            this.txtEmail.Name = "txtEmail";
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(28, 18, 100);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(100, 690);
            this.btnSearch.Size = new System.Drawing.Size(1080, 46);
            this.btnSearch.Text = "Search flight";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(60, 44, 150);
            this.btnSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(44, 30, 130);
            this.btnSearch.Name = "btnSearch";
            this.homeTips.SetToolTip(this.btnSearch, "Show the available flights");
            // 
            // HomePage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Controls.Add(this.flowNav);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblNet);
            this.Controls.Add(this.tabFlights);
            this.Controls.Add(this.tabCar);
            this.Controls.Add(this.tabHotel);
            this.Controls.Add(this.searchBox);
            this.Controls.Add(this.btnSearch);
            this.Name = "HomePage";
            this.Size = new System.Drawing.Size(1280, 780);
            ((System.ComponentModel.ISupportInitialize)(this.txtPassengers)).EndInit();
            this.flowNav.ResumeLayout(false);
            this.flowNav.PerformLayout();
            this.searchBox.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.ToolTip homeTips;
        internal System.Windows.Forms.FlowLayoutPanel flowNav;
        internal System.Windows.Forms.Label navHome;
        internal System.Windows.Forms.Label navBook;
        internal System.Windows.Forms.Label navPrepare;
        internal System.Windows.Forms.Label navContact;
        internal System.Windows.Forms.Label navBlog;
        internal System.Windows.Forms.Label navServer;
        internal System.Windows.Forms.Label lblWelcome;
        internal WinFormsApp2.PillButton btnLogout;
        internal System.Windows.Forms.Label lblNet;
        internal System.Windows.Forms.Label tabFlights;
        internal System.Windows.Forms.Label tabCar;
        internal System.Windows.Forms.Label tabHotel;
        internal System.Windows.Forms.TableLayoutPanel searchBox;
        internal System.Windows.Forms.Label lblCapFrom;
        internal System.Windows.Forms.Label lblCapTo;
        internal System.Windows.Forms.Label lblCapDep;
        internal System.Windows.Forms.Label lblCapRet;
        internal System.Windows.Forms.Label lblCapPax;
        internal System.Windows.Forms.Label lblCapEmail;
        internal System.Windows.Forms.ComboBox cmbFrom;
        internal System.Windows.Forms.ComboBox cmbTo;
        internal System.Windows.Forms.DateTimePicker txtDepDate;
        internal System.Windows.Forms.DateTimePicker txtRetDate;
        internal System.Windows.Forms.NumericUpDown txtPassengers;
        internal System.Windows.Forms.TextBox txtEmail;
        internal System.Windows.Forms.Button btnSearch;
    }
}
