using System;
using System.Data;
using System.Windows.Forms;
using System.Xml.Linq;

namespace VeloDrive
{
    public partial class ProductEditForm : Form
    {
        private DatabaseHelper dbHelper;
        private int? productId;

        public ProductEditForm(DatabaseHelper dbHelper, int? productId)
        {
            InitializeComponent();
            this.dbHelper = dbHelper;
            this.productId = productId;
        }

        private void ProductEditForm_Load(object sender, EventArgs e)
        {
            Text = productId.HasValue ? "Редактирование товара" : "Добавление товара";
            Icon = Properties.Resources.app;

            cmbCategory.DataSource = dbHelper.GetCategories();
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "Id";

            cmbSupplier.DataSource = dbHelper.GetSuppliers();
            cmbSupplier.DisplayMember = "SupplierName";
            cmbSupplier.ValueMember = "Id";

            // Производители с опцией "(не указан)"
            DataTable manufacturers = dbHelper.GetManufacturers();
            DataRow newRow = manufacturers.NewRow();
            newRow["Id"] = 0;
            newRow["ManufacturerName"] = "(не указан)";
            manufacturers.Rows.InsertAt(newRow, 0);

            cmbManufacturer.DataSource = manufacturers;
            cmbManufacturer.DisplayMember = "ManufacturerName";
            cmbManufacturer.ValueMember = "Id";
            cmbManufacturer.SelectedIndex = 0;

            if (productId.HasValue)
            {
                DataRow row = dbHelper.GetProductById(productId.Value);
                if (row != null)
                {
                    txtArticle.Text = row["Article"].ToString();
                    txtName.Text = row["ProductName"].ToString();
                    txtUnit.Text = row["Unit"].ToString();
                    txtPrice.Text = row["Price"].ToString();
                    txtDiscount.Text = row["Discount"].ToString();
                    txtStockQty.Text = row["StockQty"].ToString();
                    txtDescription.Text = row["Description"].ToString();
                    txtPhotoPath.Text = row["PhotoPath"].ToString();
                    cmbCategory.SelectedValue = row["CategoryId"];
                    cmbSupplier.SelectedValue = row["SupplierId"];
                    object manId = row["ManufacturerId"];
                    if (manId != DBNull.Value)
                        cmbManufacturer.SelectedValue = manId;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtArticle.Text) ||
                    string.IsNullOrWhiteSpace(txtName.Text) ||
                    cmbCategory.SelectedValue == null || cmbSupplier.SelectedValue == null)
                {
                    MessageBox.Show("Заполните артикул, наименование, категорию и поставщика.",
                        "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal price;
                if (!decimal.TryParse(txtPrice.Text, out price) || price < 0)
                {
                    MessageBox.Show("Цена должна быть неотрицательным числом.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int discount, stockQty;
                if (!int.TryParse(txtDiscount.Text, out discount) || discount < 0)
                {
                    MessageBox.Show("Скидка должна быть целым неотрицательным числом.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (!int.TryParse(txtStockQty.Text, out stockQty) || stockQty < 0)
                {
                    MessageBox.Show("Количество на складе должно быть целым неотрицательным числом.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int categoryId = Convert.ToInt32(cmbCategory.SelectedValue);
                int supplierId = Convert.ToInt32(cmbSupplier.SelectedValue);
                int? manufacturerId = cmbManufacturer.SelectedIndex > 0
                    ? (int?)Convert.ToInt32(cmbManufacturer.SelectedValue) : null;

                if (productId.HasValue)
                    dbHelper.UpdateProduct(productId.Value, txtArticle.Text, txtName.Text, txtUnit.Text,
                        price, supplierId, manufacturerId, categoryId, discount, stockQty,
                        txtDescription.Text, txtPhotoPath.Text);
                else
                    dbHelper.SaveProduct(txtArticle.Text, txtName.Text, txtUnit.Text, price,
                        supplierId, manufacturerId, categoryId, discount, stockQty,
                        txtDescription.Text, txtPhotoPath.Text);

                MessageBox.Show("Товар сохранён.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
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