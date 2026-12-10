namespace AeroBook.Server
{
    partial class ServerForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.refreshTimer = new System.Windows.Forms.Timer(this.components);
            this.mainTable = new System.Windows.Forms.TableLayoutPanel();
            this.leftTable = new System.Windows.Forms.TableLayoutPanel();
            this.lblClientsTitle = new System.Windows.Forms.Label();
            this.lvClients = new System.Windows.Forms.ListView();
            this.colId = new System.Windows.Forms.ColumnHeader();
            this.colUser = new System.Windows.Forms.ColumnHeader();
            this.colAddress = new System.Windows.Forms.ColumnHeader();
            this.colSince = new System.Windows.Forms.ColumnHeader();
            this.colMsgs = new System.Windows.Forms.ColumnHeader();
            this.clientButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnKick = new System.Windows.Forms.Button();
            this.lblClientsHint = new System.Windows.Forms.Label();
            this.lblStressTitle = new System.Windows.Forms.Label();
            this.stressTable = new System.Windows.Forms.TableLayoutPanel();
            this.lblBots = new System.Windows.Forms.Label();
            this.numBots = new System.Windows.Forms.NumericUpDown();
            this.lblAttempts = new System.Windows.Forms.Label();
            this.numAttempts = new System.Windows.Forms.NumericUpDown();
            this.lblFlight = new System.Windows.Forms.Label();
            this.txtFlight = new System.Windows.Forms.TextBox();
            this.chkReset = new System.Windows.Forms.CheckBox();
            this.btnStress = new System.Windows.Forms.Button();
            this.btnCancelStress = new System.Windows.Forms.Button();
            this.progressStress = new System.Windows.Forms.ProgressBar();
            this.lblStressResult = new System.Windows.Forms.Label();
            this.rightTable = new System.Windows.Forms.TableLayoutPanel();
            this.lblLogTitle = new System.Windows.Forms.Label();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.lblSendTitle = new System.Windows.Forms.Label();
            this.sendTable = new System.Windows.Forms.TableLayoutPanel();
            this.txtBroadcast = new System.Windows.Forms.TextBox();
            this.btnNotice = new System.Windows.Forms.Button();
            this.btnChat = new System.Windows.Forms.Button();
            this.lblSendHint = new System.Windows.Forms.Label();
            this.statsTable = new System.Windows.Forms.TableLayoutPanel();
            this.lblStatClients = new System.Windows.Forms.Label();
            this.lblStatClientsCap = new System.Windows.Forms.Label();
            this.lblStatMessages = new System.Windows.Forms.Label();
            this.lblStatMessagesCap = new System.Windows.Forms.Label();
            this.lblStatBooked = new System.Windows.Forms.Label();
            this.lblStatBookedCap = new System.Windows.Forms.Label();
            this.lblStatDenied = new System.Windows.Forms.Label();
            this.lblStatDeniedCap = new System.Windows.Forms.Label();
            this.lblStatSeats = new System.Windows.Forms.Label();
            this.lblStatSeatsCap = new System.Windows.Forms.Label();
            this.topPanel = new System.Windows.Forms.Panel();
            this.lblState = new System.Windows.Forms.Label();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.numPort = new System.Windows.Forms.NumericUpDown();
            this.lblPort = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numBots)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAttempts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            this.mainTable.SuspendLayout();
            this.leftTable.SuspendLayout();
            this.clientButtons.SuspendLayout();
            this.stressTable.SuspendLayout();
            this.rightTable.SuspendLayout();
            this.sendTable.SuspendLayout();
            this.statsTable.SuspendLayout();
            this.topPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // refreshTimer
            // 
            this.refreshTimer.Interval = 1000;
            // 
            // mainTable
            // 
            this.mainTable.ColumnCount = 2;
            this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.mainTable.Controls.Add(this.leftTable, 0, 0);
            this.mainTable.Controls.Add(this.rightTable, 1, 0);
            this.mainTable.RowCount = 1;
            this.mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainTable.BackColor = System.Drawing.Color.Transparent;
            this.mainTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainTable.Location = new System.Drawing.Point(0, 142);
            this.mainTable.Padding = new System.Windows.Forms.Padding(16, 8, 16, 16);
            this.mainTable.Size = new System.Drawing.Size(1120, 578);
            this.mainTable.Name = "mainTable";
            // 
            // leftTable
            // 
            this.leftTable.ColumnCount = 1;
            this.leftTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.leftTable.Controls.Add(this.lblClientsTitle, 0, 0);
            this.leftTable.Controls.Add(this.lvClients, 0, 1);
            this.leftTable.Controls.Add(this.clientButtons, 0, 2);
            this.leftTable.Controls.Add(this.lblStressTitle, 0, 3);
            this.leftTable.Controls.Add(this.stressTable, 0, 4);
            this.leftTable.RowCount = 5;
            this.leftTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.leftTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.leftTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.leftTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.leftTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.leftTable.BackColor = System.Drawing.Color.Transparent;
            this.leftTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftTable.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.leftTable.Name = "leftTable";
            // 
            // lblClientsTitle
            // 
            this.lblClientsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblClientsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblClientsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblClientsTitle.ForeColor = System.Drawing.Color.White;
            this.lblClientsTitle.Text = "Connected clients";
            this.lblClientsTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblClientsTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblClientsTitle.Name = "lblClientsTitle";
            // 
            // lvClients
            // 
            this.lvClients.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colId,
            this.colUser,
            this.colAddress,
            this.colSince,
            this.colMsgs});
            this.lvClients.BackColor = System.Drawing.Color.FromArgb(30, 35, 52);
            this.lvClients.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lvClients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvClients.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lvClients.ForeColor = System.Drawing.Color.FromArgb(225, 232, 245);
            this.lvClients.FullRowSelect = true;
            this.lvClients.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvClients.HideSelection = false;
            this.lvClients.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lvClients.MultiSelect = false;
            this.lvClients.UseCompatibleStateImageBehavior = false;
            this.lvClients.View = System.Windows.Forms.View.Details;
            this.lvClients.Name = "lvClients";
            // 
            // colId
            // 
            this.colId.Text = "#";
            this.colId.Width = 46;
            // 
            // colUser
            // 
            this.colUser.Text = "User";
            this.colUser.Width = 150;
            // 
            // colAddress
            // 
            this.colAddress.Text = "Address";
            this.colAddress.Width = 170;
            // 
            // colSince
            // 
            this.colSince.Text = "Connected";
            this.colSince.Width = 100;
            // 
            // colMsgs
            // 
            this.colMsgs.Text = "Messages";
            this.colMsgs.Width = 90;
            // 
            // clientButtons
            // 
            this.clientButtons.Controls.Add(this.btnKick);
            this.clientButtons.Controls.Add(this.lblClientsHint);
            this.clientButtons.BackColor = System.Drawing.Color.Transparent;
            this.clientButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clientButtons.Margin = new System.Windows.Forms.Padding(0);
            this.clientButtons.Name = "clientButtons";
            // 
            // btnKick
            // 
            this.btnKick.BackColor = System.Drawing.Color.FromArgb(70, 78, 102);
            this.btnKick.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKick.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKick.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnKick.ForeColor = System.Drawing.Color.White;
            this.btnKick.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            this.btnKick.Size = new System.Drawing.Size(190, 34);
            this.btnKick.Text = "Kick selected client";
            this.btnKick.UseVisualStyleBackColor = false;
            this.btnKick.FlatAppearance.BorderSize = 0;
            this.btnKick.Name = "btnKick";
            // 
            // lblClientsHint
            // 
            this.lblClientsHint.BackColor = System.Drawing.Color.Transparent;
            this.lblClientsHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblClientsHint.ForeColor = System.Drawing.Color.FromArgb(150, 165, 195);
            this.lblClientsHint.Text = "Open AeroBook twice and press \"Live server\" > Connect in both.";
            this.lblClientsHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblClientsHint.AutoSize = true;
            this.lblClientsHint.Margin = new System.Windows.Forms.Padding(0, 13, 0, 0);
            this.lblClientsHint.Name = "lblClientsHint";
            // 
            // lblStressTitle
            // 
            this.lblStressTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblStressTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStressTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblStressTitle.ForeColor = System.Drawing.Color.White;
            this.lblStressTitle.Text = "Stress test  (multi-client + synchronization)";
            this.lblStressTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblStressTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblStressTitle.Name = "lblStressTitle";
            // 
            // stressTable
            // 
            this.stressTable.ColumnCount = 7;
            this.stressTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.stressTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.stressTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.stressTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.stressTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.stressTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.stressTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stressTable.Controls.Add(this.lblBots, 0, 0);
            this.stressTable.Controls.Add(this.numBots, 1, 0);
            this.stressTable.Controls.Add(this.lblAttempts, 2, 0);
            this.stressTable.Controls.Add(this.numAttempts, 3, 0);
            this.stressTable.Controls.Add(this.lblFlight, 4, 0);
            this.stressTable.Controls.Add(this.txtFlight, 5, 0);
            this.stressTable.Controls.Add(this.chkReset, 6, 0);
            this.stressTable.Controls.Add(this.btnStress, 0, 1);
            this.stressTable.Controls.Add(this.btnCancelStress, 2, 1);
            this.stressTable.Controls.Add(this.progressStress, 4, 1);
            this.stressTable.Controls.Add(this.lblStressResult, 0, 2);
            this.stressTable.RowCount = 3;
            this.stressTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.stressTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.stressTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stressTable.SetColumnSpan(this.btnStress, 2);
            this.stressTable.SetColumnSpan(this.btnCancelStress, 2);
            this.stressTable.SetColumnSpan(this.progressStress, 3);
            this.stressTable.SetColumnSpan(this.lblStressResult, 7);
            this.stressTable.BackColor = System.Drawing.Color.FromArgb(30, 35, 52);
            this.stressTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stressTable.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.stressTable.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.stressTable.Name = "stressTable";
            // 
            // lblBots
            // 
            this.lblBots.BackColor = System.Drawing.Color.Transparent;
            this.lblBots.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBots.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBots.ForeColor = System.Drawing.Color.FromArgb(150, 165, 195);
            this.lblBots.Text = "Bots";
            this.lblBots.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblBots.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblBots.Name = "lblBots";
            // 
            // numBots
            // 
            this.numBots.BackColor = System.Drawing.Color.FromArgb(30, 35, 52);
            this.numBots.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numBots.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numBots.ForeColor = System.Drawing.Color.White;
            this.numBots.Maximum = new decimal(new int[] { 50, 0, 0, 0});
            this.numBots.Minimum = new decimal(new int[] { 2, 0, 0, 0});
            this.numBots.Value = new decimal(new int[] { 6, 0, 0, 0});
            this.numBots.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.numBots.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.numBots.Name = "numBots";
            // 
            // lblAttempts
            // 
            this.lblAttempts.BackColor = System.Drawing.Color.Transparent;
            this.lblAttempts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAttempts.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAttempts.ForeColor = System.Drawing.Color.FromArgb(150, 165, 195);
            this.lblAttempts.Text = "Attempts each";
            this.lblAttempts.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblAttempts.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblAttempts.Name = "lblAttempts";
            // 
            // numAttempts
            // 
            this.numAttempts.BackColor = System.Drawing.Color.FromArgb(30, 35, 52);
            this.numAttempts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numAttempts.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numAttempts.ForeColor = System.Drawing.Color.White;
            this.numAttempts.Maximum = new decimal(new int[] { 500, 0, 0, 0});
            this.numAttempts.Minimum = new decimal(new int[] { 1, 0, 0, 0});
            this.numAttempts.Value = new decimal(new int[] { 20, 0, 0, 0});
            this.numAttempts.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.numAttempts.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.numAttempts.Name = "numAttempts";
            // 
            // lblFlight
            // 
            this.lblFlight.BackColor = System.Drawing.Color.Transparent;
            this.lblFlight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFlight.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFlight.ForeColor = System.Drawing.Color.FromArgb(150, 165, 195);
            this.lblFlight.Text = "Flight";
            this.lblFlight.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblFlight.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblFlight.Name = "lblFlight";
            // 
            // txtFlight
            // 
            this.txtFlight.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.txtFlight.BackColor = System.Drawing.Color.FromArgb(30, 35, 52);
            this.txtFlight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFlight.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtFlight.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtFlight.ForeColor = System.Drawing.Color.White;
            this.txtFlight.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.txtFlight.MaxLength = 8;
            this.txtFlight.Text = "MS120";
            this.txtFlight.Name = "txtFlight";
            // 
            // chkReset
            // 
            this.chkReset.BackColor = System.Drawing.Color.Transparent;
            this.chkReset.Checked = true;
            this.chkReset.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkReset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkReset.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkReset.ForeColor = System.Drawing.Color.FromArgb(225, 232, 245);
            this.chkReset.Text = "Free all seats first";
            this.chkReset.Name = "chkReset";
            // 
            // btnStress
            // 
            this.btnStress.BackColor = System.Drawing.Color.FromArgb(41, 121, 255);
            this.btnStress.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnStress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStress.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnStress.ForeColor = System.Drawing.Color.White;
            this.btnStress.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.btnStress.Text = "\u25B6  Run stress test";
            this.btnStress.UseVisualStyleBackColor = false;
            this.btnStress.FlatAppearance.BorderSize = 0;
            this.btnStress.Name = "btnStress";
            // 
            // btnCancelStress
            // 
            this.btnCancelStress.BackColor = System.Drawing.Color.FromArgb(214, 66, 66);
            this.btnCancelStress.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelStress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancelStress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelStress.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnCancelStress.ForeColor = System.Drawing.Color.White;
            this.btnCancelStress.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.btnCancelStress.Text = "Cancel";
            this.btnCancelStress.UseVisualStyleBackColor = false;
            this.btnCancelStress.FlatAppearance.BorderSize = 0;
            this.btnCancelStress.Name = "btnCancelStress";
            // 
            // progressStress
            // 
            this.progressStress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.progressStress.Margin = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.progressStress.Name = "progressStress";
            // 
            // lblStressResult
            // 
            this.lblStressResult.BackColor = System.Drawing.Color.Transparent;
            this.lblStressResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStressResult.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStressResult.ForeColor = System.Drawing.Color.FromArgb(150, 165, 195);
            this.lblStressResult.Text = "Bots connect over TCP at the same time and try to book the same seats. The server lock must never give one seat to two bots.";
            this.lblStressResult.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStressResult.UseMnemonic = false;
            this.lblStressResult.Name = "lblStressResult";
            // 
            // rightTable
            // 
            this.rightTable.ColumnCount = 1;
            this.rightTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rightTable.Controls.Add(this.lblLogTitle, 0, 0);
            this.rightTable.Controls.Add(this.txtLog, 0, 1);
            this.rightTable.Controls.Add(this.lblSendTitle, 0, 2);
            this.rightTable.Controls.Add(this.sendTable, 0, 3);
            this.rightTable.Controls.Add(this.lblSendHint, 0, 4);
            this.rightTable.RowCount = 5;
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.rightTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.rightTable.BackColor = System.Drawing.Color.Transparent;
            this.rightTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightTable.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.rightTable.Name = "rightTable";
            // 
            // lblLogTitle
            // 
            this.lblLogTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblLogTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLogTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblLogTitle.ForeColor = System.Drawing.Color.White;
            this.lblLogTitle.Text = "Server log";
            this.lblLogTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblLogTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblLogTitle.Name = "lblLogTitle";
            // 
            // txtLog
            // 
            this.txtLog.BackColor = System.Drawing.Color.FromArgb(16, 19, 30);
            this.txtLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtLog.ForeColor = System.Drawing.Color.FromArgb(170, 220, 170);
            this.txtLog.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.txtLog.Multiline = true;
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.WordWrap = false;
            this.txtLog.Name = "txtLog";
            // 
            // lblSendTitle
            // 
            this.lblSendTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSendTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSendTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblSendTitle.ForeColor = System.Drawing.Color.White;
            this.lblSendTitle.Text = "Send to all connected clients";
            this.lblSendTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblSendTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblSendTitle.Name = "lblSendTitle";
            // 
            // sendTable
            // 
            this.sendTable.ColumnCount = 3;
            this.sendTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.sendTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.sendTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.sendTable.Controls.Add(this.txtBroadcast, 0, 0);
            this.sendTable.Controls.Add(this.btnNotice, 1, 0);
            this.sendTable.Controls.Add(this.btnChat, 2, 0);
            this.sendTable.RowCount = 1;
            this.sendTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.sendTable.BackColor = System.Drawing.Color.Transparent;
            this.sendTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sendTable.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.sendTable.Name = "sendTable";
            // 
            // txtBroadcast
            // 
            this.txtBroadcast.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.txtBroadcast.BackColor = System.Drawing.Color.FromArgb(30, 35, 52);
            this.txtBroadcast.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBroadcast.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtBroadcast.ForeColor = System.Drawing.Color.White;
            this.txtBroadcast.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.txtBroadcast.MaxLength = 200;
            this.txtBroadcast.Name = "txtBroadcast";
            // 
            // btnNotice
            // 
            this.btnNotice.BackColor = System.Drawing.Color.FromArgb(41, 121, 255);
            this.btnNotice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNotice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNotice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNotice.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnNotice.ForeColor = System.Drawing.Color.White;
            this.btnNotice.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.btnNotice.Text = "Announcement";
            this.btnNotice.UseVisualStyleBackColor = false;
            this.btnNotice.FlatAppearance.BorderSize = 0;
            this.btnNotice.Name = "btnNotice";
            // 
            // btnChat
            // 
            this.btnChat.BackColor = System.Drawing.Color.FromArgb(70, 78, 102);
            this.btnChat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChat.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnChat.ForeColor = System.Drawing.Color.White;
            this.btnChat.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.btnChat.Text = "Chat";
            this.btnChat.UseVisualStyleBackColor = false;
            this.btnChat.FlatAppearance.BorderSize = 0;
            this.btnChat.Name = "btnChat";
            // 
            // lblSendHint
            // 
            this.lblSendHint.BackColor = System.Drawing.Color.Transparent;
            this.lblSendHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSendHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSendHint.ForeColor = System.Drawing.Color.FromArgb(150, 165, 195);
            this.lblSendHint.Text = "Announcement = pop-up in every app.  Chat = message in the live chat.";
            this.lblSendHint.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblSendHint.Name = "lblSendHint";
            // 
            // statsTable
            // 
            this.statsTable.ColumnCount = 5;
            this.statsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.statsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.statsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.statsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.statsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.statsTable.Controls.Add(this.lblStatClients, 0, 0);
            this.statsTable.Controls.Add(this.lblStatClientsCap, 0, 1);
            this.statsTable.Controls.Add(this.lblStatMessages, 1, 0);
            this.statsTable.Controls.Add(this.lblStatMessagesCap, 1, 1);
            this.statsTable.Controls.Add(this.lblStatBooked, 2, 0);
            this.statsTable.Controls.Add(this.lblStatBookedCap, 2, 1);
            this.statsTable.Controls.Add(this.lblStatDenied, 3, 0);
            this.statsTable.Controls.Add(this.lblStatDeniedCap, 3, 1);
            this.statsTable.Controls.Add(this.lblStatSeats, 4, 0);
            this.statsTable.Controls.Add(this.lblStatSeatsCap, 4, 1);
            this.statsTable.RowCount = 2;
            this.statsTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.statsTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.statsTable.BackColor = System.Drawing.Color.FromArgb(30, 35, 52);
            this.statsTable.Dock = System.Windows.Forms.DockStyle.Top;
            this.statsTable.Location = new System.Drawing.Point(0, 68);
            this.statsTable.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.statsTable.Size = new System.Drawing.Size(1120, 74);
            this.statsTable.Name = "statsTable";
            // 
            // lblStatClients
            // 
            this.lblStatClients.BackColor = System.Drawing.Color.Transparent;
            this.lblStatClients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatClients.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblStatClients.ForeColor = System.Drawing.Color.FromArgb(41, 171, 255);
            this.lblStatClients.Text = "0";
            this.lblStatClients.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblStatClients.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblStatClients.Name = "lblStatClients";
            // 
            // lblStatClientsCap
            // 
            this.lblStatClientsCap.BackColor = System.Drawing.Color.Transparent;
            this.lblStatClientsCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatClientsCap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatClientsCap.ForeColor = System.Drawing.Color.FromArgb(150, 165, 195);
            this.lblStatClientsCap.Text = "Connected clients";
            this.lblStatClientsCap.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStatClientsCap.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblStatClientsCap.Name = "lblStatClientsCap";
            // 
            // lblStatMessages
            // 
            this.lblStatMessages.BackColor = System.Drawing.Color.Transparent;
            this.lblStatMessages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatMessages.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblStatMessages.ForeColor = System.Drawing.Color.FromArgb(41, 171, 255);
            this.lblStatMessages.Text = "0";
            this.lblStatMessages.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblStatMessages.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblStatMessages.Name = "lblStatMessages";
            // 
            // lblStatMessagesCap
            // 
            this.lblStatMessagesCap.BackColor = System.Drawing.Color.Transparent;
            this.lblStatMessagesCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatMessagesCap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatMessagesCap.ForeColor = System.Drawing.Color.FromArgb(150, 165, 195);
            this.lblStatMessagesCap.Text = "Messages received";
            this.lblStatMessagesCap.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStatMessagesCap.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblStatMessagesCap.Name = "lblStatMessagesCap";
            // 
            // lblStatBooked
            // 
            this.lblStatBooked.BackColor = System.Drawing.Color.Transparent;
            this.lblStatBooked.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatBooked.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblStatBooked.ForeColor = System.Drawing.Color.FromArgb(41, 171, 255);
            this.lblStatBooked.Text = "0";
            this.lblStatBooked.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblStatBooked.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblStatBooked.Name = "lblStatBooked";
            // 
            // lblStatBookedCap
            // 
            this.lblStatBookedCap.BackColor = System.Drawing.Color.Transparent;
            this.lblStatBookedCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatBookedCap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatBookedCap.ForeColor = System.Drawing.Color.FromArgb(150, 165, 195);
            this.lblStatBookedCap.Text = "Bookings accepted";
            this.lblStatBookedCap.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStatBookedCap.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblStatBookedCap.Name = "lblStatBookedCap";
            // 
            // lblStatDenied
            // 
            this.lblStatDenied.BackColor = System.Drawing.Color.Transparent;
            this.lblStatDenied.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatDenied.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblStatDenied.ForeColor = System.Drawing.Color.FromArgb(41, 171, 255);
            this.lblStatDenied.Text = "0";
            this.lblStatDenied.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblStatDenied.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblStatDenied.Name = "lblStatDenied";
            // 
            // lblStatDeniedCap
            // 
            this.lblStatDeniedCap.BackColor = System.Drawing.Color.Transparent;
            this.lblStatDeniedCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatDeniedCap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatDeniedCap.ForeColor = System.Drawing.Color.FromArgb(150, 165, 195);
            this.lblStatDeniedCap.Text = "Bookings denied (seat taken)";
            this.lblStatDeniedCap.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStatDeniedCap.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblStatDeniedCap.Name = "lblStatDeniedCap";
            // 
            // lblStatSeats
            // 
            this.lblStatSeats.BackColor = System.Drawing.Color.Transparent;
            this.lblStatSeats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatSeats.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblStatSeats.ForeColor = System.Drawing.Color.FromArgb(41, 171, 255);
            this.lblStatSeats.Text = "0";
            this.lblStatSeats.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblStatSeats.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblStatSeats.Name = "lblStatSeats";
            // 
            // lblStatSeatsCap
            // 
            this.lblStatSeatsCap.BackColor = System.Drawing.Color.Transparent;
            this.lblStatSeatsCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatSeatsCap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatSeatsCap.ForeColor = System.Drawing.Color.FromArgb(150, 165, 195);
            this.lblStatSeatsCap.Text = "Booked seats (all flights)";
            this.lblStatSeatsCap.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblStatSeatsCap.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblStatSeatsCap.Name = "lblStatSeatsCap";
            // 
            // topPanel
            // 
            this.topPanel.Controls.Add(this.lblState);
            this.topPanel.Controls.Add(this.btnStop);
            this.topPanel.Controls.Add(this.btnStart);
            this.topPanel.Controls.Add(this.numPort);
            this.topPanel.Controls.Add(this.lblPort);
            this.topPanel.Controls.Add(this.lblTitle);
            this.topPanel.BackColor = System.Drawing.Color.FromArgb(16, 19, 30);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Size = new System.Drawing.Size(1120, 68);
            this.topPanel.Name = "topPanel";
            // 
            // lblState
            // 
            this.lblState.BackColor = System.Drawing.Color.Transparent;
            this.lblState.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblState.ForeColor = System.Drawing.Color.FromArgb(255, 138, 128);
            this.lblState.Text = "\u25CF  Stopped";
            this.lblState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblState.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblState.Location = new System.Drawing.Point(760, 0);
            this.lblState.Size = new System.Drawing.Size(340, 68);
            this.lblState.Name = "lblState";
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(214, 66, 66);
            this.btnStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Location = new System.Drawing.Point(620, 16);
            this.btnStop.Size = new System.Drawing.Size(120, 36);
            this.btnStop.Text = "\u25A0  Stop";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.Name = "btnStop";
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(46, 160, 90);
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(490, 16);
            this.btnStart.Size = new System.Drawing.Size(120, 36);
            this.btnStart.Text = "\u25B6  Start";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.Name = "btnStart";
            // 
            // numPort
            // 
            this.numPort.BackColor = System.Drawing.Color.FromArgb(30, 35, 52);
            this.numPort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numPort.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numPort.ForeColor = System.Drawing.Color.White;
            this.numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0});
            this.numPort.Minimum = new decimal(new int[] { 1024, 0, 0, 0});
            this.numPort.Value = new decimal(new int[] { 5050, 0, 0, 0});
            this.numPort.Location = new System.Drawing.Point(380, 20);
            this.numPort.Size = new System.Drawing.Size(96, 30);
            this.numPort.Name = "numPort";
            // 
            // lblPort
            // 
            this.lblPort.BackColor = System.Drawing.Color.Transparent;
            this.lblPort.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPort.ForeColor = System.Drawing.Color.FromArgb(150, 165, 195);
            this.lblPort.Text = "Port";
            this.lblPort.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPort.Location = new System.Drawing.Point(320, 20);
            this.lblPort.Size = new System.Drawing.Size(54, 30);
            this.lblPort.Name = "lblPort";
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Symbol", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Text = "\u2708  AeroBook Server";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Location = new System.Drawing.Point(20, 0);
            this.lblTitle.Size = new System.Drawing.Size(300, 68);
            this.lblTitle.Name = "lblTitle";
            // 
            // ServerForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(22, 26, 40);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(225, 232, 245);
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AeroBook Server";
            this.ClientSize = new System.Drawing.Size(1120, 720);
            this.Controls.Add(this.mainTable);
            this.Controls.Add(this.statsTable);
            this.Controls.Add(this.topPanel);
            this.Name = "ServerForm";
            ((System.ComponentModel.ISupportInitialize)(this.numBots)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAttempts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            this.mainTable.ResumeLayout(false);
            this.leftTable.ResumeLayout(false);
            this.clientButtons.ResumeLayout(false);
            this.clientButtons.PerformLayout();
            this.stressTable.ResumeLayout(false);
            this.rightTable.ResumeLayout(false);
            this.sendTable.ResumeLayout(false);
            this.statsTable.ResumeLayout(false);
            this.topPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Timer refreshTimer;
        internal System.Windows.Forms.TableLayoutPanel mainTable;
        internal System.Windows.Forms.TableLayoutPanel leftTable;
        internal System.Windows.Forms.Label lblClientsTitle;
        internal System.Windows.Forms.ListView lvClients;
        internal System.Windows.Forms.ColumnHeader colId;
        internal System.Windows.Forms.ColumnHeader colUser;
        internal System.Windows.Forms.ColumnHeader colAddress;
        internal System.Windows.Forms.ColumnHeader colSince;
        internal System.Windows.Forms.ColumnHeader colMsgs;
        internal System.Windows.Forms.FlowLayoutPanel clientButtons;
        internal System.Windows.Forms.Button btnKick;
        internal System.Windows.Forms.Label lblClientsHint;
        internal System.Windows.Forms.Label lblStressTitle;
        internal System.Windows.Forms.TableLayoutPanel stressTable;
        internal System.Windows.Forms.Label lblBots;
        internal System.Windows.Forms.NumericUpDown numBots;
        internal System.Windows.Forms.Label lblAttempts;
        internal System.Windows.Forms.NumericUpDown numAttempts;
        internal System.Windows.Forms.Label lblFlight;
        internal System.Windows.Forms.TextBox txtFlight;
        internal System.Windows.Forms.CheckBox chkReset;
        internal System.Windows.Forms.Button btnStress;
        internal System.Windows.Forms.Button btnCancelStress;
        internal System.Windows.Forms.ProgressBar progressStress;
        internal System.Windows.Forms.Label lblStressResult;
        internal System.Windows.Forms.TableLayoutPanel rightTable;
        internal System.Windows.Forms.Label lblLogTitle;
        internal System.Windows.Forms.TextBox txtLog;
        internal System.Windows.Forms.Label lblSendTitle;
        internal System.Windows.Forms.TableLayoutPanel sendTable;
        internal System.Windows.Forms.TextBox txtBroadcast;
        internal System.Windows.Forms.Button btnNotice;
        internal System.Windows.Forms.Button btnChat;
        internal System.Windows.Forms.Label lblSendHint;
        internal System.Windows.Forms.TableLayoutPanel statsTable;
        internal System.Windows.Forms.Label lblStatClients;
        internal System.Windows.Forms.Label lblStatClientsCap;
        internal System.Windows.Forms.Label lblStatMessages;
        internal System.Windows.Forms.Label lblStatMessagesCap;
        internal System.Windows.Forms.Label lblStatBooked;
        internal System.Windows.Forms.Label lblStatBookedCap;
        internal System.Windows.Forms.Label lblStatDenied;
        internal System.Windows.Forms.Label lblStatDeniedCap;
        internal System.Windows.Forms.Label lblStatSeats;
        internal System.Windows.Forms.Label lblStatSeatsCap;
        internal System.Windows.Forms.Panel topPanel;
        internal System.Windows.Forms.Label lblState;
        internal System.Windows.Forms.Button btnStop;
        internal System.Windows.Forms.Button btnStart;
        internal System.Windows.Forms.NumericUpDown numPort;
        internal System.Windows.Forms.Label lblPort;
        internal System.Windows.Forms.Label lblTitle;
    }
}
