using System.Drawing;
using System.Windows.Forms;

namespace demo_exc
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label labelTitle, labelInstruction, labelFragments, labelAssembly;
        private Label labelLogin, labelPassword, labelDatabaseNotice;
        private Label labelSliderInstruction, labelSliderStatus;
        private TextBox textBoxLogin, textBoxPassword;
        private PictureBox pictureBoxPart1, pictureBoxPart2, pictureBoxPart3, pictureBoxPart4;
        private Panel panelAssembly;
        private Button buttonCheckCaptcha, buttonLogin;
        private TrackBar trackBarCaptcha;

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
            this.labelInstruction = new Label { AutoSize = true, Font = new Font("Segoe UI", 10F), ForeColor = Color.FromArgb(85, 92, 101), Location = new Point(42, 76), Name = "labelInstruction", Text = "Введите данные и пройдите проверку, чтобы открыть меню." };
            this.labelFragments = new Label { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(35, 45, 55), Location = new Point(42, 143), Name = "labelFragments", Text = "ФРАГМЕНТЫ" };
            this.labelAssembly = new Label { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(35, 45, 55), Location = new Point(620, 143), Name = "labelAssembly", Text = "ОБЛАСТЬ СБОРКИ" };
            this.labelLogin = new Label { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(35, 45, 55), Location = new Point(320, 170), Name = "labelLogin", Text = "Логин" };
            this.labelPassword = new Label { AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(35, 45, 55), Location = new Point(320, 232), Name = "labelPassword", Text = "Пароль" };
            this.labelDatabaseNotice = new Label { Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(105, 105, 105), Location = new Point(320, 355), Name = "labelDatabaseNotice", Size = new Size(250, 54), Text = "До подключения БД вход работает в режиме предварительного просмотра." };
            this.labelSliderInstruction = new Label { AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(35, 45, 55), Location = new Point(320, 405), Name = "labelSliderInstruction", Text = "Передвиньте ползунок до конца" };
            this.labelSliderStatus = new Label { AutoSize = true, ForeColor = Color.FromArgb(85, 92, 101), Location = new Point(320, 457), Name = "labelSliderStatus", Text = "0 / 100" };
            this.textBoxLogin = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(320, 193), Name = "textBoxLogin", Size = new Size(250, 25), TabIndex = 0 };
            this.textBoxPassword = new TextBox { Font = new Font("Segoe UI", 10F), Location = new Point(320, 255), Name = "textBoxPassword", Size = new Size(250, 25), TabIndex = 1, UseSystemPasswordChar = true };
            this.pictureBoxPart1 = CreatePictureBox("pictureBoxPart1", 1, new Point(42, 175));
            this.pictureBoxPart2 = CreatePictureBox("pictureBoxPart2", 2, new Point(160, 175));
            this.pictureBoxPart3 = CreatePictureBox("pictureBoxPart3", 3, new Point(42, 295));
            this.pictureBoxPart4 = CreatePictureBox("pictureBoxPart4", 4, new Point(160, 295));
            this.panelAssembly = new Panel { BackColor = Color.LightGray, BorderStyle = BorderStyle.FixedSingle, Location = new Point(620, 175), Name = "panelAssembly", Size = new Size(202, 202), TabIndex = 8 };
            this.buttonCheckCaptcha = new Button { BackColor = Color.FromArgb(43, 107, 85), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(620, 405), Name = "buttonCheckCaptcha", Size = new Size(202, 44), TabIndex = 9, Text = "Проверить капчу", UseVisualStyleBackColor = false };
            this.buttonCheckCaptcha.FlatAppearance.BorderSize = 0;
            this.buttonCheckCaptcha.Click += new System.EventHandler(this.buttonCheckCaptcha_Click);
            this.buttonLogin = new Button { BackColor = Color.FromArgb(43, 107, 85), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(320, 300), Name = "buttonLogin", Size = new Size(250, 42), TabIndex = 2, Text = "Войти", UseVisualStyleBackColor = false };
            this.buttonLogin.FlatAppearance.BorderSize = 0;
            this.buttonLogin.Click += new System.EventHandler(this.buttonLogin_Click);
            this.trackBarCaptcha = new TrackBar { Location = new Point(320, 425), Maximum = 100, Minimum = 0, Name = "trackBarCaptcha", Size = new Size(250, 45), TabIndex = 3, TickStyle = TickStyle.None };
            this.trackBarCaptcha.ValueChanged += new System.EventHandler(this.trackBarCaptcha_ValueChanged);
            this.SuspendLayout();
            this.BackColor = Color.FromArgb(246, 247, 244);
            this.ClientSize = new Size(880, 520);
            this.Controls.AddRange(new Control[] { this.labelTitle, this.labelInstruction, this.labelFragments, this.labelAssembly, this.labelLogin, this.labelPassword, this.labelDatabaseNotice, this.labelSliderInstruction, this.labelSliderStatus, this.textBoxLogin, this.textBoxPassword, this.pictureBoxPart1, this.pictureBoxPart2, this.pictureBoxPart3, this.pictureBoxPart4, this.panelAssembly, this.buttonCheckCaptcha, this.buttonLogin, this.trackBarCaptcha });
            this.buttonLogin.Enabled = false;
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
            return new PictureBox { BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Location = location, Name = controlName, Size = new Size(100, 100), SizeMode = PictureBoxSizeMode.Zoom, Tag = tag, TabStop = false };
        }
    }
}
