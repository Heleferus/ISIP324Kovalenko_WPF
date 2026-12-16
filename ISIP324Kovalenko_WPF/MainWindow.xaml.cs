using System.Windows;

using System.Windows.Navigation;
using ISIP324Kovalenko_WPF.Pagess;
using ISIP324Kovalenko_WPF.Windows;

namespace ISIP324Kovalenko_WPF
{
    public partial class MainWindow : Window
    {
        private bool clearHistory;

        public MainWindow()
        {
            InitializeComponent();
            UpdateMenu();
        }

        private void UpdateMenu()
        {
            clearHistory = true;

            ReservationMenu.Visibility = Visibility.Collapsed;
            GoodsMenu.Visibility = Visibility.Collapsed;
            CartMenu.Visibility = Visibility.Collapsed;
            AccountMenu.Visibility = Visibility.Collapsed;
            MasterMenu.Visibility = Visibility.Collapsed;
            ManagerMenu.Visibility = Visibility.Collapsed;
            AdminMenu.Visibility = Visibility.Collapsed;

            User user = Core.CurrentUser;
            if (user == null)
            {
                CurrentUserText.Text = "";
                LoginButton.Visibility = Visibility.Visible;
                LogoutButton.Visibility = Visibility.Collapsed;
                ReservationMenu.Visibility = Visibility.Visible;
                GoodsMenu.Visibility = Visibility.Visible;
                MainFrame.Navigate(new StartPage());
                return;
            }

            CurrentUserText.Text = user.LastName + " " + user.FirstName;
            LoginButton.Visibility = Visibility.Collapsed;
            LogoutButton.Visibility = Visibility.Visible;

            // Номера ролей из таблицы Role.
            if (user.RoleId == 1)
            {
                ReservationMenu.Visibility = Visibility.Visible;
                GoodsMenu.Visibility = Visibility.Visible;
                CartMenu.Visibility = Visibility.Visible;
                AccountMenu.Visibility = Visibility.Visible;
                MainFrame.Navigate(new StartPage());
            }
            else if (user.RoleId == 2)
            {
                MasterMenu.Visibility = Visibility.Visible;
                MainFrame.Navigate(new MasterPage());
            }
            else if (user.RoleId == 3)
            {
                ManagerMenu.Visibility = Visibility.Visible;
                MainFrame.Navigate(new ManagerPage());
            }
            else if (user.RoleId == 4)
            {
                AdminMenu.Visibility = Visibility.Visible;
                MainFrame.Navigate(new AdminPage());
            }
            else
                MainFrame.Navigate(new StartPage());
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            // После входа или выхода убираем страницы предыдущего пользователя.
            if (clearHistory)
            {
                while (MainFrame.CanGoBack)
                    MainFrame.RemoveBackEntry();

                clearHistory = false;
            }

            BackButton.IsEnabled = MainFrame.CanGoBack;
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new StartPage());
        }

        private void Reservation_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null || Core.CurrentUser.RoleId == 1)
                MainFrame.Navigate(new ReservationPage());
        }

        private void Goods_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null || Core.CurrentUser.RoleId == 1)
                MainFrame.Navigate(new GoodsPage());
        }

        private void Cart_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser != null && Core.CurrentUser.RoleId == 1)
                MainFrame.Navigate(new CartPage());
        }

        private void Account_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser != null && Core.CurrentUser.RoleId == 1)
                MainFrame.Navigate(new AccountPage());
        }

        private void Master_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser != null && Core.CurrentUser.RoleId == 2)
                MainFrame.Navigate(new MasterPage());
        }

        private void Manager_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser != null && Core.CurrentUser.RoleId == 3)
                MainFrame.Navigate(new ManagerPage());
        }

        private void Admin_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser != null && Core.CurrentUser.RoleId == 4)
                MainFrame.Navigate(new AdminPage());
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Owner = this;
            if (login.ShowDialog() == true)
                UpdateMenu();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            UpdateMenu();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
                MainFrame.GoBack();
        }
    }
}
