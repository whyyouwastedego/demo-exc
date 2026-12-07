using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using demo_exc.BookstoreDBDataSetTableAdapters;

namespace demo_exc
{
    public sealed class MenuForm : Form
    {
        private readonly string currentRole;

        public MenuForm(string userRole)
        {
            currentRole = userRole;
            Text = "Книжный магазин — главное меню";
            Name = "MenuForm";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(760, 500);
            BackColor = Color.FromArgb(246, 247, 244);
            Font = new Font("Segoe UI", 9F);

            Controls.Add(new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 45, 55),
                Location = new Point(34, 24),
                Text = "Книжный магазин"
            });
            Controls.Add(new Label
            {
                AutoSize = true,
                ForeColor = Color.FromArgb(85, 92, 101),
                Location = new Point(38, 76),
                Text = "Выберите таблицу для работы с данными"
            });

            AddMenuButton("Книги", "books", 40, 140);
            AddMenuButton("Авторы", "authors", 390, 140);
            AddMenuButton("Покупатели", "customers", 40, 220);
            AddMenuButton("Заказы", "orders", 390, 220);
            AddMenuButton("Состав заказа", "orderItems", 40, 300);
            if (string.Equals(currentRole, "Администратор", StringComparison.OrdinalIgnoreCase))
                AddMenuButton("Учётные записи", "accounts", 40, 380);

