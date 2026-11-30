using System;
using System.Data;
using System.Net;
using System.Windows.Forms;

namespace VeloDrive
{
    public partial class OrderEditForm : Form
    {
        private DatabaseHelper dbHelper;
        private int? orderId;

        public OrderEditForm(DatabaseHelper dbHelper, int? orderId)
        {
            InitializeComponent();
            this.dbHelper = dbHelper;
            this.orderId = orderId;
        }

        private void OrderEditForm_Load(object sender, EventArgs e)
        {
            Text = orderId.HasValue ? "Редактирование заказа" : "Добавление заказа";
            Icon = Properties.Resources.app;

            cmbPickupPoint.DataSource = dbHelper.GetPickupPoints();
            cmbPickupPoint.DisplayMember = "Address";
            cmbPickupPoint.ValueMember = "Id";

            cmbClient.DataSource = dbHelper.GetClients();
            cmbClient.DisplayMember = "FullName";
            cmbClient.ValueMember = "Id";

            cmbStatus.Items.AddRange(new object[] { "Новый", "Завершен" });
            cmbStatus.SelectedIndex = 0;

            cmbProduct.DataSource = dbHelper.GetAllProductsForOrder();
            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "Id";

            if (orderId.HasValue)
            {
                DataRow row = dbHelper.GetOrderById(orderId.Value);
                if (row != null)
                {
                    txtOrderNumber.Text = row["OrderNumber"].ToString();
                    dtpOrderDate.Value = row["OrderDate"] != DBNull.Value ? Convert.ToDateTime(row["OrderDate"]) : DateTime.Now;
                    dtpDeliveryDate.Value = row["DeliveryDate"] != DBNull.Value ? Convert.ToDateTime(row["DeliveryDate"]) : DateTime.Now.AddDays(7);
                    cmbPickupPoint.SelectedValue = row["PickupPointId"];
                    cmbClient.SelectedValue = row["ClientId"];
                    txtPickupCode.Text = row["PickupCode"].ToString();
                    cmbStatus.SelectedItem = row["Status"].ToString();
                }
                LoadOrderItems();
            }
        }

        private void LoadOrderItems()
        {
            if (orderId.HasValue)
                dataGridViewItems.DataSource = dbHelper.GetOrderItems(orderId.Value);
            else
                dataGridViewItems.DataSource = null;
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue == null)
            {
                MessageBox.Show("Выберите товар.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int qty;
            if (!int.TryParse(txtQty.Text, out qty) || qty <= 0)
            {
                MessageBox.Show("Количество должно быть целым положительным числом.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (orderId.HasValue)
            {
                int productId = Convert.ToInt32(cmbProduct.SelectedValue);
                dbHelper.AddOrderItem(orderId.Value, productId, qty);
                LoadOrderItems();
                txtQty.Text = "";
            }
            else
            {
                MessageBox.Show("Сначала сохраните заказ, затем добавляйте позиции.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dataGridViewItems.CurrentRow == null) return;
            // Id позиции не отображается в гриде, но можно удалить по индексу через запрос
            MessageBox.Show("Для удаления позиции выберите заказ и удалите его целиком, либо реализуйте удаление через Id позиции.",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int orderNumber;
                if (!int.TryParse(txtOrderNumber.Text, out orderNumber))
                {
                    MessageBox.Show("Номер заказа должен быть целым числом.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (cmbPickupPoint.SelectedValue == null || cmbClient.SelectedValue == null)
                {
                    MessageBox.Show("Выберите пункт выдачи и клиента.",
                        "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int pickupPointId = Convert.ToInt32(cmbPickupPoint.SelectedValue);
                int clientId = Convert.ToInt32(cmbClient.SelectedValue);
                string pickupCode = txtPickupCode.Text.Trim();
                string status = cmbStatus.SelectedItem?.ToString() ?? "Новый";

                if (orderId.HasValue)
                    dbHelper.UpdateOrder(orderId.Value, orderNumber, dtpOrderDate.Value, dtpDeliveryDate.Value,
                        pickupPointId, clientId, pickupCode, status);
                else
                    orderId = dbHelper.SaveOrder(orderNumber, dtpOrderDate.Value, dtpDeliveryDate.Value,
                        pickupPointId, clientId, pickupCode, status);

                MessageBox.Show("Заказ сохранён.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadOrderItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e) { Close(); }
    }
}