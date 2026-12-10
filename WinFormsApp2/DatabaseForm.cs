using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WinFormsApp2
{
    // =====================================================
    //  The DATABASE module of the project (ADO.NET).
    //  A separate window opened from the home page. It uses the same look
    //  (SkyPanel / GlassPanel / PillButton / BarChart / DonutChart) and the same flights as the app.
    //    Tab 1  Bookings     : DataGridView + BindingSource + DataTable, search, filters, UPDATE, DELETE
    //    Tab 2  New booking  : INSERT inside a TRANSACTION (passenger + booking + payment)
    //    Tab 3  Reports      : statistics + charts calculated from the database
    // =====================================================
    public partial class DatabaseForm : Form
    {
        private static readonly Color Accent = Color.FromArgb(41, 171, 255);
        private static readonly Color SoftWhite = Color.FromArgb(70, 255, 255, 255);

        // The controls are made in the Designer:
        //   DatabaseForm.Designer.cs  -> header + the 3 tabs
        //   DbBookingsTab / DbNewBookingTab / DbReportsTab -> the content of each tab
        // The fields below are short names for those controls (set in Wire...Tab).
        private PillButton[] tabButtons;
        private Control[] pages;

        // ---- tab 1: bookings
        private DataGridView dgvBookings;
        private readonly BindingSource bsBookings = new BindingSource();
        private readonly DataTable dtBookings = new DataTable("Bookings");   // disconnected data
        private bool bookingsLoaded;
        private TextBox txtSearch, txtFirst, txtLast, txtPassport, txtPhone, txtEmail;
        private ComboBox cmbCity, cmbMethod;
        private DateTimePicker dtpDate;
        private Label lblSelected, lblStatus;
        private readonly System.Windows.Forms.Timer searchTimer = new System.Windows.Forms.Timer { Interval = 300 };

        // ---- tab 2: new booking
        private GlassPanel newCard;
        private ComboBox cmbFlight, cmbSeat, cmbPay;
        private DateTimePicker dtpNewDate;
        private TextBox txtNFirst, txtNLast, txtNPassport, txtNPhone, txtNEmail, txtNDetail;
        private Label lblPrice, lblNewStatus;

        // ---- tab 3: reports
        private Label[] statValues;
        private BarChart barChart;
        private DonutChart donut;

        public DatabaseForm()
        {
            InitializeComponent();   // DatabaseForm.Designer.cs
            DoubleBuffered = true;

            BuildUI();
            Load += DatabaseForm_Load;
            FormClosed += (s, e) => searchTimer.Dispose();
        }

        private void DatabaseForm_Load(object sender, EventArgs e)
        {
            // creates the database, tables and sample data on the first run
            string error = AeroDb.TryEnsureCreated();
            if (error != null)
            {
                MessageBox.Show("Could not open the database.\n\n" + error +
                                "\n\nMake sure SQL Server LocalDB is installed (Visual Studio Installer -> Individual components).",
                    "AeroBook", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }
            LoadFlightsCombo();
            ShowTab(0);
        }

        // One place that turns SqlException numbers into clear messages
        private void ShowDbError(SqlException ex, string action)
        {
            string hint;
            switch (ex.Number)
            {
                case 2627:
                case 2601:
                    hint = "This value already exists (duplicate key).";
                    break;
                case 547:
                    hint = "The data is linked to other records (constraint violation).";
                    break;
                case 208:
                    hint = "A required table is missing in the database.";
                    break;
                case -1:
                case 2:
                case 53:
                case 4060:
                case 18456:
                    hint = "Cannot connect to the database. Make sure SQL Server LocalDB is running.";
                    break;
                default:
                    hint = ex.Message;
                    break;
            }
            MessageBox.Show(action + " failed.\n\n" + hint, "AeroBook", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // =====================================================
        //  Small helpers
        // =====================================================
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

        private static void PassportKeys(TextBox t)
        {
            t.CharacterCasing = CharacterCasing.Upper;
            t.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar)) e.Handled = true;
            };
        }

        private static string Proper(string s)
        {
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(s.ToLower(CultureInfo.CurrentCulture));
        }

        private const string NamePattern = @"^\p{L}[\p{L}\s'\-]+$";

        // =====================================================
        //  Window: header + 3 tabs
        // =====================================================
        private void BuildUI()
        {
            tabButtons = new[] { btnTabBookings, btnTabNew, btnTabReports };
            pages = new Control[] { tabBookings, tabNew, tabReports };
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                tabButtons[i].Click += (s, e) => ShowTab(idx);
            }
            btnClose.Click += (s, e) => Close();

            WireBookingsTab();
            WireNewBookingTab();
            WireReportsTab();
        }

        private void ShowTab(int index)
        {
            for (int i = 0; i < 3; i++)
            {
                bool on = i == index;
                pages[i].Visible = on;
                tabButtons[i].Fill = on ? Accent : SoftWhite;
                tabButtons[i].TextColor = on ? Color.FromArgb(10, 20, 40) : Color.White;
                tabButtons[i].Invalidate();
            }
            if (index == 0) RefreshBookings();
            else if (index == 1) LoadSeats();
            else RefreshReports();
        }

        // =====================================================
        //  TAB 1: Bookings (read, search, filter, update, delete)
        // =====================================================
        private void WireBookingsTab()
        {
            var t = tabBookings;
            dgvBookings = t.dgvBookings;
            txtSearch = t.txtSearch;
            txtFirst = t.txtFirst;
            txtLast = t.txtLast;
            txtPassport = t.txtPassport;
            txtPhone = t.txtPhone;
            txtEmail = t.txtEmail;
            cmbCity = t.cmbCity;
            cmbMethod = t.cmbMethod;
            dtpDate = t.dtpDate;
            lblSelected = t.lblSelected;
            lblStatus = t.lblStatus;

            // --- toolbar: search + filters
            cmbCity.SelectedIndex = 0;
            cmbMethod.SelectedIndex = 0;
            // the search box waits 300 ms after the last key, then queries the database
            txtSearch.TextChanged += (s, e) => { searchTimer.Stop(); searchTimer.Start(); };
            searchTimer.Tick += (s, e) => { searchTimer.Stop(); RefreshBookings(); };
            cmbCity.SelectedIndexChanged += (s, e) => RefreshBookings();
            cmbMethod.SelectedIndexChanged += (s, e) => RefreshBookings();

            // --- DataGridView (smoother scrolling: DoubleBuffered can not be set in the Designer)
            typeof(DataGridView).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .SetValue(dgvBookings, true, null);

            // hide the technical columns and give nice headers (runs after every data binding)
            dgvBookings.DataBindingComplete += (s, e) =>
            {
                foreach (string name in new[] { "BookingId", "Phone", "Email", "IsPaid" })
                    if (dgvBookings.Columns.Contains(name)) dgvBookings.Columns[name].Visible = false;

                Action<string, string> head = (col, text) =>
                {
                    if (dgvBookings.Columns.Contains(col)) dgvBookings.Columns[col].HeaderText = text;
                };
                head("FlightNo", "Flight");
                head("FirstName", "First name");
                head("LastName", "Last name");
                head("PayMethod", "Payment");
                head("DepartureDate", "Date");
                if (dgvBookings.Columns.Contains("DepartureDate"))
                    dgvBookings.Columns["DepartureDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                if (dgvBookings.Columns.Contains("Price"))
                    dgvBookings.Columns["Price"].DefaultCellStyle.Format = "$0";
            };

            bsBookings.CurrentChanged += (s, e) =>
            {
                var r = bsBookings.Current as DataRowView;
                lblSelected.Text = r == null
                    ? "Select a booking from the table"
                    : string.Format("{0}  \u00B7  {1}  \u00B7  Seat {2}", r["Reference"], r["FlightNo"], r["Seat"]);
            };

            // --- edit panel
            LettersOnly(txtFirst);
            LettersOnly(txtLast);
            PassportKeys(txtPassport);
            Restrict(txtPhone, "+- ");
            foreach (var tb in new[] { txtFirst, txtLast, txtPassport, txtPhone, txtEmail })
                tb.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; UpdateSelectedBooking(); }
                };

            t.btnUpdate.Click += (s, e) => UpdateSelectedBooking();
            t.btnDelete.Click += (s, e) => DeleteSelectedBooking();
            t.btnReload.Click += (s, e) => RefreshBookings();
            t.btnRollback.Click += (s, e) => RunRollbackDemo();
        }

        // Data binding: the edit fields follow the selected row of the BindingSource
        // (one-way: typing never changes the table, only the Update button writes to the database)
        private void BindEditFields()
        {
            Bind(txtFirst, "Text", "FirstName", "");
            Bind(txtLast, "Text", "LastName", "");
            Bind(txtPassport, "Text", "Passport", "");
            Bind(txtPhone, "Text", "Phone", "");
            Bind(txtEmail, "Text", "Email", "");          // Email can be NULL -> shown as empty text
            Bind(dtpDate, "Value", "DepartureDate", null);
        }

        private void Bind(Control c, string property, string column, object nullValue)
        {
            c.DataBindings.Add(property, bsBookings, column, true, DataSourceUpdateMode.Never, nullValue);
        }

        // SELECT with the search text and the filters -> DataTable (SqlDataAdapter.Fill) -> BindingSource -> DataGridView
        private void RefreshBookings(int keepId = -1)
        {
            if (cmbCity == null || cmbMethod == null || txtSearch == null || lblStatus == null) return;

            string city = cmbCity.SelectedIndex > 0 ? cmbCity.SelectedItem.ToString() : null;
            string method = cmbMethod.SelectedIndex > 0 ? cmbMethod.SelectedItem.ToString() : null;

            try
            {
                AeroDb.FillBookings(dtBookings, city, method, txtSearch.Text.Trim());

                if (!bookingsLoaded)
                {
                    // the table has its columns now, so the bindings can be created
                    bsBookings.DataSource = dtBookings;
                    dgvBookings.DataSource = bsBookings;
                    BindEditFields();
                    bookingsLoaded = true;
                }

                if (keepId > 0)
                {
                    int pos = bsBookings.Find("BookingId", keepId);
                    if (pos >= 0) bsBookings.Position = pos;
                }

                lblStatus.Text = string.Format("{0} booking(s) shown.", dtBookings.Rows.Count);
            }
            catch (SqlException ex)
            {
                ShowDbError(ex, "Loading the bookings");
            }
        }

        // Select a record -> values are already in the controls -> edit -> UPDATE -> refresh
        private void UpdateSelectedBooking()
        {
            var row = bsBookings.Current as DataRowView;
            if (row == null)
            {
                MessageBox.Show("Please select a booking from the table first.", "AeroBook",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string first = txtFirst.Text.Trim(), last = txtLast.Text.Trim();
            string passport = txtPassport.Text.Trim(), phone = txtPhone.Text.Trim(), email = txtEmail.Text.Trim();

            // --- validation (before touching the database)
            if (!Regex.IsMatch(first, NamePattern)) { Warn(lblStatus, "Please enter a valid first name.", txtFirst); return; }
            if (!Regex.IsMatch(last, NamePattern)) { Warn(lblStatus, "Please enter a valid last name.", txtLast); return; }
            if (!Regex.IsMatch(passport, "^[A-Za-z0-9]{6,9}$")) { Warn(lblStatus, "Passport must be 6-9 letters or digits.", txtPassport); return; }
            int digits = phone.Count(c => char.IsDigit(c));
            if (digits < 7 || digits > 15) { Warn(lblStatus, "Phone must have 7-15 digits.", txtPhone); return; }
            if (email != "" && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) { Warn(lblStatus, "The email address is not valid (or leave it empty).", txtEmail); return; }

            int id = Convert.ToInt32(row["BookingId"]);
            try
            {
                int affected = AeroDb.UpdateBooking(id, Proper(first), Proper(last), passport.ToUpperInvariant(),
                                                    phone, email, dtpDate.Value);
                RefreshBookings(id);
                lblStatus.Text = "Updated successfully (" + affected + " rows affected).";
            }
            catch (SqlException ex)
            {
                ShowDbError(ex, "Update");
            }
        }

        private static void Warn(Label target, string message, Control focus)
        {
            target.Text = message;
            focus.Focus();
        }

        // DELETE by primary key -> refresh
        private void DeleteSelectedBooking()
        {
            var row = bsBookings.Current as DataRowView;
            if (row == null)
            {
                MessageBox.Show("Please select a booking from the table first.", "AeroBook",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(row["BookingId"]);
            var answer = MessageBox.Show(
                string.Format("Delete booking {0} (seat {1} on {2})?", row["Reference"], row["Seat"], row["FlightNo"]),
                "AeroBook", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                int affected = AeroDb.DeleteBooking(id);
                RefreshBookings();
                lblStatus.Text = "Deleted (" + affected + " row affected).";
            }
            catch (SqlException ex)
            {
                ShowDbError(ex, "Delete");
            }
        }

        // Transaction demo: Commit works in "New booking", Rollback is shown here
        private void RunRollbackDemo()
        {
            try
            {
                string result = AeroDb.DemoRollback();
                MessageBox.Show(result, "AeroBook - Transaction demo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshBookings();
            }
            catch (SqlException ex)
            {
                ShowDbError(ex, "Transaction demo");
            }
        }

        // =====================================================
        //  TAB 2: New booking (INSERT inside a transaction)
        // =====================================================
        private void WireNewBookingTab()
        {
            var t = tabNew;
            newCard = t.newCard;
            cmbFlight = t.cmbFlight;
            cmbSeat = t.cmbSeat;
            cmbPay = t.cmbPay;
            dtpNewDate = t.dtpNewDate;
            txtNFirst = t.txtNFirst;
            txtNLast = t.txtNLast;
            txtNPassport = t.txtNPassport;
            txtNPhone = t.txtNPhone;
            txtNEmail = t.txtNEmail;
            txtNDetail = t.txtNDetail;
            lblPrice = t.lblPrice;
            lblNewStatus = t.lblNewStatus;

            dtpNewDate.MinDate = DateTime.Today;
            dtpNewDate.Value = DateTime.Today.AddDays(7);
            cmbPay.SelectedIndex = 0;
            LettersOnly(txtNFirst);
            LettersOnly(txtNLast);
            PassportKeys(txtNPassport);
            Restrict(txtNPhone, "+- ");
            Restrict(txtNDetail, "+- ");

            // events
            cmbFlight.SelectedIndexChanged += (s, e) => { UpdatePrice(); LoadSeats(); };
            cmbPay.SelectedIndexChanged += (s, e) => UpdateDetailField();
            t.btnSave.Click += (s, e) => SaveNewBooking();
            t.btnClear.Click += (s, e) => ClearNewBooking();

            // keep the card in the middle of the tab
            t.Resize += (s, e) => CenterNewCard(t);
            t.VisibleChanged += (s, e) => CenterNewCard(t);
            UpdateDetailField();
        }

        private void CenterNewCard(Control page)
        {
            int h = newCard.Padding.Vertical;
            foreach (RowStyle rs in ((TableLayoutPanel)newCard.Controls[0]).RowStyles) h += (int)rs.Height;
            newCard.Size = new Size(760, h);
            newCard.Location = new Point(Math.Max(0, (page.Width - newCard.Width) / 2), Math.Max(0, (page.Height - h) / 2));
        }

        // fills the flight combo box from the database (SELECT, SqlDataReader)
        private void LoadFlightsCombo()
        {
            try
            {
                List<DbFlight> flights = AeroDb.GetFlights();
                cmbFlight.Items.Clear();
                foreach (var f in flights) cmbFlight.Items.Add(f);
                if (cmbFlight.Items.Count > 0) cmbFlight.SelectedIndex = 0;
            }
            catch (SqlException ex)
            {
                ShowDbError(ex, "Loading the flights");
            }
        }

        private void UpdatePrice()
        {
            var f = cmbFlight.SelectedItem as DbFlight;
            lblPrice.Text = f == null ? "Price: -" : "Price: $" + f.Price;
        }

        // only the seats that are not booked yet are offered
        private void LoadSeats()
        {
            if (cmbFlight == null || cmbSeat == null) return;
            var f = cmbFlight.SelectedItem as DbFlight;
            cmbSeat.Items.Clear();
            if (f == null) return;
            try
            {
                foreach (SeatItem s in AeroDb.GetFreeSeats(f.No)) cmbSeat.Items.Add(s);
                if (cmbSeat.Items.Count > 0) cmbSeat.SelectedIndex = 0;
                lblNewStatus.ForeColor = Color.FromArgb(190, 205, 230);
                lblNewStatus.Text = cmbSeat.Items.Count + " free seat(s) on " + f.No + ".";
            }
            catch (SqlException ex)
            {
                ShowDbError(ex, "Loading the seats");
            }
        }

        // the "payment detail" field depends on the payment method
        private void UpdateDetailField()
        {
            if (cmbPay == null || txtNDetail == null) return;
            int i = cmbPay.SelectedIndex;
            txtNDetail.Enabled = i != 2;
            txtNDetail.MaxLength = i == 0 ? 4 : 18;
            txtNDetail.Text = "";
            txtNDetail.PlaceholderText = i == 0 ? "last 4 digits of the card" : i == 1 ? "wallet phone number" : "not needed";
        }

        private void NewError(string message, Control focus)
        {
            lblNewStatus.ForeColor = Color.FromArgb(255, 138, 128);
            lblNewStatus.Text = message;
            if (focus != null) focus.Focus();
        }

        // INSERT (transaction): passenger + booking + payment are saved together, or not at all
        private void SaveNewBooking()
        {
            var flight = cmbFlight.SelectedItem as DbFlight;
            var seat = cmbSeat.SelectedItem as SeatItem;
            string first = txtNFirst.Text.Trim(), last = txtNLast.Text.Trim();
            string passport = txtNPassport.Text.Trim(), phone = txtNPhone.Text.Trim(), email = txtNEmail.Text.Trim();
            string detail = txtNDetail.Text.Trim();
            int method = cmbPay.SelectedIndex;

            // --- validation (before touching the database)
            if (flight == null) { NewError("Please choose a flight.", cmbFlight); return; }
            if (seat == null) { NewError("There is no free seat on this flight.", cmbSeat); return; }
            if (!Regex.IsMatch(first, NamePattern)) { NewError("Please enter a valid first name.", txtNFirst); return; }
            if (!Regex.IsMatch(last, NamePattern)) { NewError("Please enter a valid last name.", txtNLast); return; }
            if (!Regex.IsMatch(passport, "^[A-Za-z0-9]{6,9}$")) { NewError("Passport must be 6-9 letters or digits.", txtNPassport); return; }
            int digits = phone.Count(c => char.IsDigit(c));
            if (digits < 7 || digits > 15) { NewError("Phone must have 7-15 digits.", txtNPhone); return; }
            if (email != "" && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) { NewError("The email address is not valid (or leave it empty).", txtNEmail); return; }
            if (method == 0 && !Regex.IsMatch(detail, @"^\d{4}$")) { NewError("Enter the last 4 digits of the card.", txtNDetail); return; }
            if (method == 1 && (detail.Count(c => char.IsDigit(c)) < 10 || detail.Count(c => char.IsDigit(c)) > 15)) { NewError("Enter a valid wallet phone number (10-15 digits).", txtNDetail); return; }

            var b = new DbNewBooking
            {
                Reference = AeroDb.NewReference(),
                FlightNo = flight.No,
                SeatRow = seat.Row,
                SeatCol = seat.Col,
                Price = flight.Price,
                DepartureDate = dtpNewDate.Value.Date,
                FirstName = Proper(first),
                LastName = Proper(last),
                Passport = passport.ToUpperInvariant(),
                Phone = phone,
                Email = email,
                PayMethod = cmbPay.SelectedItem.ToString(),
                PayDetail = method == 0 ? "ending " + detail : method == 1 ? detail : "",
                Paid = method != 2
            };

            try
            {
                AeroDb.CreateBooking(b);
            }
            catch (SeatTakenException ex)
            {
                MessageBox.Show(ex.Message + "\nNothing was saved. Please choose another seat.", "AeroBook",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadSeats();
                return;
            }
            catch (SqlException ex)
            {
                ShowDbError(ex, "Saving the booking");
                return;
            }

            MessageBox.Show("Booking saved.\nReference: " + b.Reference + "   Seat: " + seat.Label,
                "AeroBook", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearNewBooking();
            LoadSeats();
        }

        private void ClearNewBooking()
        {
            foreach (var t in new[] { txtNFirst, txtNLast, txtNPassport, txtNPhone, txtNEmail }) t.Text = "";
            UpdateDetailField();
            lblNewStatus.Text = "";
        }

        // =====================================================
        //  TAB 3: Reports / statistics / charts (calculated from the database)
        // =====================================================
        private void WireReportsTab()
        {
            var t = tabReports;
            statValues = new[] { t.lblStatBookings, t.lblStatRevenue, t.lblStatAverage, t.lblStatTop, t.lblStatUnpaid };
            barChart = t.barChart;
            donut = t.donut;

            // Phase 3: background export with progress + cancel
            t.btnExport.Click += async (s, e) => await ExportBoardingPassesAsync();
            t.btnCancelExport.Click += (s, e) => { if (exportCts != null) exportCts.Cancel(); };
            t.btnOpenFolder.Click += (s, e) =>
            {
                if (lastExportFolder != null && System.IO.Directory.Exists(lastExportFolder))
                    System.Diagnostics.Process.Start("explorer.exe", "\"" + lastExportFolder + "\"");
            };
            FormClosing += (s, e) => { if (exportCts != null) exportCts.Cancel(); };   // stop the job if the window closes
            SetExportUi(false);
        }

        // =====================================================
        //  Phase 3: export boarding passes in the background
        //  (Net/BoardingPassExporter.cs does the work on other threads)
        // =====================================================
        private System.Threading.CancellationTokenSource exportCts;
        private string lastExportFolder;

        private async System.Threading.Tasks.Task ExportBoardingPassesAsync()
        {
            if (exportCts != null) return;                       // already running
            var t = tabReports;
            exportCts = new System.Threading.CancellationTokenSource();
            SetExportUi(true);
            t.progressExport.Value = 0;
            t.lblExport.Text = "Loading the bookings from the database ...";
            try
            {
                // the SQL query also runs on a background thread
                List<TicketData> tickets = await System.Threading.Tasks.Task.Run(() => LoadTickets());
                if (tickets.Count == 0)
                {
                    t.lblExport.Text = "There are no bookings to export.";
                    return;
                }

                string folder = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "AeroBook", "BoardingPasses", DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"));
                t.progressExport.Maximum = tickets.Count;

                // Progress<T> is created on the UI thread, so this lambda always runs on the UI thread
                var progress = new Progress<ExportProgress>(p =>
                {
                    t.progressExport.Value = Math.Max(t.progressExport.Value, Math.Min(p.Done, t.progressExport.Maximum));
                    t.lblExport.Text = string.Format("Exporting {0} of {1}   \u00B7   {2}.png", p.Done, p.Total, p.Current);
                });

                ExportResult r = await BoardingPassExporter.ExportAsync(tickets, folder, progress, exportCts.Token);
                lastExportFolder = r.Folder;
                t.lblExport.Text = r.Cancelled
                    ? string.Format("Cancelled. {0} of {1} boarding passes were saved (see index.csv).", r.Written, r.Total)
                    : string.Format("Done: {0} boarding passes in {1:0.0} s  \u00B7  Documents\\AeroBook\\BoardingPasses", r.Written, r.Elapsed.TotalSeconds);
            }
            catch (Exception ex)
            {
                t.lblExport.Text = "Export failed: " + ex.Message;
            }
            finally
            {
                exportCts.Dispose();
                exportCts = null;
                if (!IsDisposed) SetExportUi(false);
            }
        }

        // runs on a background thread (no controls are touched here)
        private static List<TicketData> LoadTickets()
        {
            var dt = new DataTable();
            AeroDb.FillBookings(dt, null, null, null);
            var list = new List<TicketData>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new TicketData
                {
                    Reference = r["Reference"].ToString(),
                    FlightNo = r["FlightNo"].ToString(),
                    Route = r["Route"].ToString(),
                    Seat = r["Seat"].ToString(),
                    Passenger = r["FirstName"] + " " + r["LastName"],
                    Passport = r["Passport"].ToString(),
                    Date = Convert.ToDateTime(r["DepartureDate"]).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    PayMethod = r["PayMethod"].ToString(),
                    Price = Convert.ToInt32(r["Price"])
                });
            }
            return list;
        }

        private void SetExportUi(bool busy)
        {
            var t = tabReports;
            SetPill(t.btnExport, !busy);
            SetPill(t.btnCancelExport, busy);
            SetPill(t.btnOpenFolder, !busy && lastExportFolder != null);
        }

        private static void SetPill(PillButton b, bool enabled)
        {
            b.Enabled = enabled;
            b.Visible = true;
            b.Invalidate();
        }

        private void RefreshReports()
        {
            try
            {
                // ExecuteScalar: single values
                statValues[0].Text = AeroDb.CountBookings().ToString(CultureInfo.InvariantCulture);
                statValues[1].Text = "$" + AeroDb.PaidRevenue().ToString(CultureInfo.InvariantCulture);
                statValues[2].Text = "$" + AeroDb.AverageTicket().ToString("0.0", CultureInfo.InvariantCulture);
                string top = AeroDb.TopFlight();
                statValues[3].Text = top ?? "-";
                statValues[4].Text = AeroDb.UnpaidCount().ToString(CultureInfo.InvariantCulture);

                // ExecuteReader: chart data
                var names = new List<string>();
                var percents = new List<float>();
                AeroDb.GetBusiestFlights(8, names, percents);
                barChart.Highlight = top;
                barChart.SetData(names, percents);

                int booked = AeroDb.CountBookings();
                donut.SetData(booked, AeroDb.CountFlights() * AeroDb.Capacity);
            }
            catch (SqlException ex)
            {
                ShowDbError(ex, "Loading the reports");
            }
        }
    }
}
