namespace PracticeWork4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
            cmbEmailServer.Items.AddRange(new string[] {
                "gmail.com",
                "ukr.net",
                "yahoo.com",
                "outlook.com",
                "meta.ua"
            });

           
            if (cmbEmailServer.Items.Count > 0)
            {
                cmbEmailServer.SelectedIndex = 0;
            }

            
            txtPassword.PasswordChar = '*';
            txtConfirmPassword.PasswordChar = '*';
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string emailUser = txtEmailUser.Text.Trim();
            string? emailServer = cmbEmailServer.SelectedItem?.ToString();

            
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(emailUser) || string.IsNullOrEmpty(emailServer))
            {
                MessageBox.Show("Будь ласка, заповніть всі поля!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }

            
            if (password != confirmPassword)
            {
                MessageBox.Show("Паролі не співпадають! Спробуйте ще раз.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtConfirmPassword.Clear();
                txtPassword.Focus();
                return;
            }

            
            string fullEmail = $"{emailUser}@{emailServer}";

            
            txtResult.Text = "=== Успішна реєстрація ===\r\n" +
                             $"Логін: {login}\r\n" +
                             $"Email: {fullEmail}\r\n" +
                             $"Пароль: [Приховано з міркувань безпеки]";
        }
    }
    
}
