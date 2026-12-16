using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net.Mail;
using System.Windows;

namespace ISIP324Kovalenko_WPF.Windows
{
    public partial class UserWindow : Window
    {
        private User user;

        public UserWindow(User selectedUser = null)
        {
            InitializeComponent();
            user = selectedUser;
            cmbRole.ItemsSource = Core.Context.Role.OrderBy(r => r.Id).ToList();

            if (user == null)
            {
                cmbRole.SelectedValue = 1;
                return;
            }

            Title = "Изменение пользователя";
            Heading.Text = Title;
            txtLastName.Text = user.LastName;
            txtFirstName.Text = user.FirstName;
            txtMiddleName.Text = user.MiddleName;
            txtPhone.Text = user.PhoneNumber;
            txtEmail.Text = user.Email;
            cmbRole.SelectedValue = user.RoleId;
            PasswordHint.Text = "Новый пароль (оставьте пустым, чтобы сохранить старый)";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string error = SaveUser();
            if (error != "")
            {
                ErrorText.Text = error;
                ErrorText.Visibility = Visibility.Visible;
                return;
            }
            DialogResult = true;
        }

        private string SaveUser()
        {
            if (!Core.IsAdmin())
                return "Изменять пользователей может только администратор.";

            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password;
            Role role = cmbRole.SelectedItem as Role;

            if (lastName == "" || firstName == "" || phone == "" || email == "" || role == null)
                return "Заполните фамилию, имя, телефон, email и выберите роль.";

            try
            {
                if (new MailAddress(email).Address != email)
                    return "Введите корректный email.";
            }
            catch (FormatException)
            {
                return "Введите корректный email.";
            }

            if (password != txtConfirm.Password)
                return "Пароли не совпадают.";

            if ((user == null || password != "") && (password.Length < 8 || string.IsNullOrWhiteSpace(password)))
                return "Пароль должен содержать не менее 8 символов.";

            int id = 0;
            if (user != null)
                id = user.Id;

            if (Core.Context.User.Any(u => u.Id != id && u.Email == email))
                return "Этот email уже используется.";

            if (Core.Context.User.Any(u => u.Id != id && u.PhoneNumber == phone))
                return "Этот номер телефона уже используется.";

            if (user != null && role.Id != 4 && Core.IsLastAdmin(user))
                return "Сначала назначьте другого активного администратора.";

            User account = user;
            if (account == null)
            {
                account = new User();
                Core.Context.User.Add(account);
            }

            account.LastName = lastName;
            account.FirstName = firstName;
            account.MiddleName = txtMiddleName.Text.Trim();
            account.PhoneNumber = phone;
            account.Email = email;
            account.Role = role;
            account.RoleId = role.Id;
            if (password != "")
                account.Password = password;

            try
            {
                Core.Context.SaveChanges();
                return "";
            }
            catch (DbUpdateException)
            {
                if (user == null)
                    Core.Context.Entry(account).State = EntityState.Detached;
                else
                    Core.Context.Entry(account).Reload();

                return "Не удалось сохранить пользователя. Проверьте введённые данные.";
            }
        }
    }
}
