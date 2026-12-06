using Microsoft.VisualBasic;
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
    public partial class BookingForm : Form
    {
        private const decimal PricePerWheel = 1200m;
        private int availableWheels = 10;

        public BookingForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            panel1.Anchor = AnchorStyles.None;
            panel2.Anchor = AnchorStyles.None;
            panel3.Anchor = AnchorStyles.None;

            dtpDate.MinDate = DateTime.Today;
            cmbTimeSlot.Items.Clear();
            cmbTimeSlot.Items.Add("8:00 AM - 10:00 AM");
            cmbTimeSlot.Items.Add("11:00 AM - 1:00 PM");
            cmbTimeSlot.Items.Add("3:00 PM - 5:00 PM");
            cmbTimeSlot.Items.Add("7:00 PM - 9:00 PM");
            cmbTimeSlot.SelectedIndex = 0;

            dtpDate.ValueChanged += (s, args) => UpdateAvailableWheels();
            cmbTimeSlot.SelectedIndexChanged += (s, args) => UpdateAvailableWheels();

            UpdateAvailableWheels();

            txtContact.MaxLength = 11;
            txtContact.KeyPress += (s, args) =>
            {
                if (!char.IsControl(args.KeyChar) && !char.IsDigit(args.KeyChar))
                {
                    args.Handled = true;
                }
            };

        }

        private void btnHome_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void panel4_Paint(object sender, PaintEventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
        private void label11_Click(object sender, EventArgs e) { }
        private void radioButton2_CheckedChanged(object sender, EventArgs e) { }
        private void label14_Click(object sender, EventArgs e) { }
        private void label18_Click(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void booking_reg_Load(object sender, EventArgs e)
        {
            UpdateAvailableWheels();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateAvailableWheels();
        }

        private void UpdateAvailableWheels()
        {
            if (cmbTimeSlot.SelectedIndex == -1) return;

            try
            {
                int slotId = cmbTimeSlot.SelectedIndex + 1;
                string sql = @"SELECT IFNULL(SUM(WheelsReserved), 0)
                               FROM bookings
                               WHERE BookingDate = @date
                                 AND SlotID = @slotId
                                 AND BookingStatus <> 'Cancelled';";

                object result = DatabaseHelper.ExecuteScalar(sql,
                    new MySqlParameter("@date", dtpDate.Value.ToString("yyyy-MM-dd")),
                    new MySqlParameter("@slotId", slotId));

                int booked = Convert.ToInt32(result);
                availableWheels = Math.Max(0, 10 - booked);

                label4.Text = " " + availableWheels + " of 10 wheels available";

                if (availableWheels == 0)
                {
                    panel4.BackColor = Color.FromArgb(255, 224, 224); // Soft red background
                    label4.ForeColor = Color.DarkRed;
                    label4.Text = "• 0 of 10 wheels available (Fully Booked)";

                    numWheels.Minimum = 0;
                    numWheels.Maximum = 0;
                    numWheels.Value = 0;
                    btnRegister.Enabled = false;
                }
                else
                {
                    panel4.BackColor = Color.FromArgb(224, 242, 233); // Original soft green background
                    label4.ForeColor = Color.DarkGreen;

                    btnRegister.Enabled = true;
                    numWheels.Maximum = availableWheels;
                    numWheels.Minimum = 1;
                    if (numWheels.Value < 1) numWheels.Value = 1;
                    if (numWheels.Value > availableWheels) numWheels.Value = availableWheels;
                }


                ComputeBooking();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking wheel availability: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ComputeBooking()
        {
            int wheels = (int)numWheels.Value;
            decimal total = wheels * PricePerWheel;
            decimal downPayment = total * 0.50m;
            decimal balance = total - downPayment;

            lblTotal.Text = "₱" + total.ToString("N2");
            lblDownPayment.Text = "₱" + downPayment.ToString("N2");
            lblBalance.Text = "₱" + balance.ToString("N2");
        }

        private void numWheels_ValueChanged(object sender, EventArgs e)
        {
            ComputeBooking();
        }

        private string GenerateNextORNumber()
        {
            object result = DatabaseHelper.ExecuteScalar("SELECT IFNULL(MAX(BookingID), 0) + 1 FROM bookings;");
            int nextId = Convert.ToInt32(result);
            return "OR-" + nextId.ToString("D4");
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (availableWheels <= 0)
            {
                MessageBox.Show("No wheels available for the selected date and time slot.", "Fully Booked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Please enter customer name.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContact.Text))
            {
                MessageBox.Show("Please enter contact number.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContact.Focus();
                return;
            }

            string contact = txtContact.Text.Trim();
            if (contact.Length != 11 || !contact.StartsWith("09"))
            {
                MessageBox.Show("Please enter a valid 11-digit mobile number starting with 09 (e.g., 09171234567).",
                    "Invalid Contact Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContact.Focus();
                return;
            }


            if (cmbTimeSlot.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a time slot.");
                return;
            }

            if (!rdoCash.Checked && !rdoGCash.Checked && !rdoBank.Checked)
            {
                MessageBox.Show("Please select a payment method.");
                return;
            }

            ComputeBooking();

            int wheels = (int)numWheels.Value;
            decimal total = wheels * PricePerWheel;
            decimal downPayment = total * 0.50m;
            decimal balance = total - downPayment;
            int slotId = cmbTimeSlot.SelectedIndex + 1;
            string paymentMethod = rdoCash.Checked ? "Cash" : rdoGCash.Checked ? "GCash" : "Bank Transfer";

            string summary = "BOOKING SUMMARY\n\n" +
                             "Customer: " + txtCustomerName.Text.Trim() + "\n" +
                             "Contact: " + txtContact.Text.Trim() + "\n" +
                             "Date: " + dtpDate.Value.ToShortDateString() + "\n" +
                             "Time: " + cmbTimeSlot.Text + "\n" +
                             "Wheels Needed: " + wheels + "\n" +
                             "Price per Wheel: ₱" + PricePerWheel.ToString("N2") + "\n" +
                             "Total: " + lblTotal.Text + "\n" +
                             "Down Payment (50%): " + lblDownPayment.Text + "\n" +
                             "Balance: " + lblBalance.Text + "\n" +
                             "Payment Method: " + paymentMethod + "\n\n" +
                             "Confirm and save this booking?";

            DialogResult confirm = MessageBox.Show(summary, "Confirm Booking", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                string orNumber = GenerateNextORNumber();

                string insertSql = @"INSERT INTO bookings
                    (ORNumber, CustomerName, ContactNumber, BookingDate, SlotID, WheelsReserved,
                     TotalAmount, DownPayment, BalanceDue, PaymentMethod, PaymentStatus, BookingStatus)
                    VALUES
                    (@or, @name, @contact, @date, @slotId, @wheels,
                     @total, @down, @balance, @method, 'Down Payment Paid', 'Confirmed');";

                DatabaseHelper.ExecuteNonQuery(insertSql,
                    new MySqlParameter("@or", orNumber),
                    new MySqlParameter("@name", txtCustomerName.Text.Trim()),
                    new MySqlParameter("@contact", txtContact.Text.Trim()),
                    new MySqlParameter("@date", dtpDate.Value.ToString("yyyy-MM-dd")),
                    new MySqlParameter("@slotId", slotId),
                    new MySqlParameter("@wheels", wheels),
                    new MySqlParameter("@total", total),
                    new MySqlParameter("@down", downPayment),
                    new MySqlParameter("@balance", balance),
                    new MySqlParameter("@method", paymentMethod));

                MessageBox.Show(
                    "Thank you for booking with TAHANAN POTTERY!\n\n" +
                    "Official Receipt No.: " + orNumber + "\n" +
                    "Your booking has been saved.\n" +
                    "We look forward to seeing you!",
                    "Booking Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtCustomerName.Clear();
                txtContact.Clear();
                numWheels.Value = 1;
                UpdateAvailableWheels();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save booking: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHome_Click_1(object sender, EventArgs e)
        {
            WelcomeForm home = new WelcomeForm();
            home.Show();
            this.Hide();
        }

        private void PaymentMethod_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton selectedRadio = sender as RadioButton;

            if (selectedRadio != null && selectedRadio.Checked)
            {
                if (selectedRadio != rdoCash) rdoCash.Checked = false;
                if (selectedRadio != rdoGCash) rdoGCash.Checked = false;
                if (selectedRadio != rdoBank) rdoBank.Checked = false;

                panelcash.BackColor = Color.FromArgb(250, 235, 215);
                rdoCash.ForeColor = Color.FromArgb(139, 69, 19);
                rdoCash.BackColor = Color.Transparent;

                panelgcash.BackColor = Color.FromArgb(250, 235, 215);
                rdoGCash.ForeColor = Color.FromArgb(139, 69, 19);
                rdoGCash.BackColor = Color.Transparent;

                panelbank.BackColor = Color.FromArgb(250, 235, 215);
                rdoBank.ForeColor = Color.FromArgb(139, 69, 19);
                rdoBank.BackColor = Color.Transparent;

                if (rdoCash.Checked)
                {
                    panelcash.BackColor = Color.FromArgb(139, 69, 19);
                    rdoCash.ForeColor = Color.White;
                    rdoCash.BackColor = Color.Transparent;
                }
                else if (rdoGCash.Checked)
                {
                    panelgcash.BackColor = Color.FromArgb(139, 69, 19);
                    rdoGCash.ForeColor = Color.White;
                    rdoGCash.BackColor = Color.Transparent;
                }
                else if (rdoBank.Checked)
                {
                    panelbank.BackColor = Color.FromArgb(139, 69, 19);
                    rdoBank.ForeColor = Color.White;
                    rdoBank.BackColor = Color.Transparent;
                }
            }
        }
    }
}
