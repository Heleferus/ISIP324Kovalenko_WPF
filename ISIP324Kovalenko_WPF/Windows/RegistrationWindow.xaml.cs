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
using System.Net.Mail;

namespace ISIP324Kovalenko_WPF.Windows
{
    /// <summary>
    /// Логика взаимодействия для RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window
    {
        public RegistrationWindow()
        {
            InitializeComponent();
        }

        public string CreatedUserEmail { get; private set; }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string lastName = LastNameTextBox.Text.Trim();
            string firstName = FirstNameTextBox.Text.Trim();
            string middleName = MiddleNameTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Заполните все обязательные поля.");
                return;
            }

            try
            {
                MailAddress address = new MailAddress(email);
                if (!string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase))
                {
                    ShowError("Введите корректный email.");
                    return;
                }
            }
            catch (FormatException)
            {
                ShowError("Введите корректный email.");
                return;
            }

            if (password.Length < 8)
            {
                ShowError("Пароль должен содержать не менее 8 символов.");
                return;
            }

            if (password != ConfirmPasswordBox.Password)
            {
                ShowError("Пароли не совпадают.");
                return;
            }

            if (Core.Context.User.Any(existingUser => existingUser.Email == email))
            {
                ShowError("Пользователь с таким email уже зарегистрирован.");
                return;
            }

            if (Core.Context.User.Any(u => u.PhoneNumber == phone))
            {
                ShowError("Этот номер телефона уже зарегистрирован.");
                return;
            }

            Role clientRole = Core.Context.Role.FirstOrDefault(role => role.RoleName == "Клиент" || role.RoleName == "Client");
            if (clientRole == null)
            {
                ShowError("В базе данных не найдена роль клиента. Обратитесь к администратору.");
                return;
            }

            User user = new User
            {
                RoleId = clientRole.Id,
                LastName = lastName,
                FirstName = firstName,
                MiddleName = string.IsNullOrWhiteSpace(middleName) ? null : middleName,
                PhoneNumber = phone,
                Email = email,
                Password = password,
                IsFrozen = false,
            };

            Core.Context.User.Add(user);
            Core.Context.SaveChanges();

            CreatedUserEmail = email;
            DialogResult = true;
            Close();
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }
    }
}
