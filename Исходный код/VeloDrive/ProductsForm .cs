using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace VeloDrive
{
    public partial class ProductsForm : Form
    {
        private DatabaseHelper dbHelper = new DatabaseHelper();
        private DataTable allProducts;
        private Panel selectedCard = null;
        private int? selectedId = null;

        public ProductsForm()
        {
            InitializeComponent();
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            pictureBoxLogo.Image = Properties.Resources.logo;
            Icon = Properties.Resources.app;
            Text = "Список продукции — " + CurrentUser.RoleName;

            // Разграничение доступа по роли
            bool isAdmin = CurrentUser.RoleName == "Администратор";
            bool isManager = CurrentUser.RoleName == "Менеджер";
            panelFilter.Visible = isAdmin || isManager;
            btnAdd.Visible = isAdmin;
            btnEdit.Visible = isAdmin;
            btnDelete.Visible = isAdmin;
            btnOrders.Visible = isAdmin || isManager;

            cmbCategory.Items.Add("Все категории");
            foreach (DataRow r in dbHelper.GetCategories().Rows)
                cmbCategory.Items.Add(r["CategoryName"]);
            cmbCategory.SelectedIndex = 0;
            cmbSort.Items.AddRange(new object[] { "Без сортировки", "Цена по возрастанию", "Цена по убыванию", "Наименование по возрастанию" });
            cmbSort.SelectedIndex = 0;

            cmbCategory.SelectedIndexChanged += FilterChanged;
            cmbSort.SelectedIndexChanged += FilterChanged;
            txtSearch.TextChanged += FilterChanged;

            LoadProducts();
        }

        // Крестик = выход к форме входа, а не закрытие приложения
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                btnLogout_Click(null, EventArgs.Empty);
            }
            base.OnFormClosing(e);
        }

        private void LoadProducts()
        {
            try
            {
                allProducts = dbHelper.GetProducts();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить список продукции: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (allProducts != null) ApplyFilter();
        }

        // Фильтрация, сортировка и поиск - только менеджер и администратор
        private void ApplyFilter()
        {
            DataView view = new DataView(allProducts);
            string filter = "";
            if (cmbCategory.SelectedIndex > 0)
                filter = "Категория = '" + cmbCategory.Text.Replace("'", "''") + "'";
            if (txtSearch.Text.Trim() != "")
            {
                string s = txtSearch.Text.Trim().Replace("'", "''");
                string search = "(Наименование LIKE '%" + s + "%' OR Артикул LIKE '%" + s + "%')";
                filter = filter == "" ? search : filter + " AND " + search;
            }
            view.RowFilter = filter;
            if (cmbSort.SelectedIndex == 1) view.Sort = "Цена ASC";
            else if (cmbSort.SelectedIndex == 2) view.Sort = "Цена DESC";
            else if (cmbSort.SelectedIndex == 3) view.Sort = "Наименование ASC";
            RebuildCards(view);
        }

        private void RebuildCards(DataView view)
        {
            flowLayoutPanelProducts.Controls.Clear();
            selectedCard = null;
            Panel toSelect = null;
            foreach (DataRowView row in view)
            {
                Panel card = MakeCard(row);
                flowLayoutPanelProducts.Controls.Add(card);
                if (selectedId.HasValue && Convert.ToInt32(card.Tag) == selectedId.Value)
                    toSelect = card;
            }
            if (toSelect != null) SelectCard(toSelect);
        }

        // Карточка по макету: слева фото, центр - данные, справа блок скидки
        private Panel MakeCard(DataRowView row)
        {
            int id = Convert.ToInt32(row["Id"]);
            Panel card = new Panel();
            card.Size = new Size(830, 135);
            card.Margin = new Padding(4);
            card.BorderStyle = BorderStyle.FixedSingle;
            card.BackColor = Color.White;
            card.Cursor = Cursors.Hand;
            card.Tag = id;

            // Слева фото, при отсутствии файла - заглушка picture.png
            PictureBox photo = new PictureBox();
            photo.Location = new Point(8, 9);
            photo.Size = new Size(112, 112);
            photo.SizeMode = PictureBoxSizeMode.Zoom;
            photo.BackColor = Color.White;
            string photoPath = Convert.ToString(row["Фото"]);
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, photoPath);
            if (!File.Exists(fullPath))
                fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", photoPath);
            photo.Image = (photoPath != "" && File.Exists(fullPath))
                ? Image.FromFile(fullPath)
                : Properties.Resources.picture;

            // Центр карточки
            Label title = new Label();
            title.Text = row["Категория"] + " | " + row["Наименование"];
            title.Font = new Font("Arial", 9.5F, FontStyle.Bold);
            title.Location = new Point(132, 5);
            title.Size = new Size(515, 18);
            title.AutoEllipsis = true;

            Label desc = new Label();
            desc.Text = Convert.ToString(row["Описание"]);
            desc.Font = new Font("Arial", 8.5F);
            desc.Location = new Point(132, 24);
            desc.Size = new Size(515, 30);

            Label manufacturer = new Label();
            manufacturer.Text = "Производитель: " +
                (row["Производитель"] == DBNull.Value ? "не указан" : row["Производитель"].ToString());
            manufacturer.Location = new Point(132, 56);
            manufacturer.AutoSize = true;

            Label supplier = new Label();
            supplier.Text = "Поставщик: " + row["Поставщик"];
            supplier.Location = new Point(132, 74);
            supplier.AutoSize = true;

            Label price = new Label();
            price.Text = "Цена: " + Convert.ToDecimal(row["Цена"]).ToString("0.00") + " руб. за " + row["Ед.изм"];
            price.Location = new Point(132, 92);
            price.AutoSize = true;

            Label stock = new Label();
            stock.Text = "Остаток: " + row["Кол-во"] + " шт.";
            stock.Location = new Point(132, 110);
            stock.AutoSize = true;

            // Справа блок "Действующая скидка"; больше 15% - фон #483D8B
            int discount = Convert.ToInt32(row["Скидка"]);
            Panel discountBlock = new Panel();
            discountBlock.Location = new Point(660, 6);
            discountBlock.Size = new Size(155, 122);
            discountBlock.BackColor = discount > 15
                ? Color.FromArgb(72, 61, 139)
                : Color.FromArgb(106, 90, 205);

            Label discountTitle = new Label();
            discountTitle.Text = "Действующая скидка";
            discountTitle.ForeColor = Color.White;
            discountTitle.Font = new Font("Arial", 8.5F);
            discountTitle.Location = new Point(8, 26);
            discountTitle.Size = new Size(140, 18);
            discountTitle.TextAlign = ContentAlignment.MiddleCenter;

            Label discountValue = new Label();
            discountValue.Text = discount + "%";
            discountValue.ForeColor = Color.White;
            discountValue.Font = new Font("Arial", 15F, FontStyle.Bold);
            discountValue.Location = new Point(8, 48);
            discountValue.Size = new Size(140, 36);
            discountValue.TextAlign = ContentAlignment.MiddleCenter;

            discountBlock.Controls.Add(discountTitle);
            discountBlock.Controls.Add(discountValue);

            card.Controls.Add(photo);
            card.Controls.Add(title);
            card.Controls.Add(desc);
            card.Controls.Add(manufacturer);
            card.Controls.Add(supplier);
            card.Controls.Add(price);
            card.Controls.Add(stock);
            card.Controls.Add(discountBlock);

            card.Click += Card_Click;
            card.DoubleClick += Card_DoubleClick;
            foreach (Control c in card.Controls)
            {
                c.Click += Card_Click;
                c.DoubleClick += Card_DoubleClick;
            }
            foreach (Control c in discountBlock.Controls)
            {
                c.Click += Card_Click;
                c.DoubleClick += Card_DoubleClick;
            }
            return card;
        }

        private Panel GetCard(Control c)
        {
            while (c != null && c.Tag == null) c = c.Parent;
            return c as Panel;
        }

        // Клик - выбор карточки (подсветка дополнительным фоном)
        private void Card_Click(object sender, EventArgs e)
        {
            SelectCard(GetCard((Control)sender));
        }

        // Двойной клик - редактирование (только администратор)
        private void Card_DoubleClick(object sender, EventArgs e)
        {
            if (CurrentUser.RoleName != "Администратор") return;
            Panel card = GetCard((Control)sender);
            if (card == null) return;
            SelectCard(card);
            new ProductEditForm(dbHelper, selectedId).ShowDialog();
            LoadProducts();
        }

        private void SelectCard(Panel card)
        {
            if (selectedCard != null)
            {
                selectedCard.BackColor = Color.White;
                foreach (Control c in selectedCard.Controls)
                    if (c is Label) c.ForeColor = Color.Black;
            }
            selectedCard = card;
            selectedId = card == null ? (int?)null : Convert.ToInt32(card.Tag);
            if (card != null)
            {
                card.BackColor = Color.FromArgb(106, 90, 205);
                foreach (Control c in card.Controls)
                    if (c is Label) c.ForeColor = Color.White;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            new ProductEditForm(dbHelper, null).ShowDialog();
            LoadProducts();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedId == null)
            {
                MessageBox.Show("Выберите товар: нажмите на его карточку в списке.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            new ProductEditForm(dbHelper, selectedId).ShowDialog();
            LoadProducts();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == null)
            {
                MessageBox.Show("Выберите товар для удаления: нажмите на его карточку.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var result = MessageBox.Show("Удалить выбранный товар и все связанные позиции заказов?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    dbHelper.DeleteProduct(selectedId.Value);
                    selectedId = null;
                    MessageBox.Show("Товар удалён.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProducts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            new OrdersForm(dbHelper).ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            CurrentUser.UserId = 0;
            CurrentUser.FullName = "";
            CurrentUser.RoleName = "";
            Hide();
            new LoginForm().Show();
        }
    }
}