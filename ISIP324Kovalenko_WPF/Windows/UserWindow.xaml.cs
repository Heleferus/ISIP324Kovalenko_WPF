using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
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
            if (Core.CurrentRole != 4)
                return "Изменять пользователей может только администратор.";

            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password;
            Role role = cmbRole.SelectedItem as Role;

            if (lastName == "" || firstName == "" || role == null)
                return "Заполните фамилию, имя и выберите роль.";

            int id = 0;
            if (user != null)
                id = user.Id;

            string error = Core.CheckContacts(email, phone, id);
            if (error != "")
                return error;

            // При редактировании оба поля пароля можно оставить пустыми.
            if (user == null || password != "" || txtConfirm.Password != "")
            {
                error = Core.CheckPassword(password, txtConfirm.Password);
                if (error != "")
                    return error;
            }

            if (user != null && role.Id != 4 && Core.IsLastAdmin(user))
                return "Сначала назначьте другого активного администратора.";

            if (user != null && role.Id != 2 && Core.HasMasterAppointments(user))
                return "У мастера есть незавершённые записи. Сначала завершите или отмените их.";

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
