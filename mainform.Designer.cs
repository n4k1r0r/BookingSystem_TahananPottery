namespace BookingSystemTahananPottery
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            panelside = new Panel();
            pictureBox4 = new PictureBox();
            label2 = new Label();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            btnlogout = new Button();
            btnsales = new Button();
            btndashboard = new Button();
            panelheader = new Panel();
            button4 = new Button();
            mainpanel = new Panel();
            panelside.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelheader.SuspendLayout();
            SuspendLayout();
            // 
            // panelside
            // 
            panelside.BackColor = Color.FromArgb(128, 64, 0);
            panelside.BackgroundImage = (Image)resources.GetObject("panelside.BackgroundImage");
            panelside.Controls.Add(pictureBox4);
            panelside.Controls.Add(label2);
            panelside.Controls.Add(pictureBox3);
            panelside.Controls.Add(pictureBox2);
            panelside.Controls.Add(pictureBox1);
            panelside.Controls.Add(btnlogout);
            panelside.Controls.Add(btnsales);
            panelside.Controls.Add(btndashboard);
            panelside.Dock = DockStyle.Left;
            panelside.Location = new Point(0, 0);
            panelside.Name = "panelside";
            panelside.Size = new Size(236, 681);
            panelside.TabIndex = 2;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.Transparent;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(13, 433);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(40, 32);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 8;
            pictureBox4.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(255, 224, 192);
            label2.Location = new Point(27, 52);
            label2.Name = "label2";
            label2.Size = new Size(187, 25);
            label2.TabIndex = 1;
            label2.Text = "TAHANAN POTTERY";
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(28, 80);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(186, 155);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(13, 356);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(40, 32);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(13, 276);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(40, 32);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // btnlogout
            // 
            btnlogout.BackColor = Color.Transparent;
            btnlogout.FlatStyle = FlatStyle.Flat;
            btnlogout.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnlogout.ForeColor = Color.White;
            btnlogout.Location = new Point(1, 419);
            btnlogout.Name = "btnlogout";
            btnlogout.Size = new Size(236, 59);
            btnlogout.TabIndex = 6;
            btnlogout.Text = "LOG OUT";
            btnlogout.UseVisualStyleBackColor = false;
            btnlogout.Click += btnhome_Click;
            // 
            // btnsales
            // 
            btnsales.BackColor = Color.Transparent;
            btnsales.FlatStyle = FlatStyle.Flat;
            btnsales.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnsales.ForeColor = Color.White;
            btnsales.Location = new Point(1, 341);
            btnsales.Name = "btnsales";
            btnsales.Size = new Size(236, 59);
            btnsales.TabIndex = 5;
            btnsales.Text = "SALES";
            btnsales.UseVisualStyleBackColor = false;
            btnsales.Click += btnsales_Click;
            // 
            // btndashboard
            // 
            btndashboard.BackColor = Color.Transparent;
            btndashboard.FlatStyle = FlatStyle.Flat;
            btndashboard.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btndashboard.ForeColor = Color.White;
            btndashboard.Location = new Point(1, 260);
            btndashboard.Name = "btndashboard";
            btndashboard.Size = new Size(236, 59);
            btndashboard.TabIndex = 4;
            btndashboard.Text = "DASHBOARD";
            btndashboard.UseVisualStyleBackColor = false;
            btndashboard.Click += btndashboard_Click;
            // 
            // panelheader
            // 
            panelheader.BackColor = Color.FromArgb(128, 64, 0);
            panelheader.BackgroundImage = (Image)resources.GetObject("panelheader.BackgroundImage");
            panelheader.Controls.Add(button4);
            panelheader.Dock = DockStyle.Top;
            panelheader.Location = new Point(236, 0);
            panelheader.Name = "panelheader";
            panelheader.Size = new Size(1046, 35);
            panelheader.TabIndex = 3;
            panelheader.Paint += panel2_Paint;
            // 
            // button4
            // 
            button4.BackColor = Color.Transparent;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.White;
            button4.Location = new Point(1005, 3);
            button4.Name = "button4";
            button4.Size = new Size(29, 30);
            button4.TabIndex = 7;
            button4.Text = "X";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // mainpanel
            // 
            mainpanel.Dock = DockStyle.Fill;
            mainpanel.Location = new Point(236, 35);
            mainpanel.Name = "mainpanel";
            mainpanel.Size = new Size(1046, 646);
            mainpanel.TabIndex = 4;
            mainpanel.Paint += mainpanel_Paint;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 224, 192);
            ClientSize = new Size(1282, 681);
            Controls.Add(mainpanel);
            Controls.Add(panelheader);
            Controls.Add(panelside);
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Management Portal";
            panelside.ResumeLayout(false);
            panelside.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelheader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelside;
        private Panel panelheader;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Button btnlogout;
        private Button btnsales;
        private Button btndashboard;
        private Button button4;
        private Panel mainpanel;
        private Label label2;
        private PictureBox pictureBox4;
    }
}