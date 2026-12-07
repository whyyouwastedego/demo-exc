using System;
using System.Drawing;
using System.Windows.Forms;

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
                Text = "Выберите раздел"
            });
            Controls.Add(new Label
            {
                AutoSize = false,
                ForeColor = Color.FromArgb(105, 105, 105),
                Location = new Point(38, 104),
                Size = new Size(680, 40),
                Text = "Предварительный просмотр до подключения базы данных. Табличные формы подготовлены, операции с данными пока отключены."
            });

            AddMenuButton("Книги", "books", 40, 170);
            AddMenuButton("Авторы", "authors", 390, 170);
            AddMenuButton("Покупатели", "customers", 40, 250);
            AddMenuButton("Заказы", "orders", 390, 250);
            AddMenuButton("Состав заказа", "orderItems", 40, 330);

            Button exitButton = new Button
            {
                BackColor = Color.FromArgb(230, 233, 228),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(35, 45, 55),
                Location = new Point(390, 330),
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

            Form preview = null;
            switch (Convert.ToString(button.Tag))
            {
                case "books": preview = new BooksForm(); break;
                case "authors": preview = new AuthorsForm(); break;
                case "customers": preview = new CustomersForm(); break;
                case "orders": preview = new OrdersForm(); break;
                case "orderItems": preview = new OrderItemsForm(); break;
            }

            if (preview != null)
            {
                using (preview) preview.ShowDialog(this);
            }
        }
    }

    public abstract class StoreTablePreviewForm : Form
    {
        protected StoreTablePreviewForm(string title, params string[] columnNames)
        {
            Text = "Книжный магазин — " + title;
            Name = GetType().Name;
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(720, 430);
            Size = new Size(900, 540);
            BackColor = Color.FromArgb(246, 247, 244);
            Font = new Font("Segoe UI", 9F);

            Label heading = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 45, 55),
                Location = new Point(24, 18),
                Text = title
            };
            Controls.Add(heading);

            Label notice = new Label
            {
                AutoSize = false,
                ForeColor = Color.FromArgb(105, 105, 105),
                Location = new Point(28, 62),
                Size = new Size(820, 34),
                Text = "Список и операции станут доступны после подключения базы данных."
            };
            Controls.Add(notice);

            DataGridView grid = new DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                Location = new Point(28, 108),
                Name = "gridTable",
                ReadOnly = true,
                RowHeadersVisible = false,
                Size = new Size(820, 310)
            };
            foreach (string columnName in columnNames)
            {
                grid.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = columnName,
                    Name = columnName,
                    ReadOnly = true
                });
            }
            Controls.Add(grid);

            AddDisabledAction("Добавить", 28);
            AddDisabledAction("Изменить", 178);
            AddDisabledAction("Удалить", 328);
        }

        private void AddDisabledAction(string text, int x)
        {
            Button button = new Button
            {
                Enabled = false,
                Location = new Point(x, 438),
                Size = new Size(135, 36),
                Text = text
            };
            Controls.Add(button);
        }
    }

    public sealed class BooksForm : StoreTablePreviewForm
    {
        public BooksForm() : base("Книги", "ID", "Название", "Автор", "Жанр", "Издательство", "Цена", "Остаток") { }
    }

    public sealed class AuthorsForm : StoreTablePreviewForm
    {
        public AuthorsForm() : base("Авторы", "ID", "Имя", "Фамилия") { }
    }

    public sealed class CustomersForm : StoreTablePreviewForm
    {
        public CustomersForm() : base("Покупатели", "ID", "Имя", "Телефон", "Электронная почта") { }
    }

    public sealed class OrdersForm : StoreTablePreviewForm
    {
        public OrdersForm() : base("Заказы", "ID", "Покупатель", "Дата", "Статус", "Сумма") { }
    }

    public sealed class OrderItemsForm : StoreTablePreviewForm
    {
        public OrderItemsForm() : base("Состав заказа", "ID", "Заказ", "Книга", "Количество", "Цена") { }
    }
}
