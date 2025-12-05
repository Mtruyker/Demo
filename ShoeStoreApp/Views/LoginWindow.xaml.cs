using System.Windows;
using ShoeStoreApp.Data;
using Npgsql;
using System.Data;

namespace ShoeStoreApp.Views
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text;
            string password = PasswordBox.Password;

            try
            {
                // Используем параметризованный запрос для безопасности
                string sql = "SELECT \"ID\", \"Role\", \"FullName\" FROM \"User\" WHERE \"Login\" = @login AND \"Password\" = @password";
                
                var parameters = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@login", login),
                    new NpgsqlParameter("@password", password)
                };

                DataTable dt = DbContext.ExecuteQuery(sql, parameters);

                if (dt.Rows.Count > 0)
                {
                    // Успешная авторизация
                    var userRole = dt.Rows[0]["Role"].ToString();
                    var userName = dt.Rows[0]["FullName"].ToString();
                    
                    MessageBox.Show($"Добро пожаловать, {userName}! Ваша роль: {userRole}", "Успешный вход");

                    // Открытие главного окна в зависимости от роли
                    var mainWindow = new MainWindow(userRole);
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль.", "Ошибка авторизации");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}", "Ошибка");
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            // Вход в роли гостя
            var mainWindow = new MainWindow("Гость");
            mainWindow.Show();
            this.Close();
        }
    }
}
