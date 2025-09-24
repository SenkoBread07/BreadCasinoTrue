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
            string login = txtLogin.Text;
            string password = txtPassword.Password;
            bool remember = chkRemember.IsChecked ?? false;

            MessageBox.Show($"Логин: {login}\nПароль: {password}\nЗапомнить: {remember}");
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Переход на регистрацию...");
        }
    }
}
