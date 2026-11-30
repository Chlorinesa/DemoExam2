namespace VeloDrive
{
    partial class OrderEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblOrderNumber = new System.Windows.Forms.Label();
            this.txtOrderNumber = new System.Windows.Forms.TextBox();
            this.lblOrderDate = new System.Windows.Forms.Label();
            this.dtpOrderDate = new System.Windows.Forms.DateTimePicker();
            this.lblDeliveryDate = new System.Windows.Forms.Label();
            this.dtpDeliveryDate = new System.Windows.Forms.DateTimePicker();
            this.lblPickupPoint = new System.Windows.Forms.Label();
            this.cmbPickupPoint = new System.Windows.Forms.ComboBox();
            this.lblClient = new System.Windows.Forms.Label();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.lblPickupCode = new System.Windows.Forms.Label();
            this.txtPickupCode = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.dataGridViewItems = new System.Windows.Forms.DataGridView();
            this.lblProduct = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewItems)).BeginInit();
            this.SuspendLayout();
            // lblOrderNumber
            this.lblOrderNumber.AutoSize = true; this.lblOrderNumber.Location = new System.Drawing.Point(20, 20); this.lblOrderNumber.Text = "Номер:";
            this.txtOrderNumber.Location = new System.Drawing.Point(180, 17); this.txtOrderNumber.Size = new System.Drawing.Size(120, 24);
            // lblOrderDate
            this.lblOrderDate.AutoSize = true; this.lblOrderDate.Location = new System.Drawing.Point(20, 50); this.lblOrderDate.Text = "Дата заказа:";
            this.dtpOrderDate.Location = new System.Drawing.Point(180, 47); this.dtpOrderDate.Size = new System.Drawing.Size(150, 24);
            // lblDeliveryDate
            this.lblDeliveryDate.AutoSize = true; this.lblDeliveryDate.Location = new System.Drawing.Point(340, 50); this.lblDeliveryDate.Text = "Дата доставки:";
            this.dtpDeliveryDate.Location = new System.Drawing.Point(470, 47); this.dtpDeliveryDate.Size = new System.Drawing.Size(150, 24);
            // lblPickupPoint
            this.lblPickupPoint.AutoSize = true; this.lblPickupPoint.Location = new System.Drawing.Point(20, 80); this.lblPickupPoint.Text = "Пункт выдачи:";
            this.cmbPickupPoint.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPickupPoint.Location = new System.Drawing.Point(180, 77); this.cmbPickupPoint.Size = new System.Drawing.Size(440, 25);
            // lblClient
            this.lblClient.AutoSize = true; this.lblClient.Location = new System.Drawing.Point(20, 110); this.lblClient.Text = "Клиент:";
            this.cmbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClient.Location = new System.Drawing.Point(180, 107); this.cmbClient.Size = new System.Drawing.Size(440, 25);
            // lblPickupCode
            this.lblPickupCode.AutoSize = true; this.lblPickupCode.Location = new System.Drawing.Point(20, 140); this.lblPickupCode.Text = "Код получения:";
            this.txtPickupCode.Location = new System.Drawing.Point(180, 137); this.txtPickupCode.Size = new System.Drawing.Size(120, 24);
            // lblStatus
            this.lblStatus.AutoSize = true; this.lblStatus.Location = new System.Drawing.Point(310, 140); this.lblStatus.Text = "Статус:";
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Location = new System.Drawing.Point(380, 137); this.cmbStatus.Size = new System.Drawing.Size(150, 25);
            // dataGridViewItems
            this.dataGridViewItems.AllowUserToAddRows = false;
            this.dataGridViewItems.AllowUserToDeleteRows = false;
            this.dataGridViewItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewItems.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewItems.Location = new System.Drawing.Point(20, 180); this.dataGridViewItems.Size = new System.Drawing.Size(600, 150);
            // lblProduct
            this.lblProduct.AutoSize = true; this.lblProduct.Location = new System.Drawing.Point(20, 340); this.lblProduct.Text = "Товар:";
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.Location = new System.Drawing.Point(80, 337); this.cmbProduct.Size = new System.Drawing.Size(300, 25);
            // lblQty
            this.lblQty.AutoSize = true; this.lblQty.Location = new System.Drawing.Point(390, 340); this.lblQty.Text = "Кол-во:";
            this.txtQty.Location = new System.Drawing.Point(450, 337); this.txtQty.Size = new System.Drawing.Size(80, 24);
            // btnAddItem
            this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddItem.ForeColor = System.Drawing.Color.White;
            this.btnAddItem.Location = new System.Drawing.Point(540, 335); this.btnAddItem.Size = new System.Drawing.Size(80, 28);
            this.btnAddItem.Text = "Добавить"; this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // btnSave
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(75, 0, 130);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(20, 400); this.btnSave.Size = new System.Drawing.Size(150, 38);
            this.btnSave.Text = "Сохранить"; this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // btnBack
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(106, 90, 205);
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(470, 400); this.btnBack.Size = new System.Drawing.Size(150, 38);
            this.btnBack.Text = "Назад"; this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // OrderEditForm
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(644, 461);
            this.Controls.Add(this.lblOrderNumber); this.Controls.Add(this.txtOrderNumber);
            this.Controls.Add(this.lblOrderDate); this.Controls.Add(this.dtpOrderDate);
            this.Controls.Add(this.lblDeliveryDate); this.Controls.Add(this.dtpDeliveryDate);
            this.Controls.Add(this.lblPickupPoint); this.Controls.Add(this.cmbPickupPoint);
            this.Controls.Add(this.lblClient); this.Controls.Add(this.cmbClient);
            this.Controls.Add(this.lblPickupCode); this.Controls.Add(this.txtPickupCode);
            this.Controls.Add(this.lblStatus); this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.dataGridViewItems);
            this.Controls.Add(this.lblProduct); this.Controls.Add(this.cmbProduct);
            this.Controls.Add(this.lblQty); this.Controls.Add(this.txtQty);
            this.Controls.Add(this.btnAddItem);
            this.Controls.Add(this.btnSave); this.Controls.Add(this.btnBack);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "OrderEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Заказ";
            this.Load += new System.EventHandler(this.OrderEditForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewItems)).EndInit();
            this.ResumeLayout(false); this.PerformLayout();
        }

        private System.Windows.Forms.Label lblOrderNumber, lblOrderDate, lblDeliveryDate, lblPickupPoint, lblClient, lblPickupCode, lblStatus, lblProduct, lblQty;
        private System.Windows.Forms.TextBox txtOrderNumber, txtPickupCode, txtQty;
        private System.Windows.Forms.DateTimePicker dtpOrderDate, dtpDeliveryDate;
        private System.Windows.Forms.ComboBox cmbPickupPoint, cmbClient, cmbStatus, cmbProduct;
        private System.Windows.Forms.DataGridView dataGridViewItems;
        private System.Windows.Forms.Button btnAddItem, btnSave, btnBack;
    }
}