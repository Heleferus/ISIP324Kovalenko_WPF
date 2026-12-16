using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP324Kovalenko_WPF.Pagess
{
    public partial class AccountPage : Page
    {
        public AccountPage()
        {
            InitializeComponent();
        }

        private void AccountPage_Loaded(object sender, RoutedEventArgs e)
        {
            User user = Core.CurrentUser;
            if (user == null || user.RoleId != 1)
            {
                MessageBox.Show("Личный кабинет доступен только клиентам.");
                NavigationService.Navigate(new StartPage());
                return;
            }

            DataContext = user;

            lstAppointments.ItemsSource = Core.Context.Appointment
                .Where(a => a.ClientId == user.Id && a.Status != 0)
                .OrderByDescending(a => a.AppointmentDateTime).ToList();

            lstOrders.ItemsSource = Core.Context.Order
                .Where(o => o.UserId == user.Id)
                .OrderByDescending(o => o.CreatedAt).ToList();

            NoAppointmentsText.Visibility = Visibility.Collapsed;
            NoOrdersText.Visibility = Visibility.Collapsed;

            if (lstAppointments.Items.Count == 0)
                NoAppointmentsText.Visibility = Visibility.Visible;

            if (lstOrders.Items.Count == 0)
                NoOrdersText.Visibility = Visibility.Visible;
        }
    }
}
