namespace WinFormsApp2
{
    partial class PaymentPage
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
            this.payCard = new WinFormsApp2.GlassPanel();
            this.payTable = new System.Windows.Forms.TableLayoutPanel();
            this.lblPayTitle = new System.Windows.Forms.Label();
            this.lblPayOrder = new System.Windows.Forms.Label();
            this.lblPayTotal = new System.Windows.Forms.Label();
            this.lblMethod = new System.Windows.Forms.Label();
            this.methodRow = new System.Windows.Forms.TableLayoutPanel();
            this.btnCard = new WinFormsApp2.PillButton();
            this.btnWallet = new WinFormsApp2.PillButton();
            this.btnCash = new WinFormsApp2.PillButton();
            this.methodHost = new WinFormsApp2.GlassPanel();
            this.pnlCard = new System.Windows.Forms.TableLayoutPanel();
            this.lblCardNo = new System.Windows.Forms.Label();
            this.boxCardNo = new WinFormsApp2.GlassPanel();
            this.txtCardNo = new System.Windows.Forms.TextBox();
            this.lblCardName = new System.Windows.Forms.Label();
            this.boxCardName = new WinFormsApp2.GlassPanel();
            this.txtCardName = new System.Windows.Forms.TextBox();
            this.lblExpiry = new System.Windows.Forms.Label();
            this.lblCvv = new System.Windows.Forms.Label();
            this.boxExpiry = new WinFormsApp2.GlassPanel();
            this.txtExpiry = new System.Windows.Forms.TextBox();
            this.boxCvv = new WinFormsApp2.GlassPanel();
            this.txtCvv = new System.Windows.Forms.TextBox();
            this.pnlWallet = new System.Windows.Forms.TableLayoutPanel();
            this.lblWallet = new System.Windows.Forms.Label();
            this.boxWallet = new WinFormsApp2.GlassPanel();
            this.txtWallet = new System.Windows.Forms.TextBox();
            this.lblWalletNote = new System.Windows.Forms.Label();
            this.lblCash = new System.Windows.Forms.Label();
            this.lblPayError = new System.Windows.Forms.Label();
            this.btnPay = new WinFormsApp2.PillButton();
            this.payCard.SuspendLayout();
            this.payTable.SuspendLayout();
            this.methodRow.SuspendLayout();
            this.methodHost.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.boxCardNo.SuspendLayout();
            this.boxCardName.SuspendLayout();
            this.boxExpiry.SuspendLayout();
            this.boxCvv.SuspendLayout();
            this.pnlWallet.SuspendLayout();
            this.boxWallet.SuspendLayout();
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
            this.topBar.Title = "Step 2 of 3  \u00B7  Payment";
            this.topBar.Name = "topBar";
            // 
            // payCard
            // 
            this.payCard.Controls.Add(this.payTable);
            this.payCard.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.payCard.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.payCard.Fill = System.Drawing.Color.FromArgb(190, 14, 22, 46);
            this.payCard.Location = new System.Drawing.Point(360, 158);
            this.payCard.Padding = new System.Windows.Forms.Padding(36, 24, 36, 22);
            this.payCard.Radius = 32;
            this.payCard.Size = new System.Drawing.Size(560, 568);
            this.payCard.Name = "payCard";
            // 
            // payTable
            // 
            this.payTable.ColumnCount = 1;
            this.payTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.payTable.Controls.Add(this.lblPayTitle, 0, 0);
            this.payTable.Controls.Add(this.lblPayOrder, 0, 1);
            this.payTable.Controls.Add(this.lblPayTotal, 0, 2);
            this.payTable.Controls.Add(this.lblMethod, 0, 3);
            this.payTable.Controls.Add(this.methodRow, 0, 4);
            this.payTable.Controls.Add(this.methodHost, 0, 5);
            this.payTable.Controls.Add(this.lblPayError, 0, 6);
            this.payTable.Controls.Add(this.btnPay, 0, 7);
            this.payTable.RowCount = 8;
            this.payTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.payTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.payTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.payTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.payTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.payTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 246F));
            this.payTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.payTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.payTable.BackColor = System.Drawing.Color.Transparent;
            this.payTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.payTable.Name = "payTable";
            // 
            // lblPayTitle
            // 
            this.lblPayTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPayTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPayTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblPayTitle.ForeColor = System.Drawing.Color.White;
            this.lblPayTitle.Margin = new System.Windows.Forms.Padding(0);
            this.lblPayTitle.Text = "Payment";
            this.lblPayTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPayTitle.Name = "lblPayTitle";
            // 
            // lblPayOrder
            // 
            this.lblPayOrder.BackColor = System.Drawing.Color.Transparent;
            this.lblPayOrder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPayOrder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPayOrder.ForeColor = System.Drawing.Color.FromArgb(190, 205, 230);
            this.lblPayOrder.Margin = new System.Windows.Forms.Padding(0);
            this.lblPayOrder.Text = "";
            this.lblPayOrder.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblPayOrder.UseMnemonic = false;
            this.lblPayOrder.Name = "lblPayOrder";
            // 
            // lblPayTotal
            // 
            this.lblPayTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblPayTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPayTotal.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblPayTotal.ForeColor = System.Drawing.Color.FromArgb(41, 171, 255);
            this.lblPayTotal.Margin = new System.Windows.Forms.Padding(0);
            this.lblPayTotal.Text = "";
            this.lblPayTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPayTotal.Name = "lblPayTotal";
            // 
            // lblMethod
            // 
            this.lblMethod.BackColor = System.Drawing.Color.Transparent;
            this.lblMethod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMethod.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblMethod.ForeColor = System.Drawing.Color.White;
            this.lblMethod.Margin = new System.Windows.Forms.Padding(0);
            this.lblMethod.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblMethod.Text = "Payment method";
            this.lblMethod.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblMethod.Name = "lblMethod";
            // 
            // methodRow
            // 
            this.methodRow.ColumnCount = 3;
            this.methodRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
            this.methodRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
            this.methodRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
            this.methodRow.Controls.Add(this.btnCard, 0, 0);
            this.methodRow.Controls.Add(this.btnWallet, 1, 0);
            this.methodRow.Controls.Add(this.btnCash, 2, 0);
            this.methodRow.RowCount = 1;
            this.methodRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.methodRow.BackColor = System.Drawing.Color.Transparent;
            this.methodRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.methodRow.Margin = new System.Windows.Forms.Padding(0);
            this.methodRow.Name = "methodRow";
            // 
            // btnCard
            // 
            this.btnCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCard.Fill = System.Drawing.Color.FromArgb(41, 171, 255);
            this.btnCard.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnCard.Margin = new System.Windows.Forms.Padding(0, 4, 4, 4);
            this.btnCard.ShowIcon = false;
            this.btnCard.Text = "Card";
            this.btnCard.TextColor = System.Drawing.Color.FromArgb(10, 20, 40);
            this.btnCard.Name = "btnCard";
            // 
            // btnWallet
            // 
            this.btnWallet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnWallet.Fill = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.btnWallet.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnWallet.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnWallet.ShowIcon = false;
            this.btnWallet.Text = "Mobile wallet";
            this.btnWallet.TextColor = System.Drawing.Color.White;
            this.btnWallet.Name = "btnWallet";
            // 
            // btnCash
            // 
            this.btnCash.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCash.Fill = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.btnCash.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnCash.Margin = new System.Windows.Forms.Padding(4, 4, 0, 4);
            this.btnCash.ShowIcon = false;
            this.btnCash.Text = "Cash at airport";
            this.btnCash.TextColor = System.Drawing.Color.White;
            this.btnCash.Name = "btnCash";
            // 
            // methodHost
            // 
            this.methodHost.Controls.Add(this.pnlCard);
            this.methodHost.Controls.Add(this.pnlWallet);
            this.methodHost.Controls.Add(this.lblCash);
            this.methodHost.Border = System.Drawing.Color.Transparent;
            this.methodHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.methodHost.Fill = System.Drawing.Color.Transparent;
            this.methodHost.Margin = new System.Windows.Forms.Padding(0);
            this.methodHost.Name = "methodHost";
            // 
            // pnlCard
            // 
            this.pnlCard.ColumnCount = 2;
            this.pnlCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlCard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlCard.Controls.Add(this.lblCardNo, 0, 0);
            this.pnlCard.Controls.Add(this.boxCardNo, 0, 1);
            this.pnlCard.Controls.Add(this.lblCardName, 0, 2);
            this.pnlCard.Controls.Add(this.boxCardName, 0, 3);
            this.pnlCard.Controls.Add(this.lblExpiry, 0, 4);
            this.pnlCard.Controls.Add(this.lblCvv, 1, 4);
            this.pnlCard.Controls.Add(this.boxExpiry, 0, 5);
            this.pnlCard.Controls.Add(this.boxCvv, 1, 5);
            this.pnlCard.RowCount = 6;
            this.pnlCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.pnlCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.pnlCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.pnlCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.pnlCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.pnlCard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.pnlCard.SetColumnSpan(this.lblCardNo, 2);
            this.pnlCard.SetColumnSpan(this.boxCardNo, 2);
            this.pnlCard.SetColumnSpan(this.lblCardName, 2);
            this.pnlCard.SetColumnSpan(this.boxCardName, 2);
            this.pnlCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCard.Name = "pnlCard";
            // 
            // lblCardNo
            // 
            this.lblCardNo.BackColor = System.Drawing.Color.Transparent;
            this.lblCardNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCardNo.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblCardNo.ForeColor = System.Drawing.Color.White;
            this.lblCardNo.Margin = new System.Windows.Forms.Padding(0);
            this.lblCardNo.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblCardNo.Text = "Card number";
            this.lblCardNo.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblCardNo.Name = "lblCardNo";
            // 
            // boxCardNo
            // 
            this.boxCardNo.Controls.Add(this.txtCardNo);
            this.boxCardNo.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxCardNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxCardNo.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxCardNo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.boxCardNo.Padding = new System.Windows.Forms.Padding(14, 14, 14, 0);
            this.boxCardNo.Radius = 14;
            this.boxCardNo.Name = "boxCardNo";
            // 
            // txtCardNo
            // 
            this.txtCardNo.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtCardNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCardNo.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtCardNo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCardNo.ForeColor = System.Drawing.Color.White;
            this.txtCardNo.MaxLength = 19;
            this.txtCardNo.Name = "txtCardNo";
            // 
            // lblCardName
            // 
            this.lblCardName.BackColor = System.Drawing.Color.Transparent;
            this.lblCardName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCardName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblCardName.ForeColor = System.Drawing.Color.White;
            this.lblCardName.Margin = new System.Windows.Forms.Padding(0);
            this.lblCardName.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblCardName.Text = "Name on card";
            this.lblCardName.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblCardName.Name = "lblCardName";
            // 
            // boxCardName
            // 
            this.boxCardName.Controls.Add(this.txtCardName);
            this.boxCardName.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxCardName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxCardName.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxCardName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.boxCardName.Padding = new System.Windows.Forms.Padding(14, 14, 14, 0);
            this.boxCardName.Radius = 14;
            this.boxCardName.Name = "boxCardName";
            // 
            // txtCardName
            // 
            this.txtCardName.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtCardName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCardName.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtCardName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCardName.ForeColor = System.Drawing.Color.White;
            this.txtCardName.MaxLength = 40;
            this.txtCardName.Name = "txtCardName";
            // 
            // lblExpiry
            // 
            this.lblExpiry.BackColor = System.Drawing.Color.Transparent;
            this.lblExpiry.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExpiry.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblExpiry.ForeColor = System.Drawing.Color.White;
            this.lblExpiry.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblExpiry.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblExpiry.Text = "Expiry (MM/YY)";
            this.lblExpiry.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblExpiry.Name = "lblExpiry";
            // 
            // lblCvv
            // 
            this.lblCvv.BackColor = System.Drawing.Color.Transparent;
            this.lblCvv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCvv.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblCvv.ForeColor = System.Drawing.Color.White;
            this.lblCvv.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblCvv.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblCvv.Text = "CVV";
            this.lblCvv.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblCvv.Name = "lblCvv";
            // 
            // boxExpiry
            // 
            this.boxExpiry.Controls.Add(this.txtExpiry);
            this.boxExpiry.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxExpiry.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxExpiry.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxExpiry.Margin = new System.Windows.Forms.Padding(0, 0, 8, 4);
            this.boxExpiry.Padding = new System.Windows.Forms.Padding(14, 14, 14, 0);
            this.boxExpiry.Radius = 14;
            this.boxExpiry.Name = "boxExpiry";
            // 
            // txtExpiry
            // 
            this.txtExpiry.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtExpiry.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtExpiry.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtExpiry.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtExpiry.ForeColor = System.Drawing.Color.White;
            this.txtExpiry.MaxLength = 5;
            this.txtExpiry.Name = "txtExpiry";
            // 
            // boxCvv
            // 
            this.boxCvv.Controls.Add(this.txtCvv);
            this.boxCvv.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxCvv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxCvv.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxCvv.Margin = new System.Windows.Forms.Padding(8, 0, 0, 4);
            this.boxCvv.Padding = new System.Windows.Forms.Padding(14, 14, 14, 0);
            this.boxCvv.Radius = 14;
            this.boxCvv.Name = "boxCvv";
            // 
            // txtCvv
            // 
            this.txtCvv.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtCvv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCvv.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtCvv.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCvv.ForeColor = System.Drawing.Color.White;
            this.txtCvv.MaxLength = 4;
            this.txtCvv.UseSystemPasswordChar = true;
            this.txtCvv.Name = "txtCvv";
            // 
            // pnlWallet
            // 
            this.pnlWallet.ColumnCount = 1;
            this.pnlWallet.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlWallet.Controls.Add(this.lblWallet, 0, 0);
            this.pnlWallet.Controls.Add(this.boxWallet, 0, 1);
            this.pnlWallet.Controls.Add(this.lblWalletNote, 0, 2);
            this.pnlWallet.RowCount = 3;
            this.pnlWallet.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.pnlWallet.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.pnlWallet.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.pnlWallet.BackColor = System.Drawing.Color.Transparent;
            this.pnlWallet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlWallet.Margin = new System.Windows.Forms.Padding(0);
            this.pnlWallet.Visible = false;
            this.pnlWallet.Name = "pnlWallet";
            // 
            // lblWallet
            // 
            this.lblWallet.BackColor = System.Drawing.Color.Transparent;
            this.lblWallet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWallet.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblWallet.ForeColor = System.Drawing.Color.White;
            this.lblWallet.Margin = new System.Windows.Forms.Padding(0);
            this.lblWallet.Padding = new System.Windows.Forms.Padding(4, 0, 0, 3);
            this.lblWallet.Text = "Wallet phone number";
            this.lblWallet.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblWallet.Name = "lblWallet";
            // 
            // boxWallet
            // 
            this.boxWallet.Controls.Add(this.txtWallet);
            this.boxWallet.Border = System.Drawing.Color.FromArgb(70, 255, 255, 255);
            this.boxWallet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boxWallet.Fill = System.Drawing.Color.FromArgb(62, 66, 88);
            this.boxWallet.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.boxWallet.Padding = new System.Windows.Forms.Padding(14, 14, 14, 0);
            this.boxWallet.Radius = 14;
            this.boxWallet.Name = "boxWallet";
            // 
            // txtWallet
            // 
            this.txtWallet.BackColor = System.Drawing.Color.FromArgb(62, 66, 88);
            this.txtWallet.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtWallet.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtWallet.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtWallet.ForeColor = System.Drawing.Color.White;
            this.txtWallet.MaxLength = 18;
            this.txtWallet.Name = "txtWallet";
            // 
            // lblWalletNote
            // 
            this.lblWalletNote.BackColor = System.Drawing.Color.Transparent;
            this.lblWalletNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWalletNote.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblWalletNote.ForeColor = System.Drawing.Color.FromArgb(190, 205, 230);
            this.lblWalletNote.Margin = new System.Windows.Forms.Padding(0);
            this.lblWalletNote.Text = "A payment request will be sent to this number.";
            this.lblWalletNote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblWalletNote.UseMnemonic = false;
            this.lblWalletNote.Name = "lblWalletNote";
            // 
            // lblCash
            // 
            this.lblCash.BackColor = System.Drawing.Color.Transparent;
            this.lblCash.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCash.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblCash.ForeColor = System.Drawing.Color.FromArgb(210, 220, 240);
            this.lblCash.Margin = new System.Windows.Forms.Padding(0);
            this.lblCash.Text = "Pay in cash at the airport check-in counter.\nPlease arrive at least 3 hours before departure.";
            this.lblCash.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCash.Visible = false;
            this.lblCash.Name = "lblCash";
            // 
            // lblPayError
            // 
            this.lblPayError.BackColor = System.Drawing.Color.Transparent;
            this.lblPayError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPayError.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPayError.ForeColor = System.Drawing.Color.FromArgb(255, 138, 128);
            this.lblPayError.Margin = new System.Windows.Forms.Padding(0);
            this.lblPayError.Text = "";
            this.lblPayError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPayError.Name = "lblPayError";
            // 
            // btnPay
            // 
            this.btnPay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPay.Fill = System.Drawing.Color.FromArgb(46, 160, 90);
            this.btnPay.Glyph = "\u2713";
            this.btnPay.IconBack = System.Drawing.Color.White;
            this.btnPay.IconFore = System.Drawing.Color.FromArgb(46, 160, 90);
            this.btnPay.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.btnPay.Text = "Confirm & Pay";
            this.btnPay.TextColor = System.Drawing.Color.White;
            this.btnPay.Name = "btnPay";
            // 
            // PaymentPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(30, 34, 48);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.OverlayStrength = 1.4F;
            this.Controls.Add(this.topBar);
            this.Controls.Add(this.payCard);
            this.Name = "PaymentPage";
            this.Size = new System.Drawing.Size(1280, 780);
            this.payCard.ResumeLayout(false);
            this.payTable.ResumeLayout(false);
            this.methodRow.ResumeLayout(false);
            this.methodHost.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.boxCardNo.ResumeLayout(false);
            this.boxCardName.ResumeLayout(false);
            this.boxExpiry.ResumeLayout(false);
            this.boxCvv.ResumeLayout(false);
            this.pnlWallet.ResumeLayout(false);
            this.boxWallet.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal WinFormsApp2.TopBar topBar;
        internal WinFormsApp2.GlassPanel payCard;
        internal System.Windows.Forms.TableLayoutPanel payTable;
        internal System.Windows.Forms.Label lblPayTitle;
        internal System.Windows.Forms.Label lblPayOrder;
        internal System.Windows.Forms.Label lblPayTotal;
        internal System.Windows.Forms.Label lblMethod;
        internal System.Windows.Forms.TableLayoutPanel methodRow;
        internal WinFormsApp2.PillButton btnCard;
        internal WinFormsApp2.PillButton btnWallet;
        internal WinFormsApp2.PillButton btnCash;
        internal WinFormsApp2.GlassPanel methodHost;
        internal System.Windows.Forms.TableLayoutPanel pnlCard;
        internal System.Windows.Forms.Label lblCardNo;
        internal WinFormsApp2.GlassPanel boxCardNo;
        internal System.Windows.Forms.TextBox txtCardNo;
        internal System.Windows.Forms.Label lblCardName;
        internal WinFormsApp2.GlassPanel boxCardName;
        internal System.Windows.Forms.TextBox txtCardName;
        internal System.Windows.Forms.Label lblExpiry;
        internal System.Windows.Forms.Label lblCvv;
        internal WinFormsApp2.GlassPanel boxExpiry;
        internal System.Windows.Forms.TextBox txtExpiry;
        internal WinFormsApp2.GlassPanel boxCvv;
        internal System.Windows.Forms.TextBox txtCvv;
        internal System.Windows.Forms.TableLayoutPanel pnlWallet;
        internal System.Windows.Forms.Label lblWallet;
        internal WinFormsApp2.GlassPanel boxWallet;
        internal System.Windows.Forms.TextBox txtWallet;
        internal System.Windows.Forms.Label lblWalletNote;
        internal System.Windows.Forms.Label lblCash;
        internal System.Windows.Forms.Label lblPayError;
        internal WinFormsApp2.PillButton btnPay;
    }
}
