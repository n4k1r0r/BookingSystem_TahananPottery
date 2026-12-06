using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BookingSystemTahananPottery
{
    public partial class SalesReportForm : Form
    {
        public SalesReportForm()
        {
            InitializeComponent();
            SetupControlsAndEvents();
            LoadSalesReport();
        }

        private void SetupControlsAndEvents()
        {
            // Configure DataGridView
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowHeadersVisible = false;

            // Populate Report Scope dropdown ("Time Picker" label)
            cmbTimeSlot.Items.Clear();
            cmbTimeSlot.Items.Add("Selected Date");
            cmbTimeSlot.Items.Add("All Dates");
            cmbTimeSlot.SelectedIndex = 0;

            // Populate Time Slot dropdown
            comboBox1.Items.Clear();
            comboBox1.Items.Add("All Slots");
            comboBox1.Items.Add("8:00 AM - 10:00 AM");
            comboBox1.Items.Add("11:00 AM - 1:00 PM");
            comboBox1.Items.Add("3:00 PM - 5:00 PM");
            comboBox1.Items.Add("7:00 PM - 9:00 PM");
            comboBox1.SelectedIndex = 0;

            // Refresh automatically when date or dropdowns change
            dateTimePicker1.ValueChanged += (s, e) => LoadSalesReport();
            cmbTimeSlot.SelectedIndexChanged += (s, e) => LoadSalesReport();
            comboBox1.SelectedIndexChanged += (s, e) => LoadSalesReport();

            // Wire Export to CSV button
            button2.Click += Button2_ExportCsv_Click;
        }

        private void LoadSalesReport()
        {
            try
            {
                List<string> conditions = new List<string> { "b.BookingStatus <> 'Cancelled'" };
                List<MySqlParameter> parameters = new List<MySqlParameter>();

                // Filter by selected date unless "All Dates" is picked
                if (cmbTimeSlot.SelectedIndex == 0)
                {
                    conditions.Add("b.BookingDate = @date");
                    parameters.Add(new MySqlParameter("@date", dateTimePicker1.Value.ToString("yyyy-MM-dd")));
                }

                // Filter by specific time slot if selected
                if (comboBox1.SelectedIndex > 0)
                {
                    conditions.Add("b.SlotID = @slotId");
                    parameters.Add(new MySqlParameter("@slotId", comboBox1.SelectedIndex));
                }

                string whereClause = "WHERE " + string.Join(" AND ", conditions);

                string query = $@"SELECT 
                                    b.ORNumber AS 'OR #',
                                    b.CustomerName AS 'Customer',
                                    DATE_FORMAT(b.BookingDate, '%Y-%m-%d') AS 'Date',
                                    t.SlotLabel AS 'Time Slot',
                                    b.WheelsReserved AS 'Wheels',
                                    b.TotalAmount AS 'Total Amount',
                                    CASE 
                                        WHEN b.PaymentStatus = 'Fully Paid' THEN b.TotalAmount 
                                        ELSE b.DownPayment 
                                    END AS 'Collected',
                                    b.BalanceDue AS 'Balance Due',
                                    b.PaymentMethod AS 'Method',
                                    b.PaymentStatus AS 'Payment Status'
                                  FROM bookings b
                                  LEFT JOIN timeslots t ON b.SlotID = t.SlotID
                                  {whereClause}
                                  ORDER BY b.BookingDate DESC, b.SlotID ASC, b.BookingID ASC;";

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters.ToArray());
                dataGridView1.DataSource = dt;

                // Compute summary KPIs from the breakdown rows
                int totalBookings = dt.Rows.Count;
                decimal totalCollected = 0m;
                decimal totalBalance = 0m;
                decimal totalBookedValue = 0m;

                foreach (DataRow row in dt.Rows)
                {
                    totalBookedValue += Convert.ToDecimal(row["Total Amount"]);
                    totalCollected += Convert.ToDecimal(row["Collected"]);
                    totalBalance += Convert.ToDecimal(row["Balance Due"]);
                }

                label8.Text = totalBookings.ToString();
                label10.Text = "₱" + totalBalance.ToString("N2");
                label9.Text = "₱" + totalCollected.ToString("N2");
                label13.Text = $"Total Revenue:  ₱{totalCollected:N2}";
                label14.Text = $"Gross Booked: ₱{totalBookedValue:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales report: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string period = cmbTimeSlot.SelectedIndex == 0
                ? dateTimePicker1.Value.ToString("MMMM dd, yyyy")
                : "All Dates";
            string slotText = comboBox1.Text;

            string reportSummary = "TAHANAN POTTERY WORKSHOP\n" +
                                   "DAILY SALES SUMMARY REPORT\n" +
                                   "========================================\n" +
                                   $"Report Period:    {period}\n" +
                                   $"Time Slot:        {slotText}\n" +
                                   "----------------------------------------\n" +
                                   $"Active Bookings:  {label8.Text}\n" +
                                   $"Cash Collected:   {label9.Text}\n" +
                                   $"Pending Balance:  {label10.Text}\n" +
                                   "========================================\n" +
                                   $"Generated On:     {DateTime.Now:yyyy-MM-dd hh:mm tt}";

            MessageBox.Show(reportSummary, "Sales Report Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Button2_ExportCsv_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No sales records to export for the selected filter.", "Empty Report", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv";
                string dateTag = cmbTimeSlot.SelectedIndex == 0
                    ? dateTimePicker1.Value.ToString("yyyy-MM-dd")
                    : "AllDates";
                sfd.FileName = $"TahananPottery_SalesReport_{dateTag}.csv";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    StringBuilder sb = new StringBuilder();

                    // Write column headers
                    string[] headers = dataGridView1.Columns
                        .Cast<DataGridViewColumn>()
                        .Select(col => "\"" + col.HeaderText.Replace("\"", "\"\"") + "\"")
                        .ToArray();
                    sb.AppendLine(string.Join(",", headers));

                    // Write data rows
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        string[] cells = row.Cells
                            .Cast<DataGridViewCell>()
                            .Select(cell => "\"" + (cell.Value?.ToString() ?? "").Replace("\"", "\"\"") + "\"")
                            .ToArray();
                        sb.AppendLine(string.Join(",", cells));
                    }

                    // Write summary footer
                    sb.AppendLine();
                    sb.AppendLine($"\"Total Bookings\",\"{label8.Text}\"");
                    sb.AppendLine($"\"Total Collected\",\"{label9.Text}\"");
                    sb.AppendLine($"\"Pending Balance\",\"{label10.Text}\"");

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Sales report exported successfully to:\n" + sfd.FileName, "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to export CSV: " + ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Empty Designer event stubs kept intact
        private void panel4_Paint(object sender, PaintEventArgs e) { }
        private void label11_Click(object sender, EventArgs e) { }
    }
}
