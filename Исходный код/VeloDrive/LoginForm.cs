using System;
using System.Data;
using System.Windows.Forms;

namespace VeloDrive
{
    public partial class LoginForm : Form
    {
        private DatabaseHelper dbHelper = new DatabaseHelper();

        public LoginForm()
        {
            InitializeComponent();
            this.Icon = Properties.Resources.app;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtLogin.Text.Trim() == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Введите логин и пароль или продолжите работу в роли гостя.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                DataRow user = dbHelper.GetUser(txtLogin.Text.Trim(), txtPassword.Text);
                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль. Проверьте ввод или продолжите работу в роли гостя.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                CurrentUser.UserId = Convert.ToInt32(user["Id"]);
                CurrentUser.FullName = user["FullName"].ToString();
                CurrentUser.RoleName = user["RoleName"].ToString();
                OpenProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к базе данных: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuest_Click(object sender, EventArgs e)
        {
            CurrentUser.UserId = 0;
            CurrentUser.FullName = "Гость";
            CurrentUser.RoleName = "Гость";
            OpenProducts();
        }

        private void OpenProducts()
        {
            Hide();
            new ProductsForm().Show();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}