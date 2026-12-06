using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookingSystemTahananPottery
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            loadform(new DashboardForm());
        }


        public void loadform(object nextForm)
        {
            this.mainpanel.SuspendLayout(); // Pansamantalang i-pause ang rendering para maiwasan ang lag

            if (this.mainpanel.Controls.Count > 0)
            {
                Control oldForm = this.mainpanel.Controls[0];
                this.mainpanel.Controls.Remove(oldForm);
                oldForm.Dispose(); // Linisin sa memory para hindi bumigat
            }

            Form f = nextForm as Form;
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;

            this.mainpanel.Controls.Add(f);
            this.mainpanel.Tag = f;
            f.Show();

            this.mainpanel.ResumeLayout(true); // I-resume ang rendering

        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btndashboard_Click(object sender, EventArgs e)
        {
            loadform(new DashboardForm());

        }

        private void btnsales_Click(object sender, EventArgs e)
        {

            loadform(new SalesReportForm());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void mainpanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnhome_Click(object sender, EventArgs e)
        {
            // Magtanong muna kung sigurado na bang mag-log out
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Buksan ulit ang LOGIN form (Siguraduhing 'LOGIN' ang eksaktong pangalan ng form file mo)
                LoginForm loginForm = new LoginForm();
                loginForm.Show();

                // Isara o itago ang kasalukuyang form
                this.Hide();
            }
        }
    }
}
