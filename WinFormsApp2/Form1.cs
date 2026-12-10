using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WinFormsApp2
{
    // =====================================================
    //  Form1
    // =====================================================
    public partial class Form1 : Form
    {
        // Background photo: put a file named "background.jpg" next to the .exe
        // (Add it to the project and set "Copy to Output Directory" = "Copy if newer").
        // If the file is missing, a drawn sunset sky is used instead.
        private const string BackgroundFileName = "background.jpg";

        private const string BrandName = "AeroBook";
        private const int Rows = 8;
        private const int BarBottom = 96;   // bottom edge of the top bar (cards are centered below it)

        private static readonly Color Accent = Color.FromArgb(41, 171, 255);

        // Pages: they are created in Form1.Designer.cs (pageLogin, pageHome, pageBooking, ...).
        // Each page is a UserControl with its own Designer file (LoginPage.cs, HomePage.cs, ...).
        private Image background;

        // Navigation history (so the Back button returns to the page you came from)
        private Control currentPage;
        private readonly Stack<Control> navStack = new Stack<Control>();

        // The fields below are short names for controls that live on the pages
        // (they are set in the Wire...Page methods), so the logic code stays easy to read.

        // Login page
        private GlassPanel loginCard, boxConfirm;
        private TableLayoutPanel loginTable;
        private Label lblLoginTitle, lblLoginSub, lblConfirm, lblLoginError, lblSwitch, lblDemo;
        private TextBox txtUser, txtPass, txtConfirm;
        private CheckBox chkShow;
        private PillButton btnLogin;
        private bool signUpMode;
        private string currentUser;
        // Demo accounts kept in memory only (no database yet)
        private readonly Dictionary<string, string> users =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { { "admin", "1234" } };

        // Home page
        private Label navBlog, lblWelcome;
        private TableLayoutPanel searchBox;
        private Button btnSearch;
        private ComboBox cmbFrom, cmbTo;
        private DateTimePicker txtDepDate, txtRetDate;
        private NumericUpDown txtPassengers;
        private TextBox txtEmail;

        // Booking page
        private Label lblSummary, lblFlightTitle, lblSelectedSeat, lblStatus;
        private DataGridView dgvFlights;

        // Passenger page
        private GlassPanel passCard;
        private TableLayoutPanel passTable;
        private Label lblPassFlight, lblPassError;
        private TextBox txtFirst, txtLast, txtPassport, txtPhone, txtPassEmail;

        // Payment page
        private GlassPanel payCard;
        private TableLayoutPanel payTable;
        private Label lblPayOrder, lblPayTotal, lblPayError;
        private PillButton[] methodButtons;
        private Control[] methodPanels;
        private PillButton btnPay;
        private TextBox txtCardNo, txtCardName, txtExpiry, txtCvv, txtWallet;
        private int payMethod;   // 0 = card, 1 = mobile wallet, 2 = cash at airport

        // Summary page
        private GlassPanel sumCard;
        private TableLayoutPanel sumTable;
        private Label lblSumRoute;
        private Label[] sumValues;

        // The booking currently in progress
        private BookingInfo pending;

        // UI state
        private readonly Random rng = new Random();
        private readonly Dictionary<string, bool[,]> seatStates = new Dictionary<string, bool[,]>();
        private readonly string[] cities = { "Cairo", "Alexandria", "Dubai", "London", "Riyadh", "Paris", "Istanbul" };
        private string currentFlight;
        private bool loadingFlights;

        public Form1()
        {
            InitializeComponent();   // creates the pages (Form1.Designer.cs)
            BuildUI();               // connects the events and the logic
        }

        // Hooked in Form1.Designer.cs
        private void Form1_Load(object sender, EventArgs e)
        {
            LayoutAll();
        }

        // =====================================================
        //  Build: the controls come from the Designer files,
        //  here we only add the events and the things that can not be set in the Designer
        // =====================================================
        private void BuildUI()
        {
            DoubleBuffered = true;

            background = LoadBackground();
            foreach (var page in new SkyPage[] { pageLogin, pageBooking, pagePassenger, pagePayment, pageSummary, pageStats })
                page.Photo = background;

            WireLoginPage();
            WireHomePage();
            WireBookingPage();
            WirePassengerPage();
            WirePaymentPage();
            WireSummaryPage();
            WireStatsPage();        // Dashboard (charts + bookings list)
            WireNetwork();          // Phase 3: live server connection (Form1.Network.cs)

            // Logo / Logout / Back buttons of the top bars
            WireTopBar(pageBooking.topBar, GoBack);
            WireTopBar(pagePassenger.topBar, GoBack);
            WireTopBar(pagePayment.topBar, GoBack);
            WireTopBar(pageSummary.topBar, GoHome);
            WireTopBar(pageStats.topBar, GoBack);

            ShowPage(pageLogin);   // the app starts on the login screen

            Resize += (s, e) => LayoutAll();
            KeyDown += (s, e) =>
            {
                // Esc = same as the Back button
                if (e.KeyCode == Keys.Escape &&
                    (currentPage == pageBooking || currentPage == pagePassenger ||
                     currentPage == pagePayment || currentPage == pageStats))
                    GoBack();
            };
            FormClosed += (s, e) => { if (background != null) background.Dispose(); };
        }

        // Loads background.jpg from the exe folder; returns null (drawn sky) if missing or invalid
        private static Image LoadBackground()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, BackgroundFileName);
                if (File.Exists(path))
                {
                    using (var img = Image.FromFile(path))
                        return new Bitmap(img);   // copy, so the file is not locked
                }
            }
            catch
            {
                // ignore and fall back
            }
            return null;
        }
        private void WireTopBar(TopBar bar, Action backAction)
        {
            bar.lblLogo.Click += (s, e) => GoHome();     // click the AeroBook logo to jump straight to Home
            bar.btnBack.Click += (s, e) => backAction();
            bar.btnLogout.Click += (s, e) => Logout();
        }

        // Enter key runs the action
        private static void StyleInput(TextBox t, Action onEnter)
        {
            t.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; onEnter(); }
            };
        }

        // Only digits (+ the extra characters you allow) can be typed
        private static void Restrict(TextBox t, string extra)
        {
            t.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && extra.IndexOf(e.KeyChar) < 0)
                    e.Handled = true;
            };
        }

        // Only letters, spaces, apostrophes and hyphens (works with Arabic letters too)
        private static void LettersOnly(TextBox t)
        {
            t.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && " '-".IndexOf(e.KeyChar) < 0)
                    e.Handled = true;
            };
        }

        private static string Proper(string s)
        {
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(s.ToLower(CultureInfo.CurrentCulture));
        }

        // Puts a card in the middle of the area below the top bar
        private void CenterCard(GlassPanel card, TableLayoutPanel table, int width)
        {
            if (card == null || table == null) return;
            int h = card.Padding.Vertical;
            foreach (RowStyle rs in table.RowStyles) h += (int)rs.Height;
            card.Size = new Size(width, h);

            int top = BarBottom + 8;
            int area = ClientSize.Height - top;
            card.Location = new Point(
                Math.Max(0, (ClientSize.Width - width) / 2),
                top + Math.Max(0, (area - h) / 2));
        }
        // ---------------- Login page ----------------
        private void WireLoginPage()
        {
            var p = pageLogin;
            loginCard = p.loginCard;
            loginTable = p.loginTable;
            lblLoginTitle = p.lblLoginTitle;
            lblLoginSub = p.lblLoginSub;
            lblConfirm = p.lblConfirm;
            boxConfirm = p.boxConfirm;
            lblLoginError = p.lblLoginError;
            lblSwitch = p.lblSwitch;
            lblDemo = p.lblDemo;
            txtUser = p.txtUser;
            txtPass = p.txtPass;
            txtConfirm = p.txtConfirm;
            chkShow = p.chkShow;
            btnLogin = p.btnLogin;

            foreach (var t in new[] { txtUser, txtPass, txtConfirm })
                StyleInput(t, SubmitLogin);

            chkShow.CheckedChanged += (s, e) =>
            {
                txtPass.UseSystemPasswordChar = !chkShow.Checked;
                txtConfirm.UseSystemPasswordChar = !chkShow.Checked;
            };
            btnLogin.Click += (s, e) => SubmitLogin();
            lblSwitch.Click += (s, e) => SetMode(!signUpMode);
        }

        private void SetMode(bool signUp)
        {
            signUpMode = signUp;
            loginTable.SuspendLayout();
            loginTable.RowStyles[7].Height = signUp ? 30 : 0;
            loginTable.RowStyles[8].Height = signUp ? 52 : 0;
            lblConfirm.Visible = signUp;
            boxConfirm.Visible = signUp;
            lblLoginTitle.Text = signUp ? "Create account" : "Welcome back";
            lblLoginSub.Text = signUp ? "Join us and start booking flights" : "Sign in to book your next flight";
            btnLogin.Text = signUp ? "Sign up" : "Login";
            lblSwitch.Text = signUp ? "Already have an account? Login" : "Don't have an account? Sign up";
            lblDemo.Visible = !signUp;
            lblLoginError.Text = "";
            txtConfirm.Text = "";
            loginTable.ResumeLayout();
            LayoutLogin();
        }

        private void SubmitLogin()
        {
            string u = txtUser.Text.Trim();
            string p = txtPass.Text;

            if (u == "" || p == "")
            {
                lblLoginError.Text = "Please enter your username and password.";
                return;
            }

            if (signUpMode)
            {
                if (u.Length < 3) { lblLoginError.Text = "Username must be at least 3 characters."; return; }
                if (p.Length < 4) { lblLoginError.Text = "Password must be at least 4 characters."; return; }
                if (p != txtConfirm.Text) { lblLoginError.Text = "Passwords do not match."; return; }
                if (users.ContainsKey(u)) { lblLoginError.Text = "That username is already taken."; return; }
                users[u] = p;
            }
            else
            {
                string saved;
                if (!users.TryGetValue(u, out saved) || saved != p)
                {
                    lblLoginError.Text = "Wrong username or password.";
                    return;
                }
            }

            EnterApp(u);
        }

        private void EnterApp(string user)
        {
            currentUser = user;
            lblWelcome.Text = "Signed in as  " + user;
            txtUser.Text = "";
            txtPass.Text = "";
            chkShow.Checked = false;
            SetMode(false);
            navStack.Clear();
            ShowPage(pageHome, false);
        }

        // Also clears the booking in progress and the navigation history
        private void Logout()
        {
            DisconnectFromServer();
            currentUser = null;
            pending = null;
            ClearBookingForms();
            navStack.Clear();
            ShowPage(pageLogin, false);
        }

        // ---------------- Home page ----------------
        private static readonly Color HomeDeep = Color.FromArgb(28, 18, 100);
        private static readonly Color HomeInk = Color.FromArgb(24, 18, 80);

        private void ComingSoon(string name)
        {
            MessageBox.Show(name + " will be added in a later version.", BrandName,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        // Hover color + click action of a link in the top navigation
        private static void StyleNav(Label l, Action onClick)
        {
            l.MouseEnter += (s, e) => l.ForeColor = Color.FromArgb(150, 215, 255);
            l.MouseLeave += (s, e) => l.ForeColor = Color.White;
            l.Click += (s, e) => onClick();
        }

        private void WireHomePage()
        {
            var p = pageHome;
            navBlog = p.navBlog;
            lblWelcome = p.lblWelcome;
            searchBox = p.searchBox;
            btnSearch = p.btnSearch;
            cmbFrom = p.cmbFrom;
            cmbTo = p.cmbTo;
            txtDepDate = p.txtDepDate;
            txtRetDate = p.txtRetDate;
            txtPassengers = p.txtPassengers;
            txtEmail = p.txtEmail;

            // Top navigation links
            StyleNav(p.navHome, () => { });
            StyleNav(p.navBook, ShowBooking);
            StyleNav(p.navPrepare, () => { using (var f = new DatabaseForm()) f.ShowDialog(this); });
            StyleNav(p.navContact, () => ComingSoon("Contact"));
            StyleNav(navBlog, ShowDashboard);   // opens the statistics dashboard
            p.btnLogout.Click += (s, e) => Logout();

            // Tabs above the search box
            p.tabCar.Click += (s, e) => ComingSoon("Rental car");
            p.tabHotel.Click += (s, e) => ComingSoon("Hotel");

            // Search box: first city = "Any", dates start from today
            cmbFrom.SelectedIndex = 0;
            cmbTo.SelectedIndex = 0;
            txtDepDate.MinDate = DateTime.Today;
            txtRetDate.MinDate = DateTime.Today;
            txtDepDate.Value = DateTime.Today.AddDays(7);
            txtRetDate.Value = DateTime.Today.AddDays(14);
            AddHint(txtEmail, "Your Email", HomeInk);

            // thin lines between the six columns of the white search box
            searchBox.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(222, 224, 238)))
                    for (int i = 1; i < 6; i++)
                    {
                        int x = searchBox.Width * i / 6;
                        e.Graphics.DrawLine(pen, x, 12, x, searchBox.Height - 12);
                    }
            };
            searchBox.Resize += (s, e) => searchBox.Invalidate();

            btnSearch.Click += (s, e) => ShowBooking();
            WireHomeEvents();   // events of the date pickers / combo boxes (Form1.Features.cs)
        }

        private void AddHint(TextBox tb, string hint, Color typedColor)
        {
            Color hintColor = Color.FromArgb(150, 152, 178);
            tb.Text = hint;
            tb.ForeColor = hintColor;
            tb.Enter += (s, e) =>
            {
                if (tb.ForeColor == hintColor) { tb.Text = ""; tb.ForeColor = typedColor; }
            };
            tb.Leave += (s, e) =>
            {
                if (tb.Text.Trim() == "") { tb.Text = hint; tb.ForeColor = hintColor; }
            };
        }
        // ---------------- Booking page ----------------
        private void WireBookingPage()
        {
            var p = pageBooking;
            lblSummary = p.topBar.lblTitle;
            dgvFlights = p.dgvFlights;
            lblFlightTitle = p.lblFlightTitle;
            lblSelectedSeat = p.lblSelectedSeat;
            lblStatus = p.lblStatus;
            seatMap = p.seatMap;

            // smoother scrolling (DoubleBuffered can not be set in the Designer)
            typeof(DataGridView).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .SetValue(dgvFlights, true, null);
            dgvFlights.SelectionChanged += (s, e) => { if (!loadingFlights) OnFlightChanged(); };

            // the seats are drawn with GDI+ (SeatMap in Visuals.cs)
            seatMap.Rows = Rows;
            seatMap.SeatClicked += SeatMap_SeatClicked;

            p.btnBook.Click += (s, e) => BookSeat();
            p.btnCancel.Click += (s, e) => CancelSeat();
        }

        // ---------------- Passenger page (step 1 of 3) ----------------
        private void WirePassengerPage()
        {
            var p = pagePassenger;
            passCard = p.passCard;
            passTable = p.passTable;
            lblPassFlight = p.lblPassFlight;
            lblPassError = p.lblPassError;
            txtFirst = p.txtFirst;
            txtLast = p.txtLast;
            txtPassport = p.txtPassport;
            txtPhone = p.txtPhone;
            txtPassEmail = p.txtPassEmail;

            foreach (var t in new[] { txtFirst, txtLast, txtPassport, txtPhone, txtPassEmail })
                StyleInput(t, SubmitPassenger);
            LettersOnly(txtFirst);
            LettersOnly(txtLast);
            Restrict(txtPhone, "+- ");
            txtPassport.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar)) e.Handled = true;
            };

            p.btnNext.Click += (s, e) => SubmitPassenger();
        }

        private void PassError(string message, Control focus)
        {
            lblPassError.Text = message;
            focus.Focus();
        }

        private void SubmitPassenger()
        {
            if (pending == null) return;

            string first = txtFirst.Text.Trim(), last = txtLast.Text.Trim();
            string passport = txtPassport.Text.Trim(), phone = txtPhone.Text.Trim(), email = txtPassEmail.Text.Trim();
            string namePattern = @"^\p{L}[\p{L}\s'\-]+$";

            if (!Regex.IsMatch(first, namePattern)) { PassError("Please enter a valid first name.", txtFirst); return; }
            if (!Regex.IsMatch(last, namePattern)) { PassError("Please enter a valid last name.", txtLast); return; }
            if (!Regex.IsMatch(passport, "^[A-Za-z0-9]{6,9}$")) { PassError("Passport number must be 6-9 letters or digits.", txtPassport); return; }

            int digits = phone.Count(c => char.IsDigit(c));
            if (digits < 7 || digits > 15) { PassError("Please enter a valid phone number (7-15 digits).", txtPhone); return; }

            if (email != "" && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                PassError("The email address is not valid (or leave it empty).", txtPassEmail);
                return;
            }

            pending.FirstName = Proper(first);
            pending.LastName = Proper(last);
            pending.Passport = passport.ToUpperInvariant();
            pending.Phone = phone;
            pending.Email = email;

            lblPassError.Text = "";
            OpenPaymentPage();
        }
        // ---------------- Payment page (step 2 of 3) ----------------
        private void WirePaymentPage()
        {
            var p = pagePayment;
            payCard = p.payCard;
            payTable = p.payTable;
            lblPayOrder = p.lblPayOrder;
            lblPayTotal = p.lblPayTotal;
            lblPayError = p.lblPayError;
            btnPay = p.btnPay;
            txtCardNo = p.txtCardNo;
            txtCardName = p.txtCardName;
            txtExpiry = p.txtExpiry;
            txtCvv = p.txtCvv;
            txtWallet = p.txtWallet;

            // Method buttons (Card | Mobile wallet | Cash at airport) and their detail panels
            methodButtons = new[] { p.btnCard, p.btnWallet, p.btnCash };
            methodPanels = new Control[] { p.pnlCard, p.pnlWallet, p.lblCash };
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                methodButtons[i].Click += (s, e) => SelectMethod(idx);
            }

            foreach (var t in new[] { txtCardNo, txtCardName, txtExpiry, txtCvv, txtWallet })
                StyleInput(t, SubmitPayment);
            Restrict(txtCardNo, " ");
            Restrict(txtExpiry, "/");
            Restrict(txtCvv, "");
            LettersOnly(txtCardName);
            Restrict(txtWallet, "+- ");

            btnPay.Click += (s, e) => SubmitPayment();
            SelectMethod(0);
        }

        private void SelectMethod(int i)
        {
            payMethod = i;
            for (int k = 0; k < 3; k++)
            {
                bool on = k == i;
                methodButtons[k].Fill = on ? Accent : Color.FromArgb(70, 255, 255, 255);
                methodButtons[k].TextColor = on ? Color.FromArgb(10, 20, 40) : Color.White;
                methodButtons[k].Invalidate();
                methodPanels[k].Visible = on;
            }
            btnPay.Text = i == 2 ? "Confirm booking" : "Confirm & Pay";
            lblPayError.Text = "";
        }

        private void OpenPaymentPage()
        {
            lblPayOrder.Text = string.Format("{0}  \u00B7  {1} \u2192 {2}  \u00B7  Seat {3}",
                pending.FlightNo, pending.From, pending.To, pending.Seat);
            lblPayTotal.Text = "Total:  $" + pending.Price;
            if (txtWallet.Text == "") txtWallet.Text = pending.Phone;
            SelectMethod(payMethod);
            ShowPage(pagePayment);
        }

        private void PayError(string message, Control focus)
        {
            lblPayError.Text = message;
            focus.Focus();
        }

        // Demo only: nothing is sent anywhere, the data is just checked and shown in the summary
        private void SubmitPayment()
        {
            if (pending == null) return;

            if (payMethod == 0)
            {
                string digits = new string(txtCardNo.Text.Where(c => char.IsDigit(c)).ToArray());
                if (digits.Length < 13 || digits.Length > 19) { PayError("Please enter a valid card number.", txtCardNo); return; }
                if (txtCardName.Text.Trim().Length < 3) { PayError("Please enter the name on the card.", txtCardName); return; }

                Match m = Regex.Match(txtExpiry.Text.Trim(), @"^(0[1-9]|1[0-2])/(\d{2})$");
                if (!m.Success) { PayError("Expiry date must look like 08/28.", txtExpiry); return; }
                int month = int.Parse(m.Groups[1].Value);
                int year = 2000 + int.Parse(m.Groups[2].Value);
                DateTime today = DateTime.Today;
                if (year < today.Year || (year == today.Year && month < today.Month))
                {
                    PayError("This card has expired.", txtExpiry);
                    return;
                }

                if (!Regex.IsMatch(txtCvv.Text.Trim(), @"^\d{3,4}$")) { PayError("CVV must be 3 or 4 digits.", txtCvv); return; }

                pending.PayMethod = "Credit / Debit card";
                pending.PayDetail = "ending " + digits.Substring(digits.Length - 4);
                pending.Paid = true;
            }
            else if (payMethod == 1)
            {
                int d = txtWallet.Text.Count(c => char.IsDigit(c));
                if (d < 10 || d > 15) { PayError("Please enter a valid wallet phone number.", txtWallet); return; }

                pending.PayMethod = "Mobile wallet";
                pending.PayDetail = txtWallet.Text.Trim();
                pending.Paid = true;
            }
            else
            {
                pending.PayMethod = "Cash at airport";
                pending.PayDetail = "";
                pending.Paid = false;
            }

            lblPayError.Text = "";
            ConfirmBookingAsync();      // online: the server confirms the seat first (Form1.Network.cs)
        }

        private string NewReference()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var sb = new System.Text.StringBuilder("AB-");
            for (int i = 0; i < 6; i++) sb.Append(chars[rng.Next(chars.Length)]);
            return sb.ToString();
        }

        // Empties the passenger + payment fields (used after a booking and on logout)
        private void ClearBookingForms()
        {
            if (txtFirst == null) return;
            foreach (var t in new[] { txtFirst, txtLast, txtPassport, txtPhone, txtPassEmail,
                                      txtCardNo, txtCardName, txtExpiry, txtCvv, txtWallet })
                t.Text = "";
            lblPassError.Text = "";
            lblPayError.Text = "";
            SelectMethod(0);
        }
        // ---------------- Summary page (step 3 of 3) ----------------
        private void WireSummaryPage()
        {
            var p = pageSummary;
            sumCard = p.sumCard;
            sumTable = p.sumTable;
            lblSumRoute = p.lblSumRoute;
            sumValues = new[]
            {
                p.lblSumRef, p.lblSumPassenger, p.lblSumPassport, p.lblSumPhone, p.lblSumEmail, p.lblSumFlight,
                p.lblSumDate, p.lblSumTime, p.lblSumSeat, p.lblSumPayment, p.lblSumTotal
            };
            p.btnAnother.Click += (s, e) => GoHome();
        }

        private void FillSummary(BookingInfo b)
        {
            lblSumRoute.Text = b.From + "   \u2708   " + b.To;
            sumValues[0].Text = b.Reference;
            sumValues[1].Text = b.FullName;
            sumValues[2].Text = b.Passport;
            sumValues[3].Text = b.Phone;
            sumValues[4].Text = b.Email == "" ? "\u2014" : b.Email;
            sumValues[5].Text = b.FlightNo;
            sumValues[6].Text = b.Date == "" ? "\u2014" : b.Date;
            sumValues[7].Text = b.Time;
            sumValues[8].Text = b.Seat;
            sumValues[9].Text = b.PayDetail == "" ? b.PayMethod : b.PayMethod + " (" + b.PayDetail + ")";
            sumValues[10].Text = "$" + b.Price + (b.Paid ? "  \u00B7  Paid" : "  \u00B7  Pay at airport");
        }
        // =====================================================
        //  Layout: the cards are kept in the middle of the window
        //  (everything else is placed with Dock / Anchor in the Designer)
        // =====================================================
        private void LayoutAll()
        {
            LayoutLogin();
            CenterCard(passCard, passTable, 560);
            CenterCard(payCard, payTable, 560);
            CenterCard(sumCard, sumTable, 560);
        }

        private void LayoutLogin()
        {
            if (loginCard == null) return;
            int h = loginCard.Padding.Vertical;
            foreach (RowStyle rs in loginTable.RowStyles) h += (int)rs.Height;
            loginCard.Size = new Size(440, h);
            loginCard.Location = new Point(
                Math.Max(0, (ClientSize.Width - loginCard.Width) / 2),
                Math.Max(0, (ClientSize.Height - loginCard.Height) / 2));
        }

        // =====================================================
        //  Navigation
        // =====================================================
        // Remembers the page you leave, so GoBack() can return to it.
        // recordHistory = false when going "back" or when the history should not grow.
        private void ShowPage(Control page, bool recordHistory = true)
        {
            if (recordHistory && currentPage != null && currentPage != page && currentPage != pageLogin)
                navStack.Push(currentPage);
            currentPage = page;

            pageLogin.Visible = page == pageLogin;
            pageHome.Visible = page == pageHome;
            pageBooking.Visible = page == pageBooking;
            pagePassenger.Visible = page == pagePassenger;
            pagePayment.Visible = page == pagePayment;
            pageSummary.Visible = page == pageSummary;
            pageStats.Visible = page == pageStats;      // NEW
            page.BringToFront();
            LayoutAll();

            if (page == pageLogin) txtUser.Focus();
            else if (page == pagePassenger) txtFirst.Focus();
        }

        // Back to the page you came from
        private void GoBack()
        {
            if (navStack.Count == 0) return;
            ShowPage(navStack.Pop(), false);
        }

        // Straight to the home page
        private void GoHome()
        {
            if (currentUser == null) return;
            navStack.Clear();
            ShowPage(pageHome, false);
        }

        private void ShowBooking()
        {
            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();
            int pax;
            if (!int.TryParse(txtPassengers.Text.Trim(), out pax) || pax < 1) pax = 1;

            lblSummary.Text = string.Format("{0}  \u2192  {1}   \u00B7   {2} passenger{3}",
                from == "Any" ? "Anywhere" : from, to == "Any" ? "Anywhere" : to, pax, pax > 1 ? "s" : "");

            ShowPage(pageBooking);
            LoadFlights(from, to);
        }

        private void GroupClicked(object sender, EventArgs e)
        {
            MessageBox.Show("Group booking will be added in a later version.", BrandName,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =====================================================
        //  Flights (UI only, no backend yet)
        //  The seat map logic (OnFlightChanged, BookSeat, CancelSeat, ...) is in Form1.Features.cs
        // =====================================================
        // City coordinates (latitude, longitude) used to calculate distance and price for any route
        private static readonly Dictionary<string, PointF> cityPos = new Dictionary<string, PointF>
        {
            { "Cairo", new PointF(30.04f, 31.24f) },
            { "Alexandria", new PointF(31.20f, 29.92f) },
            { "Dubai", new PointF(25.20f, 55.27f) },
            { "London", new PointF(51.51f, -0.13f) },
            { "Riyadh", new PointF(24.71f, 46.68f) },
            { "Paris", new PointF(48.86f, 2.35f) },
            { "Istanbul", new PointF(41.01f, 28.98f) }
        };

        private static double DistanceKm(string a, string b)
        {
            PointF p = cityPos[a], q = cityPos[b];
            double dLat = (q.X - p.X) * Math.PI / 180.0;
            double dLon = (q.Y - p.Y) * Math.PI / 180.0;
            double h = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(p.X * Math.PI / 180.0) * Math.Cos(q.X * Math.PI / 180.0) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            return 2 * 6371.0 * Math.Asin(Math.Sqrt(h));
        }

        // Builds the flights of ONE route (e.g. Riyadh -> London). Same route = same flights every time.
        private List<FlightInfo> RouteFlights(string from, string to, int count)
        {
            var list = new List<FlightInfo>();
            int id = Array.IndexOf(cities, from) * 10 + Array.IndexOf(cities, to);   // unique per route
            double km = DistanceKm(from, to);
            int basePrice = (int)(Math.Round((60 + km * 0.085) / 5.0) * 5);

            int[] hours = { 6, 10, 14, 19 };
            int[] mins = { 0, 15, 30, 45 };
            int[] percent = { 100, 112, 125, 140 };

            for (int i = 0; i < count && i < 4; i++)
            {
                string no = "MS" + (100 + id * 10 + i);
                string time = string.Format("{0:00}:{1:00}", hours[i] + id % 3, mins[(id + i) % 4]);
                int price = (int)(Math.Round(basePrice * percent[i] / 100.0 / 5.0) * 5);
                list.Add(new FlightInfo(no, from, to, time, price));
            }
            return list;
        }

        // Exact route -> only that route. "Any" -> a few flights from each matching route.
        private List<FlightInfo> BuildFlights(string from, string to)
        {
            int perRoute = (from != "Any" && to != "Any") ? 4 : (from == "Any" && to == "Any") ? 1 : 2;
            var list = new List<FlightInfo>();
            foreach (string o in (from == "Any" ? cities : new[] { from }))
                foreach (string d in (to == "Any" ? cities : new[] { to }))
                {
                    if (o == d) continue;
                    list.AddRange(RouteFlights(o, d, perRoute));
                }
            return list;
        }

        private void LoadFlights(string from, string to)
        {
            string message = null;
            List<FlightInfo> list;
            if (from != "Any" && from == to)
            {
                list = new List<FlightInfo>();
                message = "Departure and arrival cities are the same. Please choose different cities.";
            }
            else
            {
                list = BuildFlights(from, to);
            }

            loadingFlights = true;
            dgvFlights.Rows.Clear();
            foreach (var f in list)
                dgvFlights.Rows.Add(f.No, f.From, f.To, f.Time, "$" + f.Price);
            if (dgvFlights.Rows.Count > 0)
            {
                dgvFlights.ClearSelection();
                dgvFlights.Rows[0].Selected = true;
                dgvFlights.CurrentCell = dgvFlights.Rows[0].Cells[0];
            }
            loadingFlights = false;

            OnFlightChanged();
            if (message != null) lblStatus.Text = message;
        }

        private bool[,] GetSeatState(string flightNo)
        {
            bool[,] st;
            if (!seatStates.TryGetValue(flightNo, out st))
            {
                st = new bool[Rows, 6];
                for (int r = 0; r < Rows; r++)
                    for (int c = 0; c < 6; c++)
                        st[r, c] = rng.Next(100) < 25;
                seatStates[flightNo] = st;
            }
            return st;
        }
    }
}
