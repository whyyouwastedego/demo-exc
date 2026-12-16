using System;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using demo_exc.Properties;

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
            labelSliderStatus.Text = trackBarCaptcha.Value == 100
                ? "Фрагмент установлен"
                : "Сдвиньте фрагмент до конца";
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string login = textBoxLogin.Text.Trim();
            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show(
                    "Сначала введи логин, чтобы система знала, какую учётную запись проверять.",
                    "Проверка капчи",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                textBoxLogin.Focus();
                return;
            }

            try
            {
                if (trackBarCaptcha.Value != 100)
                {
                    string captchaMessage;
                    RegisterFailedCaptchaAttempt(login, out captchaMessage);
                    MessageBox.Show(captchaMessage, "Проверка капчи", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBoxPassword.Text))
                {
                    MessageBox.Show(
                        "Капча собрана. Теперь введи пароль.",
                        "Вход",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    textBoxPassword.Focus();
                    return;
                }

                string role;
                string errorMessage;
                if (!TryAuthenticate(login, textBoxPassword.Text, out role, out errorMessage))
                {
                    MessageBox.Show(errorMessage, "Вход", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (MenuForm menu = new MenuForm(role))
                {
                    menu.ShowDialog(this);
                }
            }
            catch (SqlException exception)
            {
                MessageBox.Show(
                    "Не удалось проверить учётную запись в BookstoreDB. Проверь подключение и наличие таблицы Accounts.\n\n" + exception.Message,
                    "Ошибка базы данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RegisterFailedCaptchaAttempt(string login, out string message)
        {
            message = null;
            string connectionString = Settings.Default.BookstoreDBConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(
                    "UPDATE dbo.Accounts SET FailedAttempts = FailedAttempts + 1, " +
                    "IsBlocked = CASE WHEN FailedAttempts + 1 >= 3 THEN 1 ELSE 0 END " +
                    "OUTPUT inserted.FailedAttempts, inserted.IsBlocked " +
                    "WHERE Login = @login AND IsBlocked = 0;",
                    connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int attempts = reader.GetInt32(0);
                            bool isBlocked = reader.GetBoolean(1);

                            message = isBlocked
                                ? "Три неудачные попытки. Учётная запись заблокирована."
                                : "Капча не собрана. Неудачная попытка: " + attempts + " из 3.";
                            return;
                        }
                    }
                }

                using (SqlCommand command = new SqlCommand(
                    "SELECT IsBlocked FROM dbo.Accounts WHERE Login = @login;",
                    connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    object result = command.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                    {
                        message = "Аккаунт с таким логином не найден.";
                    }
                    else
                    {
                        message = "Эта учётная запись уже заблокирована.";
                    }
                }
            }
        }

        private bool TryAuthenticate(string login, string password, out string role, out string errorMessage)
        {
            role = null;
            errorMessage = null;
            string passwordHash = AccountSecurity.GetPasswordHash(password);
            string connectionString = Settings.Default.BookstoreDBConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                int accountId;
                string savedPasswordHash;
                int failedAttempts;
                bool isBlocked;

                using (SqlCommand command = new SqlCommand(
                    "SELECT AccountID, PasswordHash, FailedAttempts, IsBlocked, UserRole FROM dbo.Accounts WHERE Login = @login;",
                    connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            errorMessage = "Неверный логин или пароль.";
                            return false;
                        }

                        accountId = reader.GetInt32(0);
                        savedPasswordHash = reader.GetString(1);
                        failedAttempts = reader.GetInt32(2);
                        isBlocked = reader.GetBoolean(3);
                        role = reader.GetString(4);
                    }
                }

                if (isBlocked)
                {
                    errorMessage = "Учётная запись заблокирована после трёх неправильных попыток.";
                    return false;
                }

                if (!string.Equals(savedPasswordHash, passwordHash, StringComparison.OrdinalIgnoreCase))
                {
                    using (SqlCommand command = new SqlCommand(
                        "UPDATE dbo.Accounts SET FailedAttempts = FailedAttempts + 1, " +
                        "IsBlocked = CASE WHEN FailedAttempts + 1 >= 3 THEN 1 ELSE 0 END " +
                        "OUTPUT inserted.FailedAttempts, inserted.IsBlocked WHERE AccountID = @accountId;",
                        connection))
                    {
                        command.Parameters.AddWithValue("@accountId", accountId);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read() && reader.GetBoolean(1))
                            {
                                errorMessage = "Неверный пароль. Учётная запись заблокирована после трёх попыток.";
                            }
                            else
                            {
                                int attemptsLeft = Math.Max(0, 2 - failedAttempts);
                                errorMessage = "Неверный логин или пароль. Осталось попыток: " + attemptsLeft + ".";
                            }
                        }
                    }
                    return false;
                }

                using (SqlCommand command = new SqlCommand(
                    "UPDATE dbo.Accounts SET FailedAttempts = 0 WHERE AccountID = @accountId;",
                    connection))
                {
                    command.Parameters.AddWithValue("@accountId", accountId);
                    command.ExecuteNonQuery();
                }
            }

            errorMessage = null;
            return true;
        }

    }

    internal static class AccountSecurity
    {
        internal static string GetPasswordHash(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder result = new StringBuilder(hash.Length * 2);
                foreach (byte value in hash) result.Append(value.ToString("X2"));
                return result.ToString();
            }
        }
    }
}
