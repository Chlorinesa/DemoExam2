using System;
using System.Data;
using System.Windows.Forms;

namespace VeloDrive
{
    public partial class OrdersForm : Form
    {
        private DatabaseHelper dbHelper;

        public OrdersForm(DatabaseHelper dbHelper)
        {
            InitializeComponent();
            this.dbHelper = dbHelper;
        }

        private void OrdersForm_Load(object sender, EventArgs e)
        {
            Icon = Properties.Resources.app;
            Text = "Заказы — " + CurrentUser.RoleName;

            bool isAdmin = CurrentUser.RoleName == "Администратор";
            btnAdd.Visible = isAdmin;
            btnEdit.Visible = isAdmin;
            btnDelete.Visible = isAdmin;

            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                dataGridViewOrders.DataSource = dbHelper.GetOrders();
                dataGridViewOrders.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) ShowOrderItems();
        }

        private void ShowOrderItems()
        {
            if (dataGridViewOrders.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridViewOrders.CurrentRow.Cells["Id"].Value);
            int number = Convert.ToInt32(dataGridViewOrders.CurrentRow.Cells["Номер"].Value);

            var itemsForm = new Form();
            itemsForm.Text = "Состав заказа №" + number;
            itemsForm.Size = new System.Drawing.Size(600, 400);
            itemsForm.StartPosition = FormStartPosition.CenterScreen;
            itemsForm.Font = new System.Drawing.Font("Arial", 10F);
            itemsForm.BackColor = System.Drawing.Color.White;
            itemsForm.Icon = Properties.Resources.app;

            var dgv = new DataGridView();
            dgv.Dock = DockStyle.Fill;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.BackgroundColor = System.Drawing.Color.White;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.DataSource = dbHelper.GetOrderItems(id);
            itemsForm.Controls.Add(dgv);

            var btnClose = new Button();
            btnClose.Text = "Закрыть";
            btnClose.BackColor = System.Drawing.Color.FromArgb(106, 90, 205);
            btnClose.ForeColor = System.Drawing.Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Size = new System.Drawing.Size(120, 36);
            btnClose.Location = new System.Drawing.Point(10, 320);
            btnClose.Click += (s, ev) => itemsForm.Close();
            itemsForm.Controls.Add(btnClose);

            itemsForm.ShowDialog();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            new OrderEditForm(dbHelper, null).ShowDialog();
            LoadOrders();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(dataGridViewOrders.CurrentRow.Cells["Id"].Value);
            new OrderEditForm(dbHelper, id).ShowDialog();
            LoadOrders();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ для удаления.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = Convert.ToInt32(dataGridViewOrders.CurrentRow.Cells["Id"].Value);
            int number = Convert.ToInt32(dataGridViewOrders.CurrentRow.Cells["Номер"].Value);

            var result = MessageBox.Show("Удалить заказ №" + number + " и все его позиции?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                try
                {
                    dbHelper.DeleteOrder(id);
                    MessageBox.Show("Заказ удалён.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e) { Close(); }
    }
}