using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BookingSystemTahananPottery
{
    public partial class DashboardForm : Form
    {
        private int selectedBookingId = -1;

        public DashboardForm()
        {
            InitializeComponent();
            SetupControlsAndEvents();
            LoadDateFilters();
            LoadDashboardData();
        }

        private void SetupControlsAndEvents()
        {
            // Configure DataGridView appearance and selection behavior
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowHeadersVisible = false;

            // Populate Status dropdown
            comboBox2.Items.Clear();
            comboBox2.Items.Add("All");
            comboBox2.Items.Add("Confirmed");
            comboBox2.Items.Add("Completed");
            comboBox2.Items.Add("Cancelled");
            comboBox2.SelectedIndex = 0;

            // Wire up events without touching Designer.cs
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
            button4.Click += Button4_Reset_Click;
            button1.Click += Button1_NewBooking_Click;
            button3.Click += Button3_FullyPaid_Click;
            button5.Click += Button5_Cancel_Click;
            button6.Click += Button6_ViewReceipt_Click;
            button7.Click += Button7_Refresh_Click;
            txtCustomerName.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LoadDashboardData();
                }
            };
        }

        private void LoadDateFilters()
        {
            try
            {
                cmbTimeSlot.Items.Clear();
                comboBox1.Items.Clear();
                cmbTimeSlot.Items.Add("All");
                comboBox1.Items.Add("All");

                DataTable dtDates = DatabaseHelper.ExecuteQuery(
                    "SELECT DISTINCT DATE_FORMAT(BookingDate, '%Y-%m-%d') AS BDate FROM bookings ORDER BY BDate ASC;");

                foreach (DataRow row in dtDates.Rows)
                {
                    string d = row["BDate"].ToString();
                    cmbTimeSlot.Items.Add(d);
                    comboBox1.Items.Add(d);
                }

                cmbTimeSlot.SelectedIndex = 0;
                comboBox1.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading date filters: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDashboardData()
        {
            try
            {
                // 1. Update summary cards on the left
                object totalBookingsObj = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM bookings WHERE BookingStatus <> 'Cancelled';");
                label1.Text = totalBookingsObj.ToString();

                // Revenue collected so far (DownPayment for partial, TotalAmount for fully paid)
                object revenueObj = DatabaseHelper.ExecuteScalar(
                    @"SELECT IFNULL(SUM(CASE WHEN PaymentStatus = 'Fully Paid' THEN TotalAmount ELSE DownPayment END), 0)
                      FROM bookings WHERE BookingStatus <> 'Cancelled';");
                label4.Text = "₱" + Convert.ToDecimal(revenueObj).ToString("N2");

                object pendingsObj = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM bookings WHERE PaymentStatus <> 'Fully Paid' AND BookingStatus <> 'Cancelled';");
                label8.Text = pendingsObj.ToString();

                object upcomingObj = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM bookings WHERE BookingDate >= CURDATE() AND BookingStatus = 'Confirmed';");
                label6.Text = upcomingObj.ToString();

                // 2. Build filtered query for DataGridView
                List<string> conditions = new List<string>();
                List<MySqlParameter> parameters = new List<MySqlParameter>();

                if (!string.IsNullOrWhiteSpace(txtCustomerName.Text))
                {
                    conditions.Add("(b.CustomerName LIKE @search OR b.ORNumber LIKE @search OR b.ContactNumber LIKE @search)");
                    parameters.Add(new MySqlParameter("@search", "%" + txtCustomerName.Text.Trim() + "%"));
                }

                if (cmbTimeSlot.SelectedIndex > 0)
                {
                    conditions.Add("b.BookingDate >= @fromDate");
                    parameters.Add(new MySqlParameter("@fromDate", cmbTimeSlot.Text));
                }

                if (comboBox1.SelectedIndex > 0)
                {
                    conditions.Add("b.BookingDate <= @toDate");
                    parameters.Add(new MySqlParameter("@toDate", comboBox1.Text));
                }

                if (comboBox2.SelectedIndex > 0)
                {
                    conditions.Add("b.BookingStatus = @status");
                    parameters.Add(new MySqlParameter("@status", comboBox2.Text));
                }

                string whereClause = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : "";

                string query = $@"SELECT 
                                    b.BookingID,
                                    b.ORNumber AS 'OR #',
                                    b.CustomerName AS 'Customer',
                                    b.ContactNumber AS 'Contact',
                                    DATE_FORMAT(b.BookingDate, '%Y-%m-%d') AS 'Date',
                                    t.SlotLabel AS 'Time Slot',
                                    b.WheelsReserved AS 'Wheels',
                                    b.TotalAmount AS 'Total',
                                    b.DownPayment AS 'Down Payment',
                                    b.BalanceDue AS 'Balance',
                                    b.PaymentMethod AS 'Method',
                                    b.PaymentStatus AS 'Payment',
                                    b.BookingStatus AS 'Status'
                                  FROM bookings b
                                  LEFT JOIN timeslots t ON b.SlotID = t.SlotID
                                  {whereClause}
                                  ORDER BY b.BookingDate DESC, b.BookingID DESC;";

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters.ToArray());
                dataGridView1.DataSource = dt;

                if (dataGridView1.Columns.Contains("BookingID"))
                    dataGridView1.Columns["BookingID"].Visible = false;

                ClearSelectionDetails();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearSelectionDetails()
        {
            selectedBookingId = -1;
            label16.Text = "No booking selected.";
            label17.Text = "Click a row in the table to view details and available actions.";
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                ClearSelectionDetails();
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            if (row.Cells["BookingID"].Value == null) return;

            selectedBookingId = Convert.ToInt32(row.Cells["BookingID"].Value);
            string orNum = row.Cells["OR #"].Value.ToString();
            string customer = row.Cells["Customer"].Value.ToString();
            string date = row.Cells["Date"].Value.ToString();
            string slot = row.Cells["Time Slot"].Value.ToString();
            string wheels = row.Cells["Wheels"].Value.ToString();
            decimal balance = Convert.ToDecimal(row.Cells["Balance"].Value);
            string payStatus = row.Cells["Payment"].Value.ToString();
            string bookStatus = row.Cells["Status"].Value.ToString();

            label16.Text = $"{orNum} — {customer} ({wheels} wheel(s)) | {date} • {slot}";
            label17.Text = $"Booking Status: {bookStatus}  |  Payment: {payStatus}  |  Balance Due: ₱{balance:N2}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void Button4_Reset_Click(object sender, EventArgs e)
        {
            txtCustomerName.Clear();
            cmbTimeSlot.SelectedIndex = 0;
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            LoadDashboardData();
        }

        private void Button1_NewBooking_Click(object sender, EventArgs e)
        {
            BookingForm bookingForm = new BookingForm();
            bookingForm.FormClosed += (s, args) =>
            {
                LoadDateFilters();
                LoadDashboardData();
            };
            bookingForm.Show();
        }

        private void Button3_FullyPaid_Click(object sender, EventArgs e)
        {
            if (selectedBookingId == -1)
            {
                MessageBox.Show("Please select a booking first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            if (row.Cells["Status"].Value.ToString() == "Cancelled")
            {
                MessageBox.Show("Cannot mark a cancelled booking as paid.", "Invalid Action", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (row.Cells["Payment"].Value.ToString() == "Fully Paid")
            {
                MessageBox.Show("This booking is already marked as Fully Paid.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show("Mark this booking as Fully Paid (Balance = ₱0.00)?", "Confirm Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE bookings SET PaymentStatus = 'Fully Paid', BalanceDue = 0.00 WHERE BookingID = @id;",
                    new MySqlParameter("@id", selectedBookingId));

                MessageBox.Show("Booking marked as Fully Paid!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDashboardData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update payment: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Button5_Cancel_Click(object sender, EventArgs e)
        {
            if (selectedBookingId == -1)
            {
                MessageBox.Show("Please select a booking first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            if (row.Cells["Status"].Value.ToString() == "Cancelled")
            {
                MessageBox.Show("This booking is already cancelled.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to cancel this booking? Its wheels will be released back to availability.", "Cancel Booking", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE bookings SET BookingStatus = 'Cancelled' WHERE BookingID = @id;",
                    new MySqlParameter("@id", selectedBookingId));

                MessageBox.Show("Booking cancelled and wheels released.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDashboardData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to cancel booking: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Button6_ViewReceipt_Click(object sender, EventArgs e)
        {
            if (selectedBookingId == -1)
            {
                MessageBox.Show("Please select a booking first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            decimal total = Convert.ToDecimal(row.Cells["Total"].Value);
            decimal down = Convert.ToDecimal(row.Cells["Down Payment"].Value);
            decimal bal = Convert.ToDecimal(row.Cells["Balance"].Value);

            string receipt = "TAHANAN POTTERY WORKSHOP\n" +
                             "OFFICIAL RECEIPT\n" +
                             "----------------------------------------\n" +
                             $"OR Number:       {row.Cells["OR #"].Value}\n" +
                             $"Customer:        {row.Cells["Customer"].Value}\n" +
                             $"Contact:         {row.Cells["Contact"].Value}\n" +
                             $"Session Date:    {row.Cells["Date"].Value}\n" +
                             $"Time Slot:       {row.Cells["Time Slot"].Value}\n" +
                             $"Wheels Reserved: {row.Cells["Wheels"].Value}\n" +
                             "----------------------------------------\n" +
                             $"Total Amount:    ₱{total:N2}\n" +
                             $"Down Payment:    ₱{down:N2}\n" +
                             $"Balance Due:     ₱{bal:N2}\n" +
                             $"Payment Method:  {row.Cells["Method"].Value}\n" +
                             $"Payment Status:  {row.Cells["Payment"].Value}\n" +
                             $"Booking Status:  {row.Cells["Status"].Value}\n" +
                             "----------------------------------------";

            MessageBox.Show(receipt, "Official Receipt - " + row.Cells["OR #"].Value, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Button7_Refresh_Click(object sender, EventArgs e)
        {
            LoadDateFilters();
            LoadDashboardData();
        }

        // Empty Designer event 
        private void label1_Click(object sender, EventArgs e) { }
        private void label12_Click(object sender, EventArgs e) { }
        private void panel7_Paint(object sender, PaintEventArgs e) { }
    }
}
