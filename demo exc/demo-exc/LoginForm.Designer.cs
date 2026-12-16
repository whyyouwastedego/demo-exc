using System.Drawing;
using System.Windows.Forms;

namespace demo_exc
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label labelLogin, labelPassword, labelCaptcha, labelSliderStatus;
        private TextBox textBoxLogin, textBoxPassword;
        private PictureBox pictureBoxPart1, pictureBoxPart2, pictureBoxPart3, pictureBoxPart4;
        private Panel panelAssembly;
        private TrackBar trackBarCaptcha;
        private Button buttonLogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            if (disposing)
            {
                foreach (PictureBox pictureBox in GetPictureBoxes())
                    if (pictureBox.Image != null) pictureBox.Image.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.labelLogin = new Label { AutoSize = true, Location = new Point(20, 20), Name = "labelLogin", Text = "Логин" };
            this.textBoxLogin = new TextBox { Location = new Point(20, 42), Name = "textBoxLogin", Size = new Size(220, 23), TabIndex = 0 };
            this.labelPassword = new Label { AutoSize = true, Location = new Point(20, 82), Name = "labelPassword", Text = "Пароль" };
            this.textBoxPassword = new TextBox { Location = new Point(20, 104), Name = "textBoxPassword", Size = new Size(220, 23), TabIndex = 1, UseSystemPasswordChar = true };
            this.buttonLogin = new Button { Enabled = true, Location = new Point(20, 145), Name = "buttonLogin", Size = new Size(220, 32), TabIndex = 2, Text = "Проверить" };
            this.buttonLogin.Click += new System.EventHandler(this.buttonLogin_Click);

            this.panelAssembly = new Panel { BackColor = SystemColors.ControlDark, BorderStyle = BorderStyle.FixedSingle, Location = new Point(300, 20), Name = "panelAssembly", Size = new Size(202, 202), TabIndex = 3 };
            this.pictureBoxPart1 = CreatePictureBox("pictureBoxPart1", 1, new Point(300, 20));
            this.pictureBoxPart2 = CreatePictureBox("pictureBoxPart2", 2, new Point(400, 20));
            this.pictureBoxPart3 = CreatePictureBox("pictureBoxPart3", 3, new Point(300, 120));
            this.pictureBoxPart4 = CreatePictureBox("pictureBoxPart4", 4, new Point(500, 120));
            this.labelCaptcha = new Label { AutoSize = true, Location = new Point(300, 238), Name = "labelCaptcha", Text = "Капча: сдвиньте фрагмент" };
            this.trackBarCaptcha = new TrackBar { Location = new Point(300, 258), Maximum = 100, Minimum = 0, Name = "trackBarCaptcha", Size = new Size(202, 45), TabIndex = 4, TickStyle = TickStyle.None };
            this.trackBarCaptcha.ValueChanged += new System.EventHandler(this.trackBarCaptcha_ValueChanged);
            this.labelSliderStatus = new Label { AutoSize = true, Location = new Point(300, 306), Name = "labelSliderStatus", Text = "Фрагмент не установлен" };

            this.SuspendLayout();
            this.ClientSize = new Size(620, 340);
            this.Controls.AddRange(new Control[] { this.labelLogin, this.textBoxLogin, this.labelPassword, this.textBoxPassword, this.buttonLogin, this.panelAssembly, this.pictureBoxPart1, this.pictureBoxPart2, this.pictureBoxPart3, this.pictureBoxPart4, this.labelCaptcha, this.trackBarCaptcha, this.labelSliderStatus });
            this.panelAssembly.SendToBack();
            this.pictureBoxPart1.BringToFront();
            this.pictureBoxPart2.BringToFront();
            this.pictureBoxPart3.BringToFront();
            this.pictureBoxPart4.BringToFront();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Вход";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private PictureBox CreatePictureBox(string controlName, int tag, Point location)
        {
            return new PictureBox { BackColor = SystemColors.Control, BorderStyle = BorderStyle.FixedSingle, Location = location, Name = controlName, Size = new Size(100, 100), SizeMode = PictureBoxSizeMode.StretchImage, Tag = tag, TabStop = false };
        }
    }
}

