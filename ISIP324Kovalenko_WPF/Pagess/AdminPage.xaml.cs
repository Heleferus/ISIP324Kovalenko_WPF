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
            if (!Core.IsAdmin())
            {
                lstUsers.ItemsSource = null;
                return;
            }

            lstUsers.ItemsSource = Core.Context.User.OrderBy(u => u.LastName)
                .ThenBy(u => u.FirstName).ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!Core.IsAdmin()) return;

            UserWindow window = new UserWindow();
            window.Owner = Window.GetWindow(this);
            if (window.ShowDialog() == true)
                LoadUsers();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (!Core.IsAdmin()) return;

            Button button = sender as Button;
            User user = button.DataContext as User;
            UserWindow window = new UserWindow(user);
            window.Owner = Window.GetWindow(this);
            if (window.ShowDialog() == true)
                RefreshUsers(user);
        }

        private void Freeze_Click(object sender, RoutedEventArgs e)
        {
            if (!Core.IsAdmin()) return;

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

            ChangeStatus(user);
            RefreshUsers(user);
        }

        private void ChangeStatus(User user)
        {
            if (!Core.IsAdmin()) return;

            if (Core.IsLastAdmin(user))
            {
                MessageBox.Show("Нельзя заморозить последнего активного администратора.");
                return;
            }

            user.IsFrozen = !user.IsFrozen;
            try
            {
                Core.Context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                Core.Context.Entry(user).Reload();
                MessageBox.Show("Не удалось изменить статус пользователя.");
            }
        }

        private void RefreshUsers(User user)
        {
            if (user.Id == Core.CurrentUser.Id)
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
