using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace demo_exc
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            LoadCaptchaImages();
            pictureBoxPart4.Left = pictureBoxPart2.Right;
        }

        private PictureBox[] GetPictureBoxes()
        {
            return new[] { pictureBoxPart1, pictureBoxPart2, pictureBoxPart3, pictureBoxPart4 };
        }

        private void LoadCaptchaImages()
        {
            PictureBox[] pictureBoxes = GetPictureBoxes();
            for (int i = 0; i < pictureBoxes.Length; i++)
            {
                string imagePath = Path.Combine(
                    Application.StartupPath,
                    "Resources",
                    "Captcha",
                    "captcha-" + (i + 1) + ".png");
                byte[] imageBytes = File.ReadAllBytes(imagePath);
                using (MemoryStream stream = new MemoryStream(imageBytes))
                {
                    pictureBoxes[i].Image = new Bitmap(stream);
                }
            }
        }

        private void trackBarCaptcha_ValueChanged(object sender, EventArgs e)
        {
            pictureBoxPart4.Left = pictureBoxPart2.Right - trackBarCaptcha.Value;
            buttonLogin.Enabled = trackBarCaptcha.Value == 100;
            labelSliderStatus.Text = buttonLogin.Enabled
                ? "Фрагмент установлен"
                : "Сдвиньте фрагмент до конца";
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxLogin.Text) ||
                string.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                MessageBox.Show(
                    "Введите логин и пароль.",
                    "Вход",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (trackBarCaptcha.Value != 100)
            {
                MessageBox.Show(
                    "Сначала соберите изображение ползунком.",
                    "Вход",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // До подключения БД открываем меню только для предварительного просмотра.
            using (MenuForm menu = new MenuForm())
            {
                menu.ShowDialog(this);
            }
        }
    }
}
