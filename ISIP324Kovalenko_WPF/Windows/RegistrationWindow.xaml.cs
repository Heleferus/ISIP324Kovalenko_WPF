using System.Linq;
using System.Windows;

namespace ISIP324Kovalenko_WPF.Windows
{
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

            if (lastName.Length > 100 || firstName.Length > 100 || middleName.Length > 100)
            {
                ShowError("В каждом поле ФИО допускается не более 100 символов.");
                return;
            }

            if (lastName == "" || firstName == "")
            {
                ShowError("Введите фамилию и имя.");
                return;
            }

            string error = Core.CheckPassword(password, ConfirmPasswordBox.Password);
            if (error == "")
                error = Core.CheckContacts(email, phone, 0);

            if (error != "")
            {
                ShowError(error);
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
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }
    }
}
