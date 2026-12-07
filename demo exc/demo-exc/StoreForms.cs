using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using demo_exc.BookstoreDBDataSetTableAdapters;

namespace demo_exc
{
    public sealed class MenuForm : Form
    {
        public MenuForm()
        {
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

            Button exitButton = new Button
            {
                BackColor = Color.FromArgb(230, 233, 228),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(35, 45, 55),
                Location = new Point(390, 300),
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
}
