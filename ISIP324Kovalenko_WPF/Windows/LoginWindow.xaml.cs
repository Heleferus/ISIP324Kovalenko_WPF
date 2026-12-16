using System.Linq;
using System.Windows;

namespace ISIP324Kovalenko_WPF.Windows
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Введите email и пароль.");
                return;
            }

            User user = Core.Context.User.FirstOrDefault(item => item.Email == email && item.Password == password);

            if (user == null)
            {
                ShowError("Неверный email или пароль.");
                return;
            }

            if (user.IsFrozen)
            {
                ShowError("Аккаунт заблокирован.");
                return;
            }

            Core.CurrentUser = user;
            DialogResult = true;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            RegistrationWindow registrationWindow = new RegistrationWindow
            {
                Owner = this
            };

            if (registrationWindow.ShowDialog() == true)
            {
                EmailTextBox.Text = registrationWindow.CreatedUserEmail;
                PasswordBox.Clear();
                ErrorText.Text = "Аккаунт создан. Теперь войдите, указав пароль.";
                ErrorText.Foreground = System.Windows.Media.Brushes.SeaGreen;
                ErrorText.Visibility = Visibility.Visible;
            }
        }

        private void ShowError(string message)
        {
            ErrorText.Foreground = System.Windows.Media.Brushes.Firebrick;
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }
    }
}
