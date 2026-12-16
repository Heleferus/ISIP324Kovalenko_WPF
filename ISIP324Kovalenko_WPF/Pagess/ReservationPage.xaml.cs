using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ISIP324Kovalenko_WPF.Pagess
{
    public partial class ReservationPage : Page
    {
        private readonly string serviceName;
        private readonly int? masterId;

        public ReservationPage()
        {
            InitializeComponent();
            SelectionText.Text = "Выберите свободное время для записи или уточните дату.";
            LoadAppointments();
        }

        public ReservationPage(string selectedServiceName, int selectedMasterId) : this()
        {
            serviceName = selectedServiceName;
            masterId = selectedMasterId;
            SelectionText.Text = string.Format("Услуга: {0}. Выберите дату или просмотрите все ближайшие слоты.", serviceName);
            LoadAppointments();
        }

        private void DateFilter_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(serviceName) && masterId.HasValue)
                LoadAppointments();
        }

        private void ResetDateButton_Click(object sender, RoutedEventArgs e)
        {
            DateFilter.SelectedDate = null;
        }

        private void LoadAppointments()
        {
            DateTime now = DateTime.Now;
            var query = Core.Context.Appointment.Where(appointment => !appointment.IsBooked && !appointment.IsCancelled && !appointment.IsCompleted && appointment.AppointmentDateTime >= now);

            if (masterId.HasValue)
                query = query.Where(appointment => appointment.MasterId == masterId.Value);

            if (!string.IsNullOrWhiteSpace(serviceName))
            {
                List<int> serviceIds = Core.Context.ServiceType.Where(service => service.IsActive && service.ServiceName == serviceName).Select(service => service.Id).ToList();
                query = query.Where(appointment => serviceIds.Contains(appointment.ServiceTypeId));
            }

            if (DateFilter.SelectedDate.HasValue)
            {
                DateTime selectedDate = DateFilter.SelectedDate.Value.Date;
                DateTime nextDate = selectedDate.AddDays(1);
                query = query.Where(appointment => appointment.AppointmentDateTime >= selectedDate && appointment.AppointmentDateTime < nextDate);
            }

            List<Appointment> appointments = query.OrderBy(appointment => appointment.AppointmentDateTime).ToList();
            AppointmentsList.ItemsSource = appointments;
            EmptyText.Visibility = appointments.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void SelectAppointment_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Appointment appointment = button == null ? null : button.Tag as Appointment;
            if (appointment != null)
                NavigationService.Navigate(new SelectedReservationPage(appointment));
        }
    }
}
