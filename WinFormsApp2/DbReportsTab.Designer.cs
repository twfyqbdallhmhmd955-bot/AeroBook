namespace WinFormsApp2
{
    partial class DbReportsTab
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
            this.contentTable = new System.Windows.Forms.TableLayoutPanel();
            this.cardsTable = new System.Windows.Forms.TableLayoutPanel();
            this.statCard1 = new WinFormsApp2.GlassPanel();
            this.lblStatBookingsCap = new System.Windows.Forms.Label();
            this.lblStatBookings = new System.Windows.Forms.Label();
            this.statCard2 = new WinFormsApp2.GlassPanel();
            this.lblStatRevenueCap = new System.Windows.Forms.Label();
            this.lblStatRevenue = new System.Windows.Forms.Label();
            this.statCard3 = new WinFormsApp2.GlassPanel();
            this.lblStatAverageCap = new System.Windows.Forms.Label();
            this.lblStatAverage = new System.Windows.Forms.Label();
            this.statCard4 = new WinFormsApp2.GlassPanel();
            this.lblStatTopCap = new System.Windows.Forms.Label();
            this.lblStatTop = new System.Windows.Forms.Label();
            this.statCard5 = new WinFormsApp2.GlassPanel();
            this.lblStatUnpaidCap = new System.Windows.Forms.Label();
            this.lblStatUnpaid = new System.Windows.Forms.Label();
            this.chartsTable = new System.Windows.Forms.TableLayoutPanel();
            this.barPanel = new WinFormsApp2.GlassPanel();
            this.barChart = new WinFormsApp2.BarChart();
            this.lblBarTitle = new System.Windows.Forms.Label();
            this.donutPanel = new WinFormsApp2.GlassPanel();
            this.donut = new WinFormsApp2.DonutChart();
            this.lblDonutTitle = new System.Windows.Forms.Label();
            this.exportPanel = new WinFormsApp2.GlassPanel();
            this.exportTable = new System.Windows.Forms.TableLayoutPanel();
            this.btnExport = new WinFormsApp2.PillButton();
            this.exportInfo = new System.Windows.Forms.Panel();
            this.progressExport = new System.Windows.Forms.ProgressBar();
            this.lblExport = new System.Windows.Forms.Label();
            this.btnCancelExport = new WinFormsApp2.PillButton();
            this.btnOpenFolder = new WinFormsApp2.PillButton();
            this.contentTable.SuspendLayout();
            this.cardsTable.SuspendLayout();
            this.statCard1.SuspendLayout();
            this.statCard2.SuspendLayout();
            this.statCard3.SuspendLayout();
            this.statCard4.SuspendLayout();
            this.statCard5.SuspendLayout();
            this.chartsTable.SuspendLayout();
            this.barPanel.SuspendLayout();
            this.donutPanel.SuspendLayout();
            this.exportPanel.SuspendLayout();
            this.exportTable.SuspendLayout();
            this.exportInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // contentTable
            // 
            this.contentTable.ColumnCount = 1;
            this.contentTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.contentTable.Controls.Add(this.cardsTable, 0, 0);
            this.contentTable.Controls.Add(this.chartsTable, 0, 1);
            this.contentTable.Controls.Add(this.exportPanel, 0, 2);
            this.contentTable.RowCount = 3;
            this.contentTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84F));
            this.contentTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.contentTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 74F));
            this.contentTable.BackColor = System.Drawing.Color.Transparent;
            this.contentTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentTable.Name = "contentTable";
            // 
            // cardsTable
            // 
            this.cardsTable.ColumnCount = 5;
            this.cardsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.cardsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.cardsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.cardsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.cardsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.cardsTable.Controls.Add(this.statCard1, 0, 0);
            this.cardsTable.Controls.Add(this.statCard2, 1, 0);
            this.cardsTable.Controls.Add(this.statCard3, 2, 0);
            this.cardsTable.Controls.Add(this.statCard4, 3, 0);
            this.cardsTable.Controls.Add(this.statCard5, 4, 0);
            this.cardsTable.RowCount = 1;
            this.cardsTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardsTable.BackColor = System.Drawing.Color.Transparent;
            this.cardsTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardsTable.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardsTable.Name = "cardsTable";
            // 
            // statCard1
            // 
            this.statCard1.Controls.Add(this.lblStatBookingsCap);
            this.statCard1.Controls.Add(this.lblStatBookings);
            this.statCard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statCard1.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.statCard1.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.statCard1.Padding = new System.Windows.Forms.Padding(16, 8, 16, 6);
            this.statCard1.Radius = 20;
            this.statCard1.Name = "statCard1";
            // 
            // lblStatBookingsCap
            // 
            this.lblStatBookingsCap.BackColor = System.Drawing.Color.Transparent;
            this.lblStatBookingsCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatBookingsCap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatBookingsCap.ForeColor = System.Drawing.Color.FromArgb(170, 185, 215);
            this.lblStatBookingsCap.Text = "Bookings";
            this.lblStatBookingsCap.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStatBookingsCap.UseMnemonic = false;
            this.lblStatBookingsCap.Name = "lblStatBookingsCap";
            // 
            // lblStatBookings
            // 
            this.lblStatBookings.BackColor = System.Drawing.Color.Transparent;
            this.lblStatBookings.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatBookings.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblStatBookings.ForeColor = System.Drawing.Color.FromArgb(41, 171, 255);
            this.lblStatBookings.Height = 36;
            this.lblStatBookings.Text = "-";
            this.lblStatBookings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatBookings.UseMnemonic = false;
            this.lblStatBookings.Name = "lblStatBookings";
            // 
            // statCard2
            // 
            this.statCard2.Controls.Add(this.lblStatRevenueCap);
            this.statCard2.Controls.Add(this.lblStatRevenue);
            this.statCard2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statCard2.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.statCard2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.statCard2.Padding = new System.Windows.Forms.Padding(16, 8, 16, 6);
            this.statCard2.Radius = 20;
            this.statCard2.Name = "statCard2";
            // 
            // lblStatRevenueCap
            // 
            this.lblStatRevenueCap.BackColor = System.Drawing.Color.Transparent;
            this.lblStatRevenueCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatRevenueCap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatRevenueCap.ForeColor = System.Drawing.Color.FromArgb(170, 185, 215);
            this.lblStatRevenueCap.Text = "Revenue (paid)";
            this.lblStatRevenueCap.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStatRevenueCap.UseMnemonic = false;
            this.lblStatRevenueCap.Name = "lblStatRevenueCap";
            // 
            // lblStatRevenue
            // 
            this.lblStatRevenue.BackColor = System.Drawing.Color.Transparent;
            this.lblStatRevenue.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatRevenue.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblStatRevenue.ForeColor = System.Drawing.Color.FromArgb(41, 171, 255);
            this.lblStatRevenue.Height = 36;
            this.lblStatRevenue.Text = "-";
            this.lblStatRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatRevenue.UseMnemonic = false;
            this.lblStatRevenue.Name = "lblStatRevenue";
            // 
            // statCard3
            // 
            this.statCard3.Controls.Add(this.lblStatAverageCap);
            this.statCard3.Controls.Add(this.lblStatAverage);
            this.statCard3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statCard3.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.statCard3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.statCard3.Padding = new System.Windows.Forms.Padding(16, 8, 16, 6);
            this.statCard3.Radius = 20;
            this.statCard3.Name = "statCard3";
            // 
            // lblStatAverageCap
            // 
            this.lblStatAverageCap.BackColor = System.Drawing.Color.Transparent;
            this.lblStatAverageCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatAverageCap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatAverageCap.ForeColor = System.Drawing.Color.FromArgb(170, 185, 215);
            this.lblStatAverageCap.Text = "Average ticket";
            this.lblStatAverageCap.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStatAverageCap.UseMnemonic = false;
            this.lblStatAverageCap.Name = "lblStatAverageCap";
            // 
            // lblStatAverage
            // 
            this.lblStatAverage.BackColor = System.Drawing.Color.Transparent;
            this.lblStatAverage.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatAverage.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblStatAverage.ForeColor = System.Drawing.Color.FromArgb(41, 171, 255);
            this.lblStatAverage.Height = 36;
            this.lblStatAverage.Text = "-";
            this.lblStatAverage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatAverage.UseMnemonic = false;
            this.lblStatAverage.Name = "lblStatAverage";
            // 
            // statCard4
            // 
            this.statCard4.Controls.Add(this.lblStatTopCap);
            this.statCard4.Controls.Add(this.lblStatTop);
            this.statCard4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statCard4.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.statCard4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.statCard4.Padding = new System.Windows.Forms.Padding(16, 8, 16, 6);
            this.statCard4.Radius = 20;
            this.statCard4.Name = "statCard4";
            // 
            // lblStatTopCap
            // 
            this.lblStatTopCap.BackColor = System.Drawing.Color.Transparent;
            this.lblStatTopCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatTopCap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatTopCap.ForeColor = System.Drawing.Color.FromArgb(170, 185, 215);
            this.lblStatTopCap.Text = "Top flight";
            this.lblStatTopCap.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStatTopCap.UseMnemonic = false;
            this.lblStatTopCap.Name = "lblStatTopCap";
            // 
            // lblStatTop
            // 
            this.lblStatTop.BackColor = System.Drawing.Color.Transparent;
            this.lblStatTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatTop.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblStatTop.ForeColor = System.Drawing.Color.FromArgb(41, 171, 255);
            this.lblStatTop.Height = 36;
            this.lblStatTop.Text = "-";
            this.lblStatTop.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatTop.UseMnemonic = false;
            this.lblStatTop.Name = "lblStatTop";
            // 
            // statCard5
            // 
            this.statCard5.Controls.Add(this.lblStatUnpaidCap);
            this.statCard5.Controls.Add(this.lblStatUnpaid);
            this.statCard5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statCard5.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.statCard5.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.statCard5.Padding = new System.Windows.Forms.Padding(16, 8, 16, 6);
            this.statCard5.Radius = 20;
            this.statCard5.Name = "statCard5";
            // 
            // lblStatUnpaidCap
            // 
            this.lblStatUnpaidCap.BackColor = System.Drawing.Color.Transparent;
            this.lblStatUnpaidCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatUnpaidCap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatUnpaidCap.ForeColor = System.Drawing.Color.FromArgb(170, 185, 215);
            this.lblStatUnpaidCap.Text = "Pay at airport";
            this.lblStatUnpaidCap.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStatUnpaidCap.UseMnemonic = false;
            this.lblStatUnpaidCap.Name = "lblStatUnpaidCap";
            // 
            // lblStatUnpaid
            // 
            this.lblStatUnpaid.BackColor = System.Drawing.Color.Transparent;
            this.lblStatUnpaid.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatUnpaid.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblStatUnpaid.ForeColor = System.Drawing.Color.FromArgb(41, 171, 255);
            this.lblStatUnpaid.Height = 36;
            this.lblStatUnpaid.Text = "-";
            this.lblStatUnpaid.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatUnpaid.UseMnemonic = false;
            this.lblStatUnpaid.Name = "lblStatUnpaid";
            // 
            // chartsTable
            // 
            this.chartsTable.ColumnCount = 2;
            this.chartsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.chartsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.chartsTable.Controls.Add(this.barPanel, 0, 0);
            this.chartsTable.Controls.Add(this.donutPanel, 1, 0);
            this.chartsTable.RowCount = 1;
            this.chartsTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.chartsTable.BackColor = System.Drawing.Color.Transparent;
            this.chartsTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartsTable.Margin = new System.Windows.Forms.Padding(0);
            this.chartsTable.Name = "chartsTable";
            // 
            // barPanel
            // 
            this.barPanel.Controls.Add(this.barChart);
            this.barPanel.Controls.Add(this.lblBarTitle);
            this.barPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.barPanel.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.barPanel.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.barPanel.Padding = new System.Windows.Forms.Padding(20, 14, 20, 16);
            this.barPanel.Radius = 28;
            this.barPanel.Name = "barPanel";
            // 
            // barChart
            // 
            this.barChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.barChart.Name = "barChart";
            // 
            // lblBarTitle
            // 
            this.lblBarTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblBarTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBarTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBarTitle.ForeColor = System.Drawing.Color.White;
            this.lblBarTitle.Height = 36;
            this.lblBarTitle.Text = "Busiest flights (seat occupancy %)";
            this.lblBarTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBarTitle.UseMnemonic = false;
            this.lblBarTitle.Name = "lblBarTitle";
            // 
            // donutPanel
            // 
            this.donutPanel.Controls.Add(this.donut);
            this.donutPanel.Controls.Add(this.lblDonutTitle);
            this.donutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.donutPanel.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.donutPanel.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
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
            this.lblDonutTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDonutTitle.ForeColor = System.Drawing.Color.White;
            this.lblDonutTitle.Height = 36;
            this.lblDonutTitle.Text = "Overall seat occupancy";
            this.lblDonutTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDonutTitle.UseMnemonic = false;
            this.lblDonutTitle.Name = "lblDonutTitle";
            // 
            // exportPanel
            // 
            this.exportPanel.Controls.Add(this.exportTable);
            this.exportPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.exportPanel.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.exportPanel.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.exportPanel.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.exportPanel.Radius = 20;
            this.exportPanel.Name = "exportPanel";
            // 
            // exportTable
            // 
            this.exportTable.ColumnCount = 4;
            this.exportTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.exportTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.exportTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.exportTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.exportTable.Controls.Add(this.btnExport, 0, 0);
            this.exportTable.Controls.Add(this.exportInfo, 1, 0);
            this.exportTable.Controls.Add(this.btnCancelExport, 2, 0);
            this.exportTable.Controls.Add(this.btnOpenFolder, 3, 0);
            this.exportTable.RowCount = 1;
            this.exportTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.exportTable.BackColor = System.Drawing.Color.Transparent;
            this.exportTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.exportTable.Name = "exportTable";
            // 
            // btnExport
            // 
            this.btnExport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnExport.Fill = System.Drawing.Color.FromArgb(41, 171, 255);
            this.btnExport.Glyph = "\u2193";
            this.btnExport.IconBack = System.Drawing.Color.White;
            this.btnExport.IconFore = System.Drawing.Color.Black;
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 4, 10, 4);
            this.btnExport.Text = "Export boarding passes";
            this.btnExport.TextColor = System.Drawing.Color.FromArgb(10, 20, 40);
            this.btnExport.Name = "btnExport";
            // 
            // exportInfo
            // 
            this.exportInfo.Controls.Add(this.progressExport);
            this.exportInfo.Controls.Add(this.lblExport);
            this.exportInfo.BackColor = System.Drawing.Color.Transparent;
            this.exportInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.exportInfo.Margin = new System.Windows.Forms.Padding(4, 2, 10, 2);
            this.exportInfo.Name = "exportInfo";
            // 
            // progressExport
            // 
            this.progressExport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.progressExport.Name = "progressExport";
            // 
            // lblExport
            // 
            this.lblExport.BackColor = System.Drawing.Color.Transparent;
            this.lblExport.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblExport.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblExport.ForeColor = System.Drawing.Color.FromArgb(190, 205, 230);
            this.lblExport.Height = 22;
            this.lblExport.Text = "Creates one PNG boarding pass per booking (runs in the background).";
            this.lblExport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblExport.UseMnemonic = false;
            this.lblExport.Name = "lblExport";
            // 
            // btnCancelExport
            // 
            this.btnCancelExport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancelExport.Fill = System.Drawing.Color.FromArgb(214, 66, 66);
            this.btnCancelExport.Margin = new System.Windows.Forms.Padding(0, 4, 6, 4);
            this.btnCancelExport.ShowIcon = false;
            this.btnCancelExport.Text = "Cancel";
            this.btnCancelExport.TextColor = System.Drawing.Color.White;
            this.btnCancelExport.Name = "btnCancelExport";
            // 
            // btnOpenFolder
            // 
            this.btnOpenFolder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOpenFolder.Fill = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.btnOpenFolder.Margin = new System.Windows.Forms.Padding(6, 4, 0, 4);
            this.btnOpenFolder.ShowIcon = false;
            this.btnOpenFolder.Text = "Open folder";
            this.btnOpenFolder.TextColor = System.Drawing.Color.White;
            this.btnOpenFolder.Name = "btnOpenFolder";
            // 
            // DbReportsTab
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Controls.Add(this.contentTable);
            this.Name = "DbReportsTab";
            this.Size = new System.Drawing.Size(1144, 622);
            this.contentTable.ResumeLayout(false);
            this.cardsTable.ResumeLayout(false);
            this.statCard1.ResumeLayout(false);
            this.statCard2.ResumeLayout(false);
            this.statCard3.ResumeLayout(false);
            this.statCard4.ResumeLayout(false);
            this.statCard5.ResumeLayout(false);
            this.chartsTable.ResumeLayout(false);
            this.barPanel.ResumeLayout(false);
            this.donutPanel.ResumeLayout(false);
            this.exportPanel.ResumeLayout(false);
            this.exportTable.ResumeLayout(false);
            this.exportInfo.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.TableLayoutPanel contentTable;
        internal System.Windows.Forms.TableLayoutPanel cardsTable;
        internal WinFormsApp2.GlassPanel statCard1;
        internal System.Windows.Forms.Label lblStatBookingsCap;
        internal System.Windows.Forms.Label lblStatBookings;
        internal WinFormsApp2.GlassPanel statCard2;
        internal System.Windows.Forms.Label lblStatRevenueCap;
        internal System.Windows.Forms.Label lblStatRevenue;
        internal WinFormsApp2.GlassPanel statCard3;
        internal System.Windows.Forms.Label lblStatAverageCap;
        internal System.Windows.Forms.Label lblStatAverage;
        internal WinFormsApp2.GlassPanel statCard4;
        internal System.Windows.Forms.Label lblStatTopCap;
        internal System.Windows.Forms.Label lblStatTop;
        internal WinFormsApp2.GlassPanel statCard5;
        internal System.Windows.Forms.Label lblStatUnpaidCap;
        internal System.Windows.Forms.Label lblStatUnpaid;
        internal System.Windows.Forms.TableLayoutPanel chartsTable;
        internal WinFormsApp2.GlassPanel barPanel;
        internal WinFormsApp2.BarChart barChart;
        internal System.Windows.Forms.Label lblBarTitle;
        internal WinFormsApp2.GlassPanel donutPanel;
        internal WinFormsApp2.DonutChart donut;
        internal System.Windows.Forms.Label lblDonutTitle;
        internal WinFormsApp2.GlassPanel exportPanel;
        internal System.Windows.Forms.TableLayoutPanel exportTable;
        internal WinFormsApp2.PillButton btnExport;
        internal System.Windows.Forms.Panel exportInfo;
        internal System.Windows.Forms.ProgressBar progressExport;
        internal System.Windows.Forms.Label lblExport;
        internal WinFormsApp2.PillButton btnCancelExport;
        internal WinFormsApp2.PillButton btnOpenFolder;
    }
}
