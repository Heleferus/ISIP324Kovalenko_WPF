using System.Windows;
using System.Windows.Controls;

namespace ISIP324Kovalenko_WPF.Pagess
{
    public partial class ReservationPage : Page
    {
        private int serviceId;
        private int masterId;

        public ReservationPage(ServiceType selectedService = null, User selectedMaster = null)
        {
            InitializeComponent();
            if (selectedService != null && selectedMaster != null)
            {
                serviceId = selectedService.Id;
                masterId = selectedMaster.Id;
                SelectionText.Text = selectedService.ServiceName + " — " + selectedMaster.LastName + " " + selectedMaster.FirstName;
            }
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
            AppointmentsList.ItemsSource = Core.FreeSlots(masterId, serviceId, DateFilter.SelectedDate);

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
            if (!Core.CanBook())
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
