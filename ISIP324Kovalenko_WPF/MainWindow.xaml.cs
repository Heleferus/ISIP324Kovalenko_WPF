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
using System.Windows.Navigation;
using System.Windows.Shapes;
using ISIP324Kovalenko_WPF.Windows;

namespace ISIP324Kovalenko_WPF
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ConfigureMenu();
        }

        public void ConfigureMenu()
        {
            MainMenu.Items.Clear();

            AddMenuItem("Главная", "Pagess/StartPage.xaml");

            if (Core.CurrentUser == null)
            {
                AddMenuItem("Записаться", "Pagess/ReservationPage.xaml");
                AddMenuItem("Косметика", "Pagess/GoodsPage.xaml");
                CurrentUserText.Text = "";
                LoginButton.Visibility = Visibility.Visible;
                LogoutButton.Visibility = Visibility.Collapsed;
                return;
            }

            string role = GetRoleName();

            if (role == "admin" || role == "administrator" || role == "администратор" || Core.CurrentUser.RoleId == 4)
            {
                AddMenuItem("Администрирование", "Pagess/AdminPage.xaml");
            }
            else if (role == "manager" || role == "менеджер" || Core.CurrentUser.RoleId == 3)
            {
                AddMenuItem("Записи", "Pagess/ManagerPage.xaml");
                AddMenuItem("Заказы", "Pagess/ManagerPage.xaml");
                AddMenuItem("Товары", "Pagess/ManagerPage.xaml");
                AddMenuItem("Справочники", "Pagess/ManagerPage.xaml");
            }
            else if (role == "master" || role == "мастер" || Core.CurrentUser.RoleId == 2)
            {
                AddMenuItem("Мои записи", "Pagess/MasterPage.xaml");
                AddMenuItem("Косметика", "Pagess/GoodsPage.xaml");
            }
            else
            {
                AddMenuItem("Записаться", "Pagess/ReservationPage.xaml");
                AddMenuItem("Косметика", "Pagess/GoodsPage.xaml");
                AddMenuItem("Корзина", "Pagess/CartPage.xaml");
                AddMenuItem("Личный кабинет", "Pagess/AccountPage.xaml");
            }

            string fullName = string.Join(" ", new[]
            {
                Core.CurrentUser.LastName,
                Core.CurrentUser.FirstName
            }.Where(value => !string.IsNullOrWhiteSpace(value)));

            CurrentUserText.Text = string.IsNullOrWhiteSpace(fullName) ? Core.CurrentUser.Email : fullName;
            LoginButton.Visibility = Visibility.Collapsed;
            LogoutButton.Visibility = Visibility.Visible;
        }

        private string GetRoleName()
        {
            if (Core.CurrentUser.Role != null)
                return (Core.CurrentUser.Role.RoleName ?? string.Empty).Trim().ToLowerInvariant();

            return string.Empty;
        }

        private void AddMenuItem(string header, string pageUri)
        {
            MenuItem item = new MenuItem
            {
                Header = header,
                FontWeight = FontWeights.SemiBold,
                Tag = pageUri
            };
            item.Click += NavigateMenuItem_Click;
            MainMenu.Items.Add(item);
        }

        private void NavigateMenuItem_Click(object sender, RoutedEventArgs e)
        {
            MenuItem item = sender as MenuItem;
            if (item != null && item.Tag is string pageUri)
                MainFrame.Navigate(new Uri(pageUri, UriKind.Relative));
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow
            {
                Owner = this
            };

            bool? dialogResult = loginWindow.ShowDialog();
            if (dialogResult == true)
                ConfigureMenu();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            ConfigureMenu();
            MainFrame.Navigate(new Uri("Pagess/StartPage.xaml", UriKind.Relative));
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
                MainFrame.GoBack();
            else
                MainFrame.Navigate(new Uri("Pagess/StartPage.xaml", UriKind.Relative));
        }

        public void SetCurrentUser(User user)
        {
            Core.CurrentUser = user;
            ConfigureMenu();
        }
    }
}
