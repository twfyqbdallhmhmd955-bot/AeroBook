namespace WinFormsApp2
{
    partial class BookingPage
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.topBar = new WinFormsApp2.TopBar();
            this.content = new System.Windows.Forms.TableLayoutPanel();
            this.flightsPanel = new WinFormsApp2.GlassPanel();
            this.dgvFlights = new System.Windows.Forms.DataGridView();
            this.FlightNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.From = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.To = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Time = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblFlights = new System.Windows.Forms.Label();
            this.seatsPanel = new WinFormsApp2.GlassPanel();
            this.seatLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblFlightTitle = new System.Windows.Forms.Label();
            this.legend = new WinFormsApp2.Legend();
            this.seatMap = new WinFormsApp2.SeatMap();
            this.lblSelectedSeat = new System.Windows.Forms.Label();
            this.seatButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnBook = new WinFormsApp2.PillButton();
            this.btnCancel = new WinFormsApp2.PillButton();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlights)).BeginInit();
            this.content.SuspendLayout();
            this.flightsPanel.SuspendLayout();
            this.seatsPanel.SuspendLayout();
            this.seatLayout.SuspendLayout();
            this.seatButtons.SuspendLayout();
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
            this.topBar.Title = "";
            this.topBar.Name = "topBar";
            // 
            // content
            // 
            this.content.ColumnCount = 2;
            this.content.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.content.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.content.Controls.Add(this.flightsPanel, 0, 0);
            this.content.Controls.Add(this.seatsPanel, 1, 0);
            this.content.RowCount = 1;
            this.content.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.content.BackColor = System.Drawing.Color.Transparent;
            this.content.Dock = System.Windows.Forms.DockStyle.Fill;
            this.content.Padding = new System.Windows.Forms.Padding(40, 114, 40, 32);
            this.content.Name = "content";
            // 
            // flightsPanel
            // 
            this.flightsPanel.Controls.Add(this.dgvFlights);
            this.flightsPanel.Controls.Add(this.lblFlights);
            this.flightsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flightsPanel.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.flightsPanel.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.flightsPanel.Padding = new System.Windows.Forms.Padding(20, 16, 20, 20);
            this.flightsPanel.Radius = 28;
            this.flightsPanel.Name = "flightsPanel";
            // 
            // dgvFlights
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(20, 24, 38);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(150, 215, 255);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(20, 24, 38);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(150, 215, 255);
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvFlights.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(28, 32, 48);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(33, 150, 243);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvFlights.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvFlights.AllowUserToAddRows = false;
            this.dgvFlights.AllowUserToDeleteRows = false;
            this.dgvFlights.AllowUserToResizeRows = false;
            this.dgvFlights.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFlights.BackgroundColor = System.Drawing.Color.FromArgb(28, 32, 48);
            this.dgvFlights.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFlights.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvFlights.ColumnHeadersHeight = 38;
            this.dgvFlights.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvFlights.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFlights.EnableHeadersVisualStyles = false;
            this.dgvFlights.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dgvFlights.GridColor = System.Drawing.Color.FromArgb(52, 58, 80);
            this.dgvFlights.MultiSelect = false;
            this.dgvFlights.ReadOnly = true;
            this.dgvFlights.RowHeadersVisible = false;
            this.dgvFlights.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFlights.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.FlightNo,
            this.From,
            this.To,
            this.Time,
            this.Price});
            this.dgvFlights.RowTemplate.Height = 36;
            this.dgvFlights.Name = "dgvFlights";
            // 
            // FlightNo
            // 
            this.FlightNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.FlightNo.HeaderText = "Flight";
            this.FlightNo.ReadOnly = true;
            this.FlightNo.Name = "FlightNo";
            // 
            // From
            // 
            this.From.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.From.HeaderText = "From";
            this.From.ReadOnly = true;
            this.From.Name = "From";
            // 
            // To
            // 
            this.To.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.To.HeaderText = "To";
            this.To.ReadOnly = true;
            this.To.Name = "To";
            // 
            // Time
            // 
            this.Time.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Time.HeaderText = "Time";
            this.Time.ReadOnly = true;
            this.Time.Name = "Time";
            // 
            // Price
            // 
            this.Price.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Price.HeaderText = "Price";
            this.Price.ReadOnly = true;
            this.Price.Name = "Price";
            // 
            // lblFlights
            // 
            this.lblFlights.BackColor = System.Drawing.Color.Transparent;
            this.lblFlights.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFlights.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblFlights.ForeColor = System.Drawing.Color.White;
            this.lblFlights.Height = 40;
            this.lblFlights.Text = "Available Flights";
            this.lblFlights.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFlights.Name = "lblFlights";
            // 
            // seatsPanel
            // 
            this.seatsPanel.Controls.Add(this.seatLayout);
            this.seatsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.seatsPanel.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.seatsPanel.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.seatsPanel.Padding = new System.Windows.Forms.Padding(20, 14, 20, 14);
            this.seatsPanel.Radius = 28;
            this.seatsPanel.Name = "seatsPanel";
            // 
            // seatLayout
            // 
            this.seatLayout.ColumnCount = 1;
            this.seatLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.seatLayout.Controls.Add(this.lblFlightTitle, 0, 0);
            this.seatLayout.Controls.Add(this.legend, 0, 1);
            this.seatLayout.Controls.Add(this.seatMap, 0, 2);
            this.seatLayout.Controls.Add(this.lblSelectedSeat, 0, 3);
            this.seatLayout.Controls.Add(this.seatButtons, 0, 4);
            this.seatLayout.Controls.Add(this.lblStatus, 0, 5);
            this.seatLayout.RowCount = 6;
            this.seatLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.seatLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.seatLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.seatLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.seatLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.seatLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.seatLayout.BackColor = System.Drawing.Color.Transparent;
            this.seatLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.seatLayout.Name = "seatLayout";
            // 
            // lblFlightTitle
            // 
            this.lblFlightTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblFlightTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFlightTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblFlightTitle.ForeColor = System.Drawing.Color.White;
            this.lblFlightTitle.Text = "No flight selected";
            this.lblFlightTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblFlightTitle.Name = "lblFlightTitle";
            // 
            // legend
            // 
            this.legend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.legend.Name = "legend";
            // 
            // seatMap
            // 
            this.seatMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.seatMap.Rows = 8;
            this.seatMap.Name = "seatMap";
            // 
            // lblSelectedSeat
            // 
            this.lblSelectedSeat.BackColor = System.Drawing.Color.Transparent;
            this.lblSelectedSeat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSelectedSeat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSelectedSeat.ForeColor = System.Drawing.Color.White;
            this.lblSelectedSeat.Text = "Selected seat: none";
            this.lblSelectedSeat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSelectedSeat.Name = "lblSelectedSeat";
            // 
            // seatButtons
            // 
            this.seatButtons.ColumnCount = 2;
            this.seatButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.seatButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.seatButtons.Controls.Add(this.btnBook, 0, 0);
            this.seatButtons.Controls.Add(this.btnCancel, 1, 0);
            this.seatButtons.RowCount = 1;
            this.seatButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.seatButtons.BackColor = System.Drawing.Color.Transparent;
            this.seatButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.seatButtons.Name = "seatButtons";
            // 
            // btnBook
            // 
            this.btnBook.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBook.Fill = System.Drawing.Color.FromArgb(46, 160, 90);
            this.btnBook.Glyph = "\u2713";
            this.btnBook.IconBack = System.Drawing.Color.White;
            this.btnBook.IconFore = System.Drawing.Color.FromArgb(46, 160, 90);
            this.btnBook.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.btnBook.Text = "Book Seat";
            this.btnBook.TextColor = System.Drawing.Color.White;
            this.btnBook.Name = "btnBook";
            // 
            // btnCancel
            // 
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.Fill = System.Drawing.Color.FromArgb(214, 66, 66);
            this.btnCancel.Glyph = "\u2715";
            this.btnCancel.IconBack = System.Drawing.Color.White;
            this.btnCancel.IconFore = System.Drawing.Color.FromArgb(214, 66, 66);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(8, 4, 0, 4);
            this.btnCancel.Text = "Cancel Booking";
            this.btnCancel.TextColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(190, 205, 230);
            this.lblStatus.Text = "Select a flight, then choose a seat.";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStatus.Name = "lblStatus";
            // 
            // BookingPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(30, 34, 48);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.OverlayStrength = 1.5F;
            this.Controls.Add(this.topBar);
            this.Controls.Add(this.content);
            this.Name = "BookingPage";
            this.Size = new System.Drawing.Size(1280, 780);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlights)).EndInit();
            this.content.ResumeLayout(false);
            this.flightsPanel.ResumeLayout(false);
            this.seatsPanel.ResumeLayout(false);
            this.seatLayout.ResumeLayout(false);
            this.seatButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal WinFormsApp2.TopBar topBar;
        internal System.Windows.Forms.TableLayoutPanel content;
        internal WinFormsApp2.GlassPanel flightsPanel;
        internal System.Windows.Forms.DataGridView dgvFlights;
        internal System.Windows.Forms.DataGridViewTextBoxColumn FlightNo;
        internal System.Windows.Forms.DataGridViewTextBoxColumn From;
        internal System.Windows.Forms.DataGridViewTextBoxColumn To;
        internal System.Windows.Forms.DataGridViewTextBoxColumn Time;
        internal System.Windows.Forms.DataGridViewTextBoxColumn Price;
        internal System.Windows.Forms.Label lblFlights;
        internal WinFormsApp2.GlassPanel seatsPanel;
        internal System.Windows.Forms.TableLayoutPanel seatLayout;
        internal System.Windows.Forms.Label lblFlightTitle;
        internal WinFormsApp2.Legend legend;
        internal WinFormsApp2.SeatMap seatMap;
        internal System.Windows.Forms.Label lblSelectedSeat;
        internal System.Windows.Forms.TableLayoutPanel seatButtons;
        internal WinFormsApp2.PillButton btnBook;
        internal WinFormsApp2.PillButton btnCancel;
        internal System.Windows.Forms.Label lblStatus;
    }
}
