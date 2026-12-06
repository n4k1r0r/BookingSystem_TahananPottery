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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            panel1.Anchor = AnchorStyles.None;
            panel2.Anchor = AnchorStyles.None;
            panel3.Anchor = AnchorStyles.None;
            panel4.Anchor = AnchorStyles.None;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            WelcomeForm form = new WelcomeForm();
            form.Show();
            this.Hide();
        }

        private void txtusername_TextChanged(object sender, EventArgs e) { }

        private void btnLOGIN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter both username and password!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "SELECT * FROM Users WHERE Username = @username AND Password = @password;";
                DataTable dt = DatabaseHelper.ExecuteQuery(query,
                    new MySqlParameter("@username", txtUsername.Text.Trim()),
                    new MySqlParameter("@password", txtPassword.Text.Trim())
                );

                if (dt.Rows.Count > 0)
                {
                    MainForm mainForm = new MainForm();
                    mainForm.FormClosed += (s, args) => this.Show();
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LOGIN_Load(object sender, EventArgs e) { }

        private void txtPassword_TextChanged(object sender, EventArgs e) { }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPass.Checked)
            {
                txtPassword.UseSystemPasswordChar = true;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = false;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Please contact the studio manager or system administrator to reset your staff password.", "Password Recovery", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
