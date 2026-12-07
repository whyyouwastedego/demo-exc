using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace demo_exc
{
    public partial class LoginForm : Form
    {
        private readonly int[] correctOrder = { 2, 1, 4, 3 };
        private readonly List<int> userOrder = new List<int>();
        private readonly Dictionary<PictureBox, (Control parent, Point location, Size size)> originalPositions =
            new Dictionary<PictureBox, (Control, Point, Size)>();
        private bool captchaPassed;

        public LoginForm()
        {
            InitializeComponent();
            LoadCaptchaImages();

            foreach (PictureBox pictureBox in GetPictureBoxes())
            {
                originalPositions[pictureBox] = (pictureBox.Parent, pictureBox.Location, pictureBox.Size);
                pictureBox.Click += PictureBox_Click;
            }
        }

        private PictureBox[] GetPictureBoxes()
        {
            return new[] { pictureBoxPart1, pictureBoxPart2, pictureBoxPart3, pictureBoxPart4 };
        }

        private void LoadCaptchaImages()
        {
            for (int tag = 1; tag <= 4; tag++)
            {
                string imagePath = Path.Combine(
                    Application.StartupPath,
                    "Resources",
                    "Captcha",
                    "captcha-" + tag + ".png");

                byte[] imageBytes = File.ReadAllBytes(imagePath);
                using (MemoryStream stream = new MemoryStream(imageBytes))
                {
                    GetPictureBoxByTag(tag).Image = new Bitmap(stream);
                }
            }
        }

        private PictureBox GetPictureBoxByTag(int tag)
        {
            foreach (PictureBox pictureBox in GetPictureBoxes())
            {
                if (Convert.ToInt32(pictureBox.Tag) == tag)
                {
                    return pictureBox;
                }
            }

            throw new InvalidOperationException("Не найден фрагмент капчи с номером " + tag + ".");
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            PictureBox selectedPicture = sender as PictureBox;
            if (selectedPicture == null || !selectedPicture.Enabled || captchaPassed)
            {
                return;
            }

            int imageTag = Convert.ToInt32(selectedPicture.Tag);
            userOrder.Add(imageTag);

            Point targetPosition = GetTargetPosition(userOrder.Count - 1);
            MovePicture(selectedPicture, targetPosition);
            selectedPicture.Enabled = false;
        }

        private Point GetTargetPosition(int position)
        {
            switch (position)
            {
                case 0: return new Point(0, 0);
                case 1: return new Point(100, 0);
                case 2: return new Point(0, 100);
                case 3: return new Point(100, 100);
                default: throw new ArgumentOutOfRangeException(nameof(position));
            }
        }

        private void MovePicture(PictureBox pictureBox, Point targetPosition)
        {
            pictureBox.Parent = panelAssembly;
            pictureBox.Location = targetPosition;
            pictureBox.Size = new Size(100, 100);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.BringToFront();
        }

        private void buttonCheckCaptcha_Click(object sender, EventArgs e)
        {
            if (userOrder.Count < 4)
            {
                MessageBox.Show(
                    "Необходимо выбрать все четыре изображения!",
                    "Проверка капчи",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            bool isCorrect = true;
            for (int i = 0; i < correctOrder.Length; i++)
            {
                if (userOrder[i] != correctOrder[i])
                {
                    isCorrect = false;
                    break;
                }
            }

            if (isCorrect)
            {
                captchaPassed = true;
                MessageBox.Show(
                    "Капча успешно пройдена!",
                    "Проверка капчи",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    "Неверная последовательность!",
                    "Проверка капчи",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                ClearCapcha();
            }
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

            if (!captchaPassed)
            {
                MessageBox.Show(
                    "Сначала соберите изображение и проверьте капчу.",
                    "Вход",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (trackBarCaptcha.Value != trackBarCaptcha.Maximum)
            {
                MessageBox.Show(
                    "Передвиньте ползунок до конца.",
                    "Вход",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // До подключения базы показываем меню в режиме просмотра.
            using (MenuForm menu = new MenuForm())
            {
                menu.ShowDialog(this);
            }
        }

        private void trackBarCaptcha_ValueChanged(object sender, EventArgs e)
        {
            bool sliderPassed = trackBarCaptcha.Value == trackBarCaptcha.Maximum;
            buttonLogin.Enabled = sliderPassed;
            labelSliderStatus.Text = sliderPassed
                ? "Проверка пройдена"
                : trackBarCaptcha.Value + " / " + trackBarCaptcha.Maximum;
        }

        private void ClearCapcha()
        {
            foreach (KeyValuePair<PictureBox, (Control parent, Point location, Size size)> item in originalPositions)
            {
                PictureBox pictureBox = item.Key;
                pictureBox.Parent = item.Value.parent;
                pictureBox.Location = item.Value.location;
                pictureBox.Size = item.Value.size;
                pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                pictureBox.Enabled = true;
                pictureBox.BringToFront();
            }

            userOrder.Clear();
            captchaPassed = false;
        }
    }
}
