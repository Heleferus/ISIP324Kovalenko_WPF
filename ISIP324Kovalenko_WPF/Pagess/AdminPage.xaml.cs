using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ISIP324Kovalenko_WPF.Windows;

namespace ISIP324Kovalenko_WPF.Pagess
{
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
        }

        private void AdminPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            if (Core.CurrentRole != 4)
            {
                lstUsers.ItemsSource = null;
                return;
            }

            lstUsers.ItemsSource = Core.Context.User.OrderBy(u => u.LastName).ThenBy(u => u.FirstName).ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            OpenUserWindow(null);
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            OpenUserWindow(button.DataContext as User);
        }

        private void OpenUserWindow(User user)
        {
            if (Core.CurrentRole != 4) return;

            UserWindow window = new UserWindow(user);
            window.Owner = Window.GetWindow(this);
            if (window.ShowDialog() == true)
                RefreshUsers(user);
        }

        private void Freeze_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentRole != 4) return;

            Button button = sender as Button;
            User user = button.DataContext as User;
            string question = "Заморозить аккаунт";
            if (user.IsFrozen)
                question = "Разморозить аккаунт";

            question += " " + user.LastName + " " + user.FirstName + "?";
            if (user.Id == Core.CurrentUser.Id)
                question += "\nВы выйдете из своего аккаунта.";

            if (MessageBox.Show(question, "Подтверждение", MessageBoxButton.YesNo,
                MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes)
                return;

            string error = ChangeStatus(user);
            if (error != "")
            {
                MessageBox.Show(error);
                return;
            }
            RefreshUsers(user);
        }

        private string ChangeStatus(User user)
        {
            if (Core.CurrentRole != 4)
                return "Изменять статус может только администратор.";

            if (Core.IsLastAdmin(user))
                return "Нельзя заморозить последнего активного администратора.";

            if (!user.IsFrozen && Core.HasMasterAppointments(user))
                return "У мастера есть незавершённые записи. Сначала завершите или отмените их.";

            user.IsFrozen = !user.IsFrozen;
            try
            {
                Core.Context.SaveChanges();
                return "";
            }
            catch (DbUpdateException)
            {
                Core.Context.Entry(user).Reload();
                return "Не удалось изменить статус пользователя.";
            }
        }

        private void RefreshUsers(User user)
        {
            if (user != null && user.Id == Core.CurrentUser.Id)
            {
                if (user.IsFrozen)
                    Core.CurrentUser = null;

                MainWindow main = Window.GetWindow(this) as MainWindow;
                main.UpdateMenu();
            }
            else
                LoadUsers();
        }
    }
}
