namespace WinFormsApp2
{
    partial class LiveServerForm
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
            this.root = new WinFormsApp2.SkyPanel();
            this.mainTable = new System.Windows.Forms.TableLayoutPanel();
            this.connPanel = new WinFormsApp2.GlassPanel();
            this.connTable = new System.Windows.Forms.TableLayoutPanel();
            this.lblConnTitle = new System.Windows.Forms.Label();
            this.lblHost = new System.Windows.Forms.Label();
            this.lblPort = new System.Windows.Forms.Label();
            this.boxHost = new WinFormsApp2.GlassPanel();
            this.txtHost = new System.Windows.Forms.TextBox();
            this.boxPort = new WinFormsApp2.GlassPanel();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.btnConnect = new WinFormsApp2.PillButton();
            this.btnDisconnect = new WinFormsApp2.PillButton();
            this.lblNetStatus = new System.Windows.Forms.Label();
            this.progressConnect = new System.Windows.Forms.ProgressBar();
            this.usersPanel = new WinFormsApp2.GlassPanel();
            this.lstUsers = new System.Windows.Forms.ListBox();
            this.lblUsersTitle = new System.Windows.Forms.Label();
            this.logPanel = new WinFormsApp2.GlassPanel();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.lblLogTitle = new System.Windows.Forms.Label();
            this.chatPanel = new WinFormsApp2.GlassPanel();
            this.rtbChat = new System.Windows.Forms.RichTextBox();
            this.chatBar = new System.Windows.Forms.TableLayoutPanel();
            this.boxChat = new WinFormsApp2.GlassPanel();
            this.txtChat = new System.Windows.Forms.TextBox();
            this.btnSend = new WinFormsApp2.PillButton();
            this.lblChatTitle = new System.Windows.Forms.Label();
            this.root.SuspendLayout();
            this.mainTable.SuspendLayout();
            this.connPanel.SuspendLayout();
            this.connTable.SuspendLayout();
            this.boxHost.SuspendLayout();
            this.boxPort.SuspendLayout();
            this.usersPanel.SuspendLayout();
            this.logPanel.SuspendLayout();
            this.chatPanel.SuspendLayout();
            this.chatBar.SuspendLayout();
            this.boxChat.SuspendLayout();
            this.SuspendLayout();
            // 
            // root
            // 
            this.root.Controls.Add(this.mainTable);
            this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.Location = new System.Drawing.Point(0, 0);
            this.root.OverlayStrength = 1.5F;
            this.root.Padding = new System.Windows.Forms.Padding(20, 16, 20, 20);
            this.root.Size = new System.Drawing.Size(960, 640);
            this.root.Name = "root";
            // 
            // mainTable
            // 
            this.mainTable.ColumnCount = 2;
            this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.mainTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.mainTable.Controls.Add(this.connPanel, 0, 0);
            this.mainTable.Controls.Add(this.usersPanel, 0, 1);
            this.mainTable.Controls.Add(this.logPanel, 0, 2);
            this.mainTable.Controls.Add(this.chatPanel, 1, 0);
            this.mainTable.RowCount = 3;
            this.mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.mainTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.mainTable.SetRowSpan(this.chatPanel, 3);
            this.mainTable.BackColor = System.Drawing.Color.Transparent;
            this.mainTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainTable.Name = "mainTable";
            // 
            // connPanel
            // 
            this.connPanel.Controls.Add(this.connTable);
            this.connPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.connPanel.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.connPanel.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            this.connPanel.Padding = new System.Windows.Forms.Padding(18, 10, 18, 10);
            this.connPanel.Radius = 28;
            this.connPanel.Name = "connPanel";
            // 
            // connTable
            // 
            this.connTable.ColumnCount = 2;
            this.connTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64F));
            this.connTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.connTable.Controls.Add(this.lblConnTitle, 0, 0);
            this.connTable.Controls.Add(this.lblHost, 0, 1);
            this.connTable.Controls.Add(this.lblPort, 1, 1);
            this.connTable.Controls.Add(this.boxHost, 0, 2);
            this.connTable.Controls.Add(this.boxPort, 1, 2);
            this.connTable.Controls.Add(this.btnConnect, 0, 3);
            this.connTable.Controls.Add(this.btnDisconnect, 1, 3);
            this.connTable.Controls.Add(this.lblNetStatus, 0, 4);
            this.connTable.Controls.Add(this.progressConnect, 0, 5);
            this.connTable.RowCount = 6;
            this.connTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.connTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.connTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.connTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.connTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.connTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.connTable.SetColumnSpan(this.lblConnTitle, 2);
            this.connTable.SetColumnSpan(this.lblNetStatus, 2);
            this.connTable.SetColumnSpan(this.progressConnect, 2);
            this.connTable.BackColor = System.Drawing.Color.Transparent;
            this.connTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.connTable.Name = "connTable";
            // 
            // lblConnTitle
            // 
            this.lblConnTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblConnTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConnTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblConnTitle.ForeColor = System.Drawing.Color.White;
            this.lblConnTitle.Text = "Connection";
            this.lblConnTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblConnTitle.UseMnemonic = false;
            this.lblConnTitle.Name = "lblConnTitle";
            // 
            // lblHost
            // 
            this.lblHost.BackColor = System.Drawing.Color.Transparent;
            this.lblHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHost.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHost.ForeColor = System.Drawing.Color.White;
            this.lblHost.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblHost.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblHost.Text = "Server address";
            this.lblHost.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblHost.Name = "lblHost";
            // 
            // lblPort
            // 
            this.lblPort.BackColor = System.Drawing.Color.Transparent;
            this.lblPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPort.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPort.ForeColor = System.Drawing.Color.White;
            this.lblPort.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblPort.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblPort.Text = "Port";
            this.lblPort.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblPort.Name = "lblPort";
            // 
            // boxHost
            // 
            this.boxHost.Controls.Add(this.txtHost);
            this.boxHost.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxHost.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxHost.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.boxHost.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
            this.boxHost.Radius = 14;
            this.boxHost.Name = "boxHost";
            // 
            // txtHost
            // 
            this.txtHost.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtHost.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtHost.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtHost.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtHost.ForeColor = System.Drawing.Color.White;
            this.txtHost.MaxLength = 60;
            this.txtHost.Text = "127.0.0.1";
            this.txtHost.Name = "txtHost";
            // 
            // boxPort
            // 
            this.boxPort.Controls.Add(this.txtPort);
            this.boxPort.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxPort.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxPort.Margin = new System.Windows.Forms.Padding(8, 0, 0, 4);
            this.boxPort.Padding = new System.Windows.Forms.Padding(14, 10, 14, 0);
            this.boxPort.Radius = 14;
            this.boxPort.Name = "boxPort";
            // 
            // txtPort
            // 
            this.txtPort.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtPort.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPort.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtPort.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPort.ForeColor = System.Drawing.Color.White;
            this.txtPort.MaxLength = 5;
            this.txtPort.Text = "5050";
            this.txtPort.Name = "txtPort";
            // 
            // btnConnect
            // 
            this.btnConnect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnConnect.Fill = System.Drawing.Color.FromArgb(46, 160, 90);
            this.btnConnect.Glyph = "\u21C4";
            this.btnConnect.IconBack = System.Drawing.Color.White;
            this.btnConnect.IconFore = System.Drawing.Color.FromArgb(46, 160, 90);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(0, 6, 8, 4);
            this.btnConnect.Text = "Connect";
            this.btnConnect.TextColor = System.Drawing.Color.White;
            this.btnConnect.Name = "btnConnect";
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDisconnect.Fill = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.btnDisconnect.Margin = new System.Windows.Forms.Padding(8, 6, 0, 4);
            this.btnDisconnect.ShowIcon = false;
            this.btnDisconnect.Text = "Disconnect";
            this.btnDisconnect.TextColor = System.Drawing.Color.White;
            this.btnDisconnect.Name = "btnDisconnect";
            // 
            // lblNetStatus
            // 
            this.lblNetStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblNetStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNetStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblNetStatus.ForeColor = System.Drawing.Color.FromArgb(255, 190, 120);
            this.lblNetStatus.Margin = new System.Windows.Forms.Padding(0);
            this.lblNetStatus.Text = "\u25CF  Offline";
            this.lblNetStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNetStatus.UseMnemonic = false;
            this.lblNetStatus.Name = "lblNetStatus";
            // 
            // progressConnect
            // 
            this.progressConnect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.progressConnect.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.progressConnect.MarqueeAnimationSpeed = 25;
            this.progressConnect.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressConnect.Visible = false;
            this.progressConnect.Name = "progressConnect";
            // 
            // usersPanel
            // 
            this.usersPanel.Controls.Add(this.lstUsers);
            this.usersPanel.Controls.Add(this.lblUsersTitle);
            this.usersPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.usersPanel.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.usersPanel.Margin = new System.Windows.Forms.Padding(0, 8, 8, 8);
            this.usersPanel.Padding = new System.Windows.Forms.Padding(18, 10, 18, 14);
            this.usersPanel.Radius = 28;
            this.usersPanel.Name = "usersPanel";
            // 
            // lstUsers
            // 
            this.lstUsers.BackColor = System.Drawing.Color.FromArgb(28, 32, 48);
            this.lstUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstUsers.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lstUsers.ForeColor = System.Drawing.Color.White;
            this.lstUsers.HorizontalScrollbar = true;
            this.lstUsers.IntegralHeight = false;
            this.lstUsers.Name = "lstUsers";
            // 
            // lblUsersTitle
            // 
            this.lblUsersTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblUsersTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblUsersTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblUsersTitle.ForeColor = System.Drawing.Color.White;
            this.lblUsersTitle.Height = 32;
            this.lblUsersTitle.Text = "Online now";
            this.lblUsersTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUsersTitle.UseMnemonic = false;
            this.lblUsersTitle.Name = "lblUsersTitle";
            // 
            // logPanel
            // 
            this.logPanel.Controls.Add(this.lstLog);
            this.logPanel.Controls.Add(this.lblLogTitle);
            this.logPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logPanel.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.logPanel.Margin = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.logPanel.Padding = new System.Windows.Forms.Padding(18, 10, 18, 14);
            this.logPanel.Radius = 28;
            this.logPanel.Name = "logPanel";
            // 
            // lstLog
            // 
            this.lstLog.BackColor = System.Drawing.Color.FromArgb(28, 32, 48);
            this.lstLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.lstLog.ForeColor = System.Drawing.Color.FromArgb(170, 185, 215);
            this.lstLog.HorizontalScrollbar = true;
            this.lstLog.IntegralHeight = false;
            this.lstLog.Name = "lstLog";
            // 
            // lblLogTitle
            // 
            this.lblLogTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblLogTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLogTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblLogTitle.ForeColor = System.Drawing.Color.White;
            this.lblLogTitle.Height = 32;
            this.lblLogTitle.Text = "Network log";
            this.lblLogTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLogTitle.UseMnemonic = false;
            this.lblLogTitle.Name = "lblLogTitle";
            // 
            // chatPanel
            // 
            this.chatPanel.Controls.Add(this.rtbChat);
            this.chatPanel.Controls.Add(this.chatBar);
            this.chatPanel.Controls.Add(this.lblChatTitle);
            this.chatPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chatPanel.Fill = System.Drawing.Color.FromArgb(165, 24, 28, 44);
            this.chatPanel.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.chatPanel.Padding = new System.Windows.Forms.Padding(18, 10, 18, 16);
            this.chatPanel.Radius = 28;
            this.chatPanel.Name = "chatPanel";
            // 
            // rtbChat
            // 
            this.rtbChat.BackColor = System.Drawing.Color.FromArgb(28, 32, 48);
            this.rtbChat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbChat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbChat.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.rtbChat.ForeColor = System.Drawing.Color.White;
            this.rtbChat.ReadOnly = true;
            this.rtbChat.Text = "";
            this.rtbChat.Name = "rtbChat";
            // 
            // chatBar
            // 
            this.chatBar.ColumnCount = 2;
            this.chatBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.chatBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.chatBar.Controls.Add(this.boxChat, 0, 0);
            this.chatBar.Controls.Add(this.btnSend, 1, 0);
            this.chatBar.RowCount = 1;
            this.chatBar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.chatBar.BackColor = System.Drawing.Color.Transparent;
            this.chatBar.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.chatBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.chatBar.Height = 56;
            this.chatBar.Name = "chatBar";
            // 
            // boxChat
            // 
            this.boxChat.Controls.Add(this.txtChat);
            this.boxChat.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxChat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxChat.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxChat.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.boxChat.Padding = new System.Windows.Forms.Padding(14, 12, 14, 0);
            this.boxChat.Radius = 14;
            this.boxChat.Name = "boxChat";
            // 
            // txtChat
            // 
            this.txtChat.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtChat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtChat.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtChat.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtChat.ForeColor = System.Drawing.Color.White;
            this.txtChat.MaxLength = 300;
            this.txtChat.Name = "txtChat";
            // 
            // btnSend
            // 
            this.btnSend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSend.Fill = System.Drawing.Color.FromArgb(41, 171, 255);
            this.btnSend.Glyph = "\u27A4";
            this.btnSend.IconBack = System.Drawing.Color.White;
            this.btnSend.IconFore = System.Drawing.Color.Black;
            this.btnSend.Margin = new System.Windows.Forms.Padding(0);
            this.btnSend.Text = "Send";
            this.btnSend.TextColor = System.Drawing.Color.FromArgb(10, 20, 40);
            this.btnSend.Name = "btnSend";
            // 
            // lblChatTitle
            // 
            this.lblChatTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblChatTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChatTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblChatTitle.ForeColor = System.Drawing.Color.White;
            this.lblChatTitle.Height = 32;
            this.lblChatTitle.Text = "Live chat  \u00B7  everybody connected sees these messages";
            this.lblChatTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblChatTitle.UseMnemonic = false;
            this.lblChatTitle.Name = "lblChatTitle";
            // 
            // LiveServerForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(30, 34, 48);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(820, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AeroBook - Live server";
            this.ClientSize = new System.Drawing.Size(960, 640);
            this.Controls.Add(this.root);
            this.Name = "LiveServerForm";
            this.root.ResumeLayout(false);
            this.mainTable.ResumeLayout(false);
            this.connPanel.ResumeLayout(false);
            this.connTable.ResumeLayout(false);
            this.boxHost.ResumeLayout(false);
            this.boxPort.ResumeLayout(false);
            this.usersPanel.ResumeLayout(false);
            this.logPanel.ResumeLayout(false);
            this.chatPanel.ResumeLayout(false);
            this.chatBar.ResumeLayout(false);
            this.boxChat.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal WinFormsApp2.SkyPanel root;
        internal System.Windows.Forms.TableLayoutPanel mainTable;
        internal WinFormsApp2.GlassPanel connPanel;
        internal System.Windows.Forms.TableLayoutPanel connTable;
        internal System.Windows.Forms.Label lblConnTitle;
        internal System.Windows.Forms.Label lblHost;
        internal System.Windows.Forms.Label lblPort;
        internal WinFormsApp2.GlassPanel boxHost;
        internal System.Windows.Forms.TextBox txtHost;
        internal WinFormsApp2.GlassPanel boxPort;
        internal System.Windows.Forms.TextBox txtPort;
        internal WinFormsApp2.PillButton btnConnect;
        internal WinFormsApp2.PillButton btnDisconnect;
        internal System.Windows.Forms.Label lblNetStatus;
        internal System.Windows.Forms.ProgressBar progressConnect;
        internal WinFormsApp2.GlassPanel usersPanel;
        internal System.Windows.Forms.ListBox lstUsers;
        internal System.Windows.Forms.Label lblUsersTitle;
        internal WinFormsApp2.GlassPanel logPanel;
        internal System.Windows.Forms.ListBox lstLog;
        internal System.Windows.Forms.Label lblLogTitle;
        internal WinFormsApp2.GlassPanel chatPanel;
        internal System.Windows.Forms.RichTextBox rtbChat;
        internal System.Windows.Forms.TableLayoutPanel chatBar;
        internal WinFormsApp2.GlassPanel boxChat;
        internal System.Windows.Forms.TextBox txtChat;
        internal WinFormsApp2.PillButton btnSend;
        internal System.Windows.Forms.Label lblChatTitle;
    }
}
