using System.Windows;

namespace AuthApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Установим начальную видимость водяного текста для PasswordBox
            UpdatePasswordWatermark();
        }

        private void UpdatePasswordWatermark()
        {
            pwdWatermark.Visibility = string.IsNullOrEmpty(txtPassword.Password) ? Visibility.Visible : Visibility.Collapsed;
        }

        private void txtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            UpdatePasswordWatermark();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            // Создаем новое окно казино
            CasinoMainWindow casinoWindow = new CasinoMainWindow();

            // Показываем окно казино
            casinoWindow.Show();

            // Закрываем текущее окно авторизации
            this.Close();
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Переход на регистрацию...");
        }
    }
}
