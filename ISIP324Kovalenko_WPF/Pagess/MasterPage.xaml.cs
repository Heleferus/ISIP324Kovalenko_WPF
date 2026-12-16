using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP324Kovalenko_WPF.Pagess
{
    public partial class MasterPage : Page
    {
        public MasterPage()
        {
            InitializeComponent();
        }

        private void MasterPage_Loaded(object sender, RoutedEventArgs e)
        {
            User master = Core.CurrentUser;
            if (master == null || master.RoleId != 2 || master.IsFrozen)
            {
                NavigationService.Navigate(new StartPage());
                return;
            }

            if (cmbStatus.SelectedIndex == -1)
                cmbStatus.SelectedIndex = 0;
            else
                LoadAppointments();

            var services = Core.Context.ServiceType.OrderBy(s => s.ServiceName).ToList();
            var myServices = Core.Context.MasterService.Where(m => m.MasterId == master.Id).Select(m => m.ServiceTypeId).ToList();

            lstServices.ItemsSource = services;
            foreach (var service in services)
            {
                if (myServices.Contains(service.Id))
                    lstServices.SelectedItems.Add(service);
            }
        }

        private void Status_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            User master = Core.CurrentUser;
            if (master == null || master.RoleId != 2 || master.IsFrozen)
                return;

            int status = cmbStatus.SelectedIndex + 1;
            var appointments = Core.Context.Appointment
                .Where(a => a.MasterId == master.Id && a.ClientId != null && a.Status == status);

            if (status == 1)
                lstAppointments.ItemsSource = appointments.OrderBy(a => a.AppointmentDateTime).ToList();
            else
                lstAppointments.ItemsSource = appointments.OrderByDescending(a => a.AppointmentDateTime).ToList();

            if (lstAppointments.Items.Count == 0)
                EmptyText.Visibility = Visibility.Visible;
            else
                EmptyText.Visibility = Visibility.Collapsed;
        }

        private void Appointment_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Appointment appointment = button.DataContext as Appointment;
            NavigationService.Navigate(new InformationAboutReservationPage(appointment));
        }

        private void SaveServices_Click(object sender, RoutedEventArgs e)
        {
            User master = Core.CurrentUser;
            if (master == null || master.RoleId != 2 || master.IsFrozen)
                return;

            SaveServices(master.Id);
            MessageBox.Show("Список услуг сохранён.");
        }

        private void SaveServices(int masterId)
        {
            var myServices = Core.Context.MasterService.Where(m => m.MasterId == masterId).ToList();

            foreach (ServiceType service in lstServices.Items)
            {
                var link = myServices.FirstOrDefault(m => m.ServiceTypeId == service.Id);
                bool selected = lstServices.SelectedItems.Contains(service);

                if (selected && link == null)
                    Core.Context.MasterService.Add(new MasterService { MasterId = masterId, ServiceTypeId = service.Id });

                if (!selected && link != null)
                    Core.Context.MasterService.Remove(link);
            }

            Core.Context.SaveChanges();
        }
    }
}
