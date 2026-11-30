namespace VeloDrive
{
    partial class ProductEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblArticle = new System.Windows.Forms.Label();
            this.txtArticle = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblUnit = new System.Windows.Forms.Label();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.lblManufacturer = new System.Windows.Forms.Label();
            this.cmbManufacturer = new System.Windows.Forms.ComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.lblStockQty = new System.Windows.Forms.Label();
            this.txtStockQty = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblPhotoPath = new System.Windows.Forms.Label();
            this.txtPhotoPath = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblArticle
            this.lblArticle.AutoSize = true; this.lblArticle.Location = new System.Drawing.Point(20, 20); this.lblArticle.Text = "Артикул:";
            this.txtArticle.Location = new System.Drawing.Point(180, 17); this.txtArticle.Size = new System.Drawing.Size(280, 24);
            // lblName
            this.lblName.AutoSize = true; this.lblName.Location = new System.Drawing.Point(20, 50); this.lblName.Text = "Наименование:";
            this.txtName.Location = new System.Drawing.Point(180, 47); this.txtName.Size = new System.Drawing.Size(280, 24);
            // lblUnit
            this.lblUnit.AutoSize = true; this.lblUnit.Location = new System.Drawing.Point(20, 80); this.lblUnit.Text = "Ед. изм.:";
            this.txtUnit.Location = new System.Drawing.Point(180, 77); this.txtUnit.Size = new System.Drawing.Size(100, 24);
            // lblPrice
            this.lblPrice.AutoSize = true; this.lblPrice.Location = new System.Drawing.Point(290, 80); this.lblPrice.Text = "Цена:";
            this.txtPrice.Location = new System.Drawing.Point(360, 77); this.txtPrice.Size = new System.Drawing.Size(100, 24);
            // lblSupplier
            this.lblSupplier.AutoSize = true; this.lblSupplier.Location = new System.Drawing.Point(20, 110); this.lblSupplier.Text = "Поставщик:";
            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupplier.Location = new System.Drawing.Point(180, 107); this.cmbSupplier.Size = new System.Drawing.Size(280, 25);
            // lblManufacturer
            this.lblManufacturer.AutoSize = true; this.lblManufacturer.Location = new System.Drawing.Point(20, 140); this.lblManufacturer.Text = "Производитель:";
            this.cmbManufacturer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbManufacturer.Location = new System.Drawing.Point(180, 137); this.cmbManufacturer.Size = new System.Drawing.Size(280, 25);
            // lblCategory
            this.lblCategory.AutoSize = true; this.lblCategory.Location = new System.Drawing.Point(20, 170); this.lblCategory.Text = "Категория:";
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Location = new System.Drawing.Point(180, 167); this.cmbCategory.Size = new System.Drawing.Size(280, 25);
            // lblDiscount
            this.lblDiscount.AutoSize = true; this.lblDiscount.Location = new System.Drawing.Point(20, 200); this.lblDiscount.Text = "Скидка, %:";
            this.txtDiscount.Location = new System.Drawing.Point(180, 197); this.txtDiscount.Size = new System.Drawing.Size(100, 24);
            // lblStockQty
            this.lblStockQty.AutoSize = true; this.lblStockQty.Location = new System.Drawing.Point(290, 200); this.lblStockQty.Text = "Кол-во:";
            this.txtStockQty.Location = new System.Drawing.Point(360, 197); this.txtStockQty.Size = new System.Drawing.Size(100, 24);
            // lblDescription
            this.lblDescription.AutoSize = true; this.lblDescription.Location = new System.Drawing.Point(20, 230); this.lblDescription.Text = "Описание:";
            this.txtDescription.Location = new System.Drawing.Point(180, 227); this.txtDescription.Size = new System.Drawing.Size(280, 60); this.txtDescription.Multiline = true;
            // lblPhotoPath
            this.lblPhotoPath.AutoSize = true; this.lblPhotoPath.Location = new System.Drawing.Point(20, 300); this.lblPhotoPath.Text = "Фото (путь):";
            this.txtPhotoPath.Location = new System.Drawing.Point(180, 297); this.txtPhotoPath.Size = new System.Drawing.Size(280, 24);
            // btnSave
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(20, 340); this.btnSave.Size = new System.Drawing.Size(150, 38);
            this.btnSave.Text = "Сохранить"; this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // btnBack
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(106, 90, 205);
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(310, 340); this.btnBack.Size = new System.Drawing.Size(150, 38);
            this.btnBack.Text = "Назад"; this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // ProductEditForm
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(500, 400);
            this.Controls.Add(this.lblArticle); this.Controls.Add(this.txtArticle);
            this.Controls.Add(this.lblName); this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblUnit); this.Controls.Add(this.txtUnit);
            this.Controls.Add(this.lblPrice); this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.lblSupplier); this.Controls.Add(this.cmbSupplier);
            this.Controls.Add(this.lblManufacturer); this.Controls.Add(this.cmbManufacturer);
            this.Controls.Add(this.lblCategory); this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblDiscount); this.Controls.Add(this.txtDiscount);
            this.Controls.Add(this.lblStockQty); this.Controls.Add(this.txtStockQty);
            this.Controls.Add(this.lblDescription); this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblPhotoPath); this.Controls.Add(this.txtPhotoPath);
            this.Controls.Add(this.btnSave); this.Controls.Add(this.btnBack);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "ProductEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Товар";
            this.Load += new System.EventHandler(this.ProductEditForm_Load);
            this.ResumeLayout(false); this.PerformLayout();
        }

        private System.Windows.Forms.Label lblArticle, lblName, lblUnit, lblPrice, lblSupplier, lblManufacturer, lblCategory, lblDiscount, lblStockQty, lblDescription, lblPhotoPath;
        private System.Windows.Forms.TextBox txtArticle, txtName, txtUnit, txtPrice, txtDiscount, txtStockQty, txtDescription, txtPhotoPath;
        private System.Windows.Forms.ComboBox cmbSupplier, cmbManufacturer, cmbCategory;
        private System.Windows.Forms.Button btnSave, btnBack;
    }
}