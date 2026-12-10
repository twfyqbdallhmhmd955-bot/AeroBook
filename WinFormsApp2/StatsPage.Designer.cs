namespace WinFormsApp2
{
    partial class StatsPage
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
            this.bookingsMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuCancelBooking = new System.Windows.Forms.ToolStripMenuItem();
            this.topBar = new WinFormsApp2.TopBar();
            this.content = new System.Windows.Forms.TableLayoutPanel();
            this.occupancyPanel = new WinFormsApp2.GlassPanel();
            this.barChart = new WinFormsApp2.BarChart();
            this.lblOccupancy = new System.Windows.Forms.Label();
            this.rightTable = new System.Windows.Forms.TableLayoutPanel();
            this.donutPanel = new WinFormsApp2.GlassPanel();
            this.donut = new WinFormsApp2.DonutChart();
            this.lblDonutTitle = new System.Windows.Forms.Label();
            this.bookingsPanel = new WinFormsApp2.GlassPanel();
            this.bookingsHost = new System.Windows.Forms.Panel();
            this.lvBookings = new System.Windows.Forms.ListView();
            this.colRef = new System.Windows.Forms.ColumnHeader();
            this.colPassenger = new System.Windows.Forms.ColumnHeader();
            this.colFlight = new System.Windows.Forms.ColumnHeader();
            this.colSeat = new System.Windows.Forms.ColumnHeader();
            this.colTotal = new System.Windows.Forms.ColumnHeader();
            this.lblBookingsHint = new System.Windows.Forms.Label();
            this.lblKpi = new System.Windows.Forms.Label();
            this.bookingsMenu.SuspendLayout();
            this.content.SuspendLayout();
            this.occupancyPanel.SuspendLayout();
            this.rightTable.SuspendLayout();
            this.donutPanel.SuspendLayout();
            this.bookingsPanel.SuspendLayout();
            this.bookingsHost.SuspendLayout();
            this.SuspendLayout();
            // 
            // bookingsMenu
            // 
            this.bookingsMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuCancelBooking});
            this.bookingsMenu.Size = new System.Drawing.Size(181, 28);
            this.bookingsMenu.Name = "bookingsMenu";
            // 
            // mnuCancelBooking
            // 
            this.mnuCancelBooking.Size = new System.Drawing.Size(180, 24);
            this.mnuCancelBooking.Text = "Cancel this booking";
            this.mnuCancelBooking.Name = "mnuCancelBooking";
            // 
            // topBar
            // 
            this.topBar.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.topBar.BackColor = System.Drawing.Color.Transparent;
            this.topBar.BackGlyph = "\u2190";
            this.topBar.BackText = "Back";
            this.topBar.Location = new System.Drawing.Point(40, 28);
            this.topBar.Size = new System.Drawing.Size(1200, 68);
            this.topBar.Title = "Dashboard  \u00B7  Statistics";
            this.topBar.Name = "topBar";
            // 
            // content
            // 
            this.content.ColumnCount = 2;
            this.content.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.content.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.content.Controls.Add(this.occupancyPanel, 0, 0);
            this.content.Controls.Add(this.rightTable, 1, 0);
            this.content.RowCount = 1;
            this.content.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.content.BackColor = System.Drawing.Color.Transparent;
            this.content.Dock = System.Windows.Forms.DockStyle.Fill;
            this.content.Padding = new System.Windows.Forms.Padding(40, 114, 40, 32);
            this.content.Name = "content";
            // 
            // occupancyPanel
            // 
            this.occupancyPanel.Controls.Add(this.barChart);
            this.occupancyPanel.Controls.Add(this.lblOccupancy);
            this.occupancyPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.occupancyPanel.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.occupancyPanel.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.occupancyPanel.Padding = new System.Windows.Forms.Padding(20, 14, 20, 16);
            this.occupancyPanel.Radius = 28;
            this.occupancyPanel.Name = "occupancyPanel";
            // 
            // barChart
            // 
            this.barChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.barChart.Name = "barChart";
            // 
            // lblOccupancy
            // 
            this.lblOccupancy.BackColor = System.Drawing.Color.Transparent;
            this.lblOccupancy.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOccupancy.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblOccupancy.ForeColor = System.Drawing.Color.White;
            this.lblOccupancy.Height = 36;
            this.lblOccupancy.Text = "Seat occupancy by flight";
            this.lblOccupancy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOccupancy.UseMnemonic = false;
            this.lblOccupancy.Name = "lblOccupancy";
            // 
            // rightTable
            // 
            this.rightTable.ColumnCount = 1;
            this.rightTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rightTable.Controls.Add(this.donutPanel, 0, 0);
            this.rightTable.Controls.Add(this.bookingsPanel, 0, 1);
            this.rightTable.RowCount = 2;
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.rightTable.BackColor = System.Drawing.Color.Transparent;
            this.rightTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightTable.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.rightTable.Name = "rightTable";
            // 
            // donutPanel
            // 
            this.donutPanel.Controls.Add(this.donut);
            this.donutPanel.Controls.Add(this.lblDonutTitle);
            this.donutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.donutPanel.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.donutPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.donutPanel.Padding = new System.Windows.Forms.Padding(20, 14, 20, 16);
            this.donutPanel.Radius = 28;
            this.donutPanel.Name = "donutPanel";
            // 
            // donut
            // 
            this.donut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.donut.Name = "donut";
            // 
            // lblDonutTitle
            // 
            this.lblDonutTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblDonutTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDonutTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblDonutTitle.ForeColor = System.Drawing.Color.White;
            this.lblDonutTitle.Height = 36;
            this.lblDonutTitle.Text = "Seat status";
            this.lblDonutTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDonutTitle.UseMnemonic = false;
            this.lblDonutTitle.Name = "lblDonutTitle";
            // 
            // bookingsPanel
            // 
            this.bookingsPanel.Controls.Add(this.bookingsHost);
            this.bookingsPanel.Controls.Add(this.lblKpi);
            this.bookingsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bookingsPanel.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.bookingsPanel.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.bookingsPanel.Padding = new System.Windows.Forms.Padding(20, 14, 20, 16);
            this.bookingsPanel.Radius = 28;
            this.bookingsPanel.Name = "bookingsPanel";
            // 
            // bookingsHost
            // 
            this.bookingsHost.Controls.Add(this.lvBookings);
            this.bookingsHost.Controls.Add(this.lblBookingsHint);
            this.bookingsHost.BackColor = System.Drawing.Color.Transparent;
            this.bookingsHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bookingsHost.Name = "bookingsHost";
            // 
            // lvBookings
            // 
            this.lvBookings.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colRef,
            this.colPassenger,
            this.colFlight,
            this.colSeat,
            this.colTotal});
            this.lvBookings.BackColor = System.Drawing.Color.FromArgb(28, 32, 48);
            this.lvBookings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lvBookings.ContextMenuStrip = this.bookingsMenu;
            this.lvBookings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvBookings.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lvBookings.ForeColor = System.Drawing.Color.White;
            this.lvBookings.FullRowSelect = true;
            this.lvBookings.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvBookings.HideSelection = false;
            this.lvBookings.MultiSelect = false;
            this.lvBookings.UseCompatibleStateImageBehavior = false;
            this.lvBookings.View = System.Windows.Forms.View.Details;
            this.lvBookings.Name = "lvBookings";
            // 
            // colRef
            // 
            this.colRef.Text = "Ref";
            this.colRef.Width = 90;
            // 
            // colPassenger
            // 
            this.colPassenger.Text = "Passenger";
            this.colPassenger.Width = 120;
            // 
            // colFlight
            // 
            this.colFlight.Text = "Flight";
            this.colFlight.Width = 70;
            // 
            // colSeat
            // 
            this.colSeat.Text = "Seat";
            this.colSeat.Width = 50;
            // 
            // colTotal
            // 
            this.colTotal.Text = "Total";
            this.colTotal.Width = 60;
            // 
            // lblBookingsHint
            // 
            this.lblBookingsHint.BackColor = System.Drawing.Color.Transparent;
            this.lblBookingsHint.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblBookingsHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBookingsHint.ForeColor = System.Drawing.Color.FromArgb(150, 165, 195);
            this.lblBookingsHint.Height = 24;
            this.lblBookingsHint.Text = "Right-click a booking to cancel it (or press Delete)";
            this.lblBookingsHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBookingsHint.Name = "lblBookingsHint";
            // 
            // lblKpi
            // 
            this.lblKpi.BackColor = System.Drawing.Color.Transparent;
            this.lblKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKpi.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblKpi.ForeColor = System.Drawing.Color.White;
            this.lblKpi.Height = 36;
            this.lblKpi.Text = "My bookings";
            this.lblKpi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKpi.UseMnemonic = false;
            this.lblKpi.Name = "lblKpi";
            // 
            // StatsPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(30, 34, 48);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.OverlayStrength = 1.5F;
            this.Controls.Add(this.topBar);
            this.Controls.Add(this.content);
            this.Name = "StatsPage";
            this.Size = new System.Drawing.Size(1280, 780);
            this.bookingsMenu.ResumeLayout(false);
            this.content.ResumeLayout(false);
            this.occupancyPanel.ResumeLayout(false);
            this.rightTable.ResumeLayout(false);
            this.donutPanel.ResumeLayout(false);
            this.bookingsPanel.ResumeLayout(false);
            this.bookingsHost.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.ContextMenuStrip bookingsMenu;
        internal System.Windows.Forms.ToolStripMenuItem mnuCancelBooking;
        internal WinFormsApp2.TopBar topBar;
        internal System.Windows.Forms.TableLayoutPanel content;
        internal WinFormsApp2.GlassPanel occupancyPanel;
        internal WinFormsApp2.BarChart barChart;
        internal System.Windows.Forms.Label lblOccupancy;
        internal System.Windows.Forms.TableLayoutPanel rightTable;
        internal WinFormsApp2.GlassPanel donutPanel;
        internal WinFormsApp2.DonutChart donut;
        internal System.Windows.Forms.Label lblDonutTitle;
        internal WinFormsApp2.GlassPanel bookingsPanel;
        internal System.Windows.Forms.Panel bookingsHost;
        internal System.Windows.Forms.ListView lvBookings;
        internal System.Windows.Forms.ColumnHeader colRef;
        internal System.Windows.Forms.ColumnHeader colPassenger;
        internal System.Windows.Forms.ColumnHeader colFlight;
        internal System.Windows.Forms.ColumnHeader colSeat;
        internal System.Windows.Forms.ColumnHeader colTotal;
        internal System.Windows.Forms.Label lblBookingsHint;
        internal System.Windows.Forms.Label lblKpi;
    }
}
