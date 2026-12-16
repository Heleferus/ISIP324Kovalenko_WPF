using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP324Kovalenko_WPF.Pagess
{
    public partial class ReservationPage : Page
    {
        private ServiceType service;
        private User master;

        public ReservationPage(ServiceType selectedService = null, User selectedMaster = null)
        {
            InitializeComponent();
            service = selectedService;
            master = selectedMaster;

            if (service != null && master != null)
                SelectionText.Text = service.ServiceName + " — " + master.LastName + " " + master.FirstName;
            else
                SelectionText.Text = "Все услуги и мастера";

            Loaded += ReservationPage_Loaded;
        }

        private void ReservationPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            DateTime now = DateTime.Now;
            var appointments = Core.Context.Appointment.Where(a => a.Status == 0 && a.AppointmentDateTime >= now && !a.User1.IsFrozen && a.User1.RoleId == 2).Where(a => Core.Context.MasterService.Any(m => m.MasterId == a.MasterId && m.ServiceTypeId == a.ServiceTypeId));

            if (service != null && master != null)
            {
                appointments = appointments.Where(a => a.ServiceTypeId == service.Id && a.MasterId == master.Id);
            }

            if (DateFilter.SelectedDate != null)
            {
                DateTime day = DateFilter.SelectedDate.Value.Date;
                DateTime nextDay = day.AddDays(1);
                appointments = appointments.Where(a => a.AppointmentDateTime >= day && a.AppointmentDateTime < nextDay);
            }

            AppointmentsList.ItemsSource = appointments.OrderBy(a => a.AppointmentDateTime).ToList();

            if (AppointmentsList.Items.Count == 0)
                EmptyText.Visibility = Visibility.Visible;
            else
                EmptyText.Visibility = Visibility.Collapsed;
        }

        private void DateFilter_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadAppointments();
        }

        private void ResetDateButton_Click(object sender, RoutedEventArgs e)
        {
            DateFilter.SelectedDate = null;
        }

        private void SelectAppointment_Click(object sender, RoutedEventArgs e)
        {
            User user = Core.CurrentUser;
            if (user == null || (user.RoleId != 1 && user.RoleId != 3))
            {
                MessageBox.Show("Для записи войдите как клиент или менеджер.");
                return;
            }

            Button button = sender as Button;
            Appointment appointment = button.DataContext as Appointment;
            if (appointment != null)
                NavigationService.Navigate(new SelectedReservationPage(appointment));
        }
    }
}
