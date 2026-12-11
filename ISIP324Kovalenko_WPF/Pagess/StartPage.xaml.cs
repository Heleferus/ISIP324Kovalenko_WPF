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

namespace ISIP324Kovalenko_WPF.Pagess
{
    /// <summary>
    /// Логика взаимодействия для StartPage.xaml
    /// </summary>
    public partial class StartPage : Page
    {
        private bool isLoadingFilters;

        public StartPage()
        {
            InitializeComponent();
            Loaded += StartPage_Loaded;
        }

        private void StartPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadServicesAndMasters();
        }

        private void LoadServicesAndMasters()
        {
            isLoadingFilters = true;

            var services = Core.Context.ServiceType
                .Where(service => service.IsActive)
                .OrderBy(service => service.ServiceName)
                .ToList();

            var masters = Core.Context.MasterService
                .Where(link => link.User != null && !link.User.IsFrozen)
                .Select(link => link.User)
                .Distinct()
                .OrderBy(user => user.LastName)
                .ThenBy(user => user.FirstName)
                .ToList();

            ServiceFilter.ItemsSource = services;
            MasterFilter.ItemsSource = masters;

            isLoadingFilters = false;
            ApplyFilters();
        }

        private void Filters_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (isLoadingFilters)
                return;

            if (sender == ServiceFilter)
            {
                UpdateMastersForSelectedService();
            }

            ApplyFilters();
        }

        private void UpdateMastersForSelectedService()
        {
            ServiceType selectedService = ServiceFilter.SelectedItem as ServiceType;
            if (selectedService == null)
                return;

            User selectedMaster = MasterFilter.SelectedItem as User;

            var masters = Core.Context.MasterService
                .Where(link => link.ServiceTypeId == selectedService.Id
                    && link.User != null
                    && !link.User.IsFrozen)
                .Select(link => link.User)
                .Distinct()
                .OrderBy(user => user.LastName)
                .ThenBy(user => user.FirstName)
                .ToList();

            isLoadingFilters = true;
            MasterFilter.ItemsSource = masters;

            if (selectedMaster != null && masters.Any(user => user.Id == selectedMaster.Id))
                MasterFilter.SelectedItem = masters.First(user => user.Id == selectedMaster.Id);
            else
                MasterFilter.SelectedIndex = -1;

            isLoadingFilters = false;
        }

        private void DateFilter_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (isLoadingFilters)
                return;

            ServiceType selectedService = ServiceFilter.SelectedItem as ServiceType;
            User selectedMaster = MasterFilter.SelectedItem as User;

            var query = Core.Context.Appointment
                .Where(appointment => !appointment.IsBooked
                    && !appointment.IsCancelled
                    && !appointment.IsCompleted
                    && appointment.AppointmentDateTime >= DateTime.Now);

            if (selectedService != null)
                query = query.Where(appointment => appointment.ServiceTypeId == selectedService.Id);

            if (selectedMaster != null)
                query = query.Where(appointment => appointment.MasterId == selectedMaster.Id);

            if (DateFilter.SelectedDate.HasValue)
            {
                DateTime selectedDate = DateFilter.SelectedDate.Value.Date;
                DateTime nextDate = selectedDate.AddDays(1);
                query = query.Where(appointment => appointment.AppointmentDateTime >= selectedDate
                    && appointment.AppointmentDateTime < nextDate);
            }

            var appointments = query
                .OrderBy(appointment => appointment.AppointmentDateTime)
                .ToList();

            AppointmentsList.ItemsSource = appointments;
            EmptyText.Visibility = appointments.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            isLoadingFilters = true;
            ServiceFilter.SelectedIndex = -1;
            MasterFilter.SelectedIndex = -1;
            DateFilter.SelectedDate = null;

            MasterFilter.ItemsSource = Core.Context.MasterService
                .Where(link => link.User != null && !link.User.IsFrozen)
                .Select(link => link.User)
                .Distinct()
                .OrderBy(user => user.LastName)
                .ThenBy(user => user.FirstName)
                .ToList();

            isLoadingFilters = false;
            ApplyFilters();
        }

        private void SelectAppointment_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Appointment appointment = button?.Tag as Appointment;
            if (appointment == null)
                return;

            NavigationService.Navigate(new SelectedReservationPage(appointment));
        }

        private void GoodsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GoodsPage());
        }
    }
}
