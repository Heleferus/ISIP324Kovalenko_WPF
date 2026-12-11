using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ISIP324Kovalenko_WPF.Windows
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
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
            Close();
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
