using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;

namespace ISIP324Kovalenko_WPF.Pagess
{
    public partial class AccountPage : Page
    {
        public AccountPage()
        {
            InitializeComponent();
            Loaded += AccountPage_Loaded;
        }

        private void AccountPage_Loaded(object sender, RoutedEventArgs e)
        {
            User user = Core.CurrentUser;
            if (user == null || !IsClient(user))
            {
                MessageBox.Show("Личный кабинет доступен только авторизованным клиентам.", "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new StartPage());
                return;
            }

            UserDetailsText.Text = string.Join(" ", new[] { user.LastName, user.FirstName, user.MiddleName }.Where(value => !string.IsNullOrWhiteSpace(value))) + "  •  " + user.Email + "  •  " + user.PhoneNumber;

            var appointments = Core.Context.Appointment.Include("ServiceType").Include("User1").Include("PaymentMethod") .Where(appointment => appointment.ClientId == user.Id) .OrderByDescending(appointment => appointment.AppointmentDateTime) .ToList();
            AppointmentsList.ItemsSource = appointments;
            NoAppointmentsText.Visibility = appointments.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            var orders = Core.Context.Order.Include("PaymentMethod").Include("OrderProduct.Product").Where(order => order.UserId == user.Id).OrderByDescending(order => order.CreatedAt).ToList();
            OrdersList.ItemsSource = orders;
            NoOrdersText.Visibility = orders.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private bool IsClient(User user)
        {
            string roleName = user.Role == null ? string.Empty : user.Role.RoleName;
            return user.RoleId == 1 || string.Equals(roleName, "Клиент", System.StringComparison.CurrentCultureIgnoreCase) || string.Equals(roleName, "Client", System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