            Button exitButton = new Button
            {
                BackColor = Color.FromArgb(230, 233, 228),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(35, 45, 55),
                Location = new Point(390, 380),
                Name = "buttonExit",
                Size = new Size(300, 54),
                Text = "Закрыть меню"
            };
            exitButton.FlatAppearance.BorderSize = 0;
            exitButton.Click += delegate { Close(); };
            Controls.Add(exitButton);
        }

        private void AddMenuButton(string text, string section, int x, int y)
        {
            Button button = new Button
            {
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 82, 70),
                Location = new Point(x, y),
                Name = "button" + section,
                Size = new Size(300, 54),
                Text = text,
                Tag = section
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(215, 221, 214);
            button.Click += MenuButton_Click;
            Controls.Add(button);
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button == null) return;

            Form tableForm = null;
            switch (Convert.ToString(button.Tag))
            {
                case "books": tableForm = new BooksForm(); break;
                case "authors": tableForm = new AuthorsForm(); break;
                case "customers": tableForm = new CustomersForm(); break;
                case "orders": tableForm = new OrdersForm(); break;
                case "orderItems": tableForm = new OrderItemsForm(); break;
                case "accounts": tableForm = new AccountsForm(); break;
            }

            if (tableForm != null)
            {
                using (tableForm) tableForm.ShowDialog(this);
            }
        }
    }

    public abstract class StoreTableForm : Form
    {
        private readonly DataGridView gridTable;
        private DataTable tableData;
        private Action loadData;
        private Action saveData;
        private string keyColumn;
        private IDictionary<string, string> columnCaptions;

        protected StoreTableForm(string title)
        {
            Text = "Книжный магазин — " + title;
            Name = GetType().Name;
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(720, 430);
            Size = new Size(900, 540);
            BackColor = Color.FromArgb(246, 247, 244);
            Font = new Font("Segoe UI", 9F);

            Controls.Add(new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 45, 55),
                Location = new Point(24, 18),
                Text = title
            });

            gridTable = new DataGridView
            {
                AllowUserToAddRows = true,
                AllowUserToDeleteRows = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                Location = new Point(28, 70),
                Name = "gridTable",
                ReadOnly = false,
                RowHeadersVisible = false,
                Size = new Size(820, 340)
            };
            gridTable.DataBindingComplete += GridTable_DataBindingComplete;
            Controls.Add(gridTable);

            Button addButton = new Button
            {
                Location = new Point(28, 430),
                Name = "buttonAddRecord",
                Size = new Size(150, 36),
                Text = "Добавить строку"
            };
            addButton.Click += AddButton_Click;
            Controls.Add(addButton);

            Button deleteButton = new Button
            {
                Location = new Point(188, 430),
                Name = "buttonDeleteRecord",
                Size = new Size(150, 36),
                Text = "Удалить строку"
            };
            deleteButton.Click += DeleteButton_Click;
            Controls.Add(deleteButton);

            Button saveButton = new Button
            {
                BackColor = Color.FromArgb(43, 107, 85),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Location = new Point(698, 430),
                Name = "buttonSaveRecords",
                Size = new Size(150, 36),
                Text = "Сохранить"
            };
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Click += SaveButton_Click;
            Controls.Add(saveButton);
        }

        protected void BindTable(DataTable data, Action load, Action save, string primaryKey, IDictionary<string, string> captions)
        {
            tableData = data;
            loadData = load;
            saveData = save;
            keyColumn = primaryKey;
            columnCaptions = captions;
            gridTable.DataSource = tableData;
            Load += StoreTableForm_Load;
        }

        private void StoreTableForm_Load(object sender, EventArgs e)
        {
            try
            {
                loadData();
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Не удалось загрузить данные из BookstoreDB. Проверь подключение и наличие таблиц.\n\n" + exception.Message,
                    "Ошибка загрузки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void GridTable_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (gridTable.Columns.Contains(keyColumn))
            {
                gridTable.Columns[keyColumn].ReadOnly = true;
            }

            if (columnCaptions == null) return;
            foreach (DataGridViewColumn column in gridTable.Columns)
            {
                string caption;
                if (columnCaptions.TryGetValue(column.DataPropertyName, out caption))
                {
                    column.HeaderText = caption;
                }
            }
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            DataRow newRow = tableData.NewRow();
            tableData.Rows.Add(newRow);
            int newRowIndex = gridTable.Rows.Count - 1;
            if (newRowIndex >= 0 && gridTable.Columns.Count > 0)
            {
                gridTable.CurrentCell = gridTable.Rows[newRowIndex].Cells[0];
                gridTable.BeginEdit(true);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (gridTable.CurrentRow == null || gridTable.CurrentRow.IsNewRow) return;
            DataRowView rowView = gridTable.CurrentRow.DataBoundItem as DataRowView;
            if (rowView != null) rowView.Delete();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                gridTable.EndEdit();
                BindingContext[tableData].EndCurrentEdit();
                saveData();
                loadData();
                MessageBox.Show("Изменения сохранены.", "Книжный магазин", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    "Не удалось сохранить изменения. Проверь обязательные поля и связи между таблицами.\n\n" + exception.Message,
                    "Ошибка сохранения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }

    public sealed class BooksForm : StoreTableForm
    {
        public BooksForm() : base("Книги")
        {
            BookstoreDBDataSet data = new BookstoreDBDataSet();
            BooksTableAdapter adapter = new BooksTableAdapter();
            BindTable(data.Books, delegate { adapter.Fill(data.Books); }, delegate { adapter.Update(data.Books); }, "BookID",
                new Dictionary<string, string> { { "BookID", "ID" }, { "Title", "Название" }, { "AuthorID", "Автор (ID)" }, { "ISBN", "ISBN" }, { "Price", "Цена" }, { "StockQuantity", "Остаток" } });
        }
    }

    public sealed class AuthorsForm : StoreTableForm
    {
        public AuthorsForm() : base("Авторы")
        {
            BookstoreDBDataSet data = new BookstoreDBDataSet();
            AuthorsTableAdapter adapter = new AuthorsTableAdapter();
            BindTable(data.Authors, delegate { adapter.Fill(data.Authors); }, delegate { adapter.Update(data.Authors); }, "AuthorID",
                new Dictionary<string, string> { { "AuthorID", "ID" }, { "FirstName", "Имя" }, { "LastName", "Фамилия" } });
        }
    }

    public sealed class CustomersForm : StoreTableForm
    {
        public CustomersForm() : base("Покупатели")
        {
            BookstoreDBDataSet data = new BookstoreDBDataSet();
            CustomersTableAdapter adapter = new CustomersTableAdapter();
            BindTable(data.Customers, delegate { adapter.Fill(data.Customers); }, delegate { adapter.Update(data.Customers); }, "CustomerID",
                new Dictionary<string, string> { { "CustomerID", "ID" }, { "FullName", "ФИО" }, { "Phone", "Телефон" } });
        }
    }

    public sealed class OrdersForm : StoreTableForm
    {
        public OrdersForm() : base("Заказы")
        {
            BookstoreDBDataSet data = new BookstoreDBDataSet();
            OrdersTableAdapter adapter = new OrdersTableAdapter();
            BindTable(data.Orders, delegate { adapter.Fill(data.Orders); }, delegate { adapter.Update(data.Orders); }, "OrderID",
                new Dictionary<string, string> { { "OrderID", "ID" }, { "CustomerID", "Покупатель (ID)" }, { "OrderDate", "Дата" }, { "OrderStatus", "Статус" } });
        }
    }

    public sealed class OrderItemsForm : StoreTableForm
    {
        public OrderItemsForm() : base("Состав заказа")
        {
            BookstoreDBDataSet data = new BookstoreDBDataSet();
            OrderItemsTableAdapter adapter = new OrderItemsTableAdapter();
            BindTable(data.OrderItems, delegate { adapter.Fill(data.OrderItems); }, delegate { adapter.Update(data.OrderItems); }, "OrderItemID",
                new Dictionary<string, string> { { "OrderItemID", "ID" }, { "OrderID", "Заказ (ID)" }, { "BookID", "Книга (ID)" }, { "Quantity", "Количество" }, { "UnitPrice", "Цена" } });
        }
    }

    public sealed class AccountsForm : Form
    {
        private readonly DataGridView accountsGrid;
        private readonly string connectionString = Properties.Settings.Default.BookstoreDBConnectionString;

        public AccountsForm()
        {
            Text = "Книжный магазин — учётные записи";
            Name = "AccountsForm";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(720, 430);
            Size = new Size(900, 540);
            BackColor = Color.FromArgb(246, 247, 244);
            Font = new Font("Segoe UI", 9F);

            Controls.Add(new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 45, 55),
                Location = new Point(24, 18),
                Text = "Учётные записи"
            });

            accountsGrid = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                Location = new Point(28, 70),
                Name = "gridAccounts",
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Size = new Size(820, 350)
            };
            accountsGrid.DataBindingComplete += AccountsGrid_DataBindingComplete;
            Controls.Add(accountsGrid);

            Button addButton = new Button { Location = new Point(28, 435), Name = "buttonAddAccount", Size = new Size(170, 36), Text = "Добавить аккаунт" };
            addButton.Click += AddButton_Click;
            Controls.Add(addButton);

            Button deleteButton = new Button { Location = new Point(208, 435), Name = "buttonDeleteAccount", Size = new Size(170, 36), Text = "Удалить аккаунт" };
            deleteButton.Click += DeleteButton_Click;
            Controls.Add(deleteButton);

            Button refreshButton = new Button { Location = new Point(698, 435), Name = "buttonRefreshAccounts", Size = new Size(150, 36), Text = "Обновить" };
            refreshButton.Click += delegate { LoadAccounts(); };
            Controls.Add(refreshButton);
            Load += delegate { LoadAccounts(); };
        }

        private void LoadAccounts()
        {
            try
            {
                DataTable accounts = new DataTable();
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    "SELECT AccountID, Login, UserRole, FailedAttempts, IsBlocked FROM dbo.Accounts ORDER BY AccountID;",
                    connection))
                {
                    adapter.Fill(accounts);
                }
                accountsGrid.DataSource = accounts;
            }
            catch (SqlException exception)
            {
                MessageBox.Show("Не удалось загрузить аккаунты из BookstoreDB.\n\n" + exception.Message,
                    "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AccountsGrid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            SetHeader("AccountID", "ID");
            SetHeader("Login", "Логин");
            SetHeader("UserRole", "Роль");
            SetHeader("FailedAttempts", "Ошибки входа");
            SetHeader("IsBlocked", "Заблокирован");
        }

        private void SetHeader(string columnName, string caption)
        {
            if (accountsGrid.Columns.Contains(columnName)) accountsGrid.Columns[columnName].HeaderText = caption;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            using (AccountCreateForm dialog = new AccountCreateForm())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        using (SqlCommand existsCommand = new SqlCommand(
                            "SELECT COUNT(*) FROM dbo.Accounts WHERE Login = @login;", connection))
                        {
                            existsCommand.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = dialog.AccountLogin;
                            if (Convert.ToInt32(existsCommand.ExecuteScalar()) > 0)
                            {
                                MessageBox.Show("Аккаунт с таким логином уже существует. Выбери другой логин.",
                                    "Повторяющийся логин", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        using (SqlCommand insertCommand = new SqlCommand(
                            "INSERT dbo.Accounts (Login, PasswordHash, UserRole) VALUES (@login, @passwordHash, @role);",
                            connection))
                        {
                            insertCommand.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = dialog.AccountLogin;
                            insertCommand.Parameters.Add("@passwordHash", SqlDbType.NVarChar, 256).Value = AccountSecurity.GetPasswordHash(dialog.AccountPassword);
                            insertCommand.Parameters.Add("@role", SqlDbType.NVarChar, 30).Value = dialog.AccountRole;
                            insertCommand.ExecuteNonQuery();
                        }
                    }
                    LoadAccounts();
                    MessageBox.Show("Аккаунт создан.", "Учётные записи", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqlException exception)
                {
                    string message = exception.Number == 2601 || exception.Number == 2627
                        ? "Аккаунт с таким логином уже существует. Выбери другой логин."
                        : "Не удалось создать аккаунт.\n\n" + exception.Message;
                    MessageBox.Show(message, "Ошибка создания аккаунта", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (accountsGrid.CurrentRow == null) return;
            int accountId = Convert.ToInt32(accountsGrid.CurrentRow.Cells["AccountID"].Value);
            if (MessageBox.Show("Удалить выбранный аккаунт?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand countCommand = new SqlCommand("SELECT COUNT(*) FROM dbo.Accounts;", connection))
                    {
                        if (Convert.ToInt32(countCommand.ExecuteScalar()) <= 1)
                        {
                            MessageBox.Show("Нельзя удалить последнюю учётную запись.", "Удаление аккаунта", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    using (SqlCommand deleteCommand = new SqlCommand("DELETE dbo.Accounts WHERE AccountID = @id;", connection))
                    {
                        deleteCommand.Parameters.Add("@id", SqlDbType.Int).Value = accountId;
                        deleteCommand.ExecuteNonQuery();
                    }
                }
                LoadAccounts();
            }
            catch (SqlException exception)
            {
                MessageBox.Show("Не удалось удалить аккаунт.\n\n" + exception.Message,
                    "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    internal sealed class AccountCreateForm : Form
    {
        private readonly TextBox loginBox;
        private readonly TextBox passwordBox;
        private readonly ComboBox roleBox;

        internal string AccountLogin { get { return loginBox.Text.Trim(); } }
        internal string AccountPassword { get { return passwordBox.Text; } }
        internal string AccountRole { get { return Convert.ToString(roleBox.SelectedItem); } }

        internal AccountCreateForm()
        {
            Text = "Новый аккаунт";
            Name = "AccountCreateForm";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(390, 260);
            Font = new Font("Segoe UI", 9F);

            Controls.Add(new Label { AutoSize = true, Location = new Point(24, 22), Text = "Логин" });
            loginBox = new TextBox { Location = new Point(24, 45), Size = new Size(340, 25), Name = "textBoxAccountLogin", MaxLength = 50 };
            Controls.Add(loginBox);
            Controls.Add(new Label { AutoSize = true, Location = new Point(24, 82), Text = "Пароль" });
            passwordBox = new TextBox { Location = new Point(24, 105), Size = new Size(340, 25), Name = "textBoxAccountPassword", UseSystemPasswordChar = true };
            Controls.Add(passwordBox);
            Controls.Add(new Label { AutoSize = true, Location = new Point(24, 142), Text = "Роль" });
            roleBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(24, 165), Size = new Size(340, 25), Name = "comboBoxAccountRole" };
            roleBox.Items.AddRange(new object[] { "Пользователь", "Администратор" });
            roleBox.SelectedIndex = 0;
            Controls.Add(roleBox);

            Button saveButton = new Button { Location = new Point(214, 210), Size = new Size(150, 34), Text = "Создать", Name = "buttonCreateAccount" };
            saveButton.Click += SaveButton_Click;
            Controls.Add(saveButton);
            Button cancelButton = new Button { DialogResult = DialogResult.Cancel, Location = new Point(24, 210), Size = new Size(120, 34), Text = "Отмена", Name = "buttonCancelAccount" };
            Controls.Add(cancelButton);
            AcceptButton = saveButton;
            CancelButton = cancelButton;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(AccountLogin) || string.IsNullOrWhiteSpace(AccountPassword))
            {
                MessageBox.Show("Заполни логин и пароль.", "Новый аккаунт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
