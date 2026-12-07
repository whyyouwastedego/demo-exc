using System.Drawing;
using System.Windows.Forms;

namespace demo_exc
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label labelTitle, labelInstruction, labelLogin, labelPassword, labelSlider, labelSliderStatus, labelDatabaseNotice;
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
            this.labelTitle = new Label { AutoSize = true, Font = new Font("Segoe UI", 20F, FontStyle.Bold), ForeColor = Color.FromArgb(35, 45, 55), Location = new Point(38, 24), Name = "labelTitle", Text = "Вход в книжный магазин" };
            this.labelInstruction = new Label { AutoSize = true, Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(85, 92, 101), Location = new Point(42, 76), Name = "labelInstruction", Text = "Введите данные и сдвиньте фрагмент на свободное место." };
            this.labelLogin = new Label { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(42, 145), Name = "labelLogin", Text = "Логин" };
            this.textBoxLogin = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(42, 170), Name = "textBoxLogin", Size = new Size(220, 25), TabIndex = 0 };
            this.labelPassword = new Label { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(42, 215), Name = "labelPassword", Text = "Пароль" };
            this.textBoxPassword = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(42, 240), Name = "textBoxPassword", Size = new Size(220, 25), TabIndex = 1, UseSystemPasswordChar = true };
            this.buttonLogin = new Button { BackColor = Color.FromArgb(43, 107, 85), Enabled = false, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(42, 300), Name = "buttonLogin", Size = new Size(220, 44), TabIndex = 2, Text = "Войти", UseVisualStyleBackColor = false };
            this.buttonLogin.FlatAppearance.BorderSize = 0;
            this.buttonLogin.Click += new System.EventHandler(this.buttonLogin_Click);
            this.panelAssembly = new Panel { BackColor = Color.LightGray, BorderStyle = BorderStyle.FixedSingle, Location = new Point(320, 120), Name = "panelAssembly", Size = new Size(202, 202), TabIndex = 3 };
            this.pictureBoxPart1 = CreatePictureBox("pictureBoxPart1", 1, new Point(320, 120));
            this.pictureBoxPart2 = CreatePictureBox("pictureBoxPart2", 2, new Point(420, 120));
            this.pictureBoxPart3 = CreatePictureBox("pictureBoxPart3", 3, new Point(320, 220));
            this.pictureBoxPart4 = CreatePictureBox("pictureBoxPart4", 4, new Point(520, 220));
            this.labelSlider = new Label { AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(35, 45, 55), Location = new Point(320, 348), Name = "labelSlider", Text = "Сдвиньте последний фрагмент" };
            this.trackBarCaptcha = new TrackBar { Location = new Point(320, 372), Maximum = 100, Minimum = 0, Name = "trackBarCaptcha", Size = new Size(202, 45), TabIndex = 4, TickStyle = TickStyle.None };
            this.trackBarCaptcha.ValueChanged += new System.EventHandler(this.trackBarCaptcha_ValueChanged);
            this.labelSliderStatus = new Label { AutoSize = true, ForeColor = Color.FromArgb(85, 92, 101), Location = new Point(320, 416), Name = "labelSliderStatus", Text = "Сдвиньте фрагмент до конца" };
            this.labelDatabaseNotice = new Label { AutoSize = false, Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(105, 105, 105), Location = new Point(42, 370), Name = "labelDatabaseNotice", Size = new Size(220, 70), Text = "Проверка логина и пароля будет подключена следующим этапом." };
            this.SuspendLayout();
            this.BackColor = Color.FromArgb(246, 247, 244);
            this.ClientSize = new Size(760, 470);
            this.Controls.AddRange(new Control[] { this.labelTitle, this.labelInstruction, this.labelLogin, this.textBoxLogin, this.labelPassword, this.textBoxPassword, this.buttonLogin, this.panelAssembly, this.pictureBoxPart1, this.pictureBoxPart2, this.pictureBoxPart3, this.pictureBoxPart4, this.labelSlider, this.trackBarCaptcha, this.labelSliderStatus, this.labelDatabaseNotice });
            this.panelAssembly.SendToBack();
            this.pictureBoxPart1.BringToFront();
            this.pictureBoxPart2.BringToFront();
            this.pictureBoxPart3.BringToFront();
            this.pictureBoxPart4.BringToFront();
            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Книжный магазин — вход";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private PictureBox CreatePictureBox(string controlName, int tag, Point location)
        {
            return new PictureBox { BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Location = location, Name = controlName, Size = new Size(100, 100), SizeMode = PictureBoxSizeMode.StretchImage, Tag = tag, TabStop = false };
        }
    }
}
