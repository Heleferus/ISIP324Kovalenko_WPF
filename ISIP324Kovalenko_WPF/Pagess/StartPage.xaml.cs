using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ISIP324Kovalenko_WPF.Pagess
{
    public partial class StartPage : Page
    {
        private bool isLoadingFilters;
        private List<ServiceType> activeServices;

        public StartPage()
        {
            InitializeComponent();
            Loaded += StartPage_Loaded;
        }

        private void StartPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadServices();
        }

        private void LoadServices()
        {
            isLoadingFilters = true;
            activeServices = Core.Context.ServiceType.Where(service => service.IsActive).OrderBy(service => service.ServiceName).ToList();
            ServiceFilter.ItemsSource = activeServices.Select(service => service.ServiceName).Where(name => !string.IsNullOrWhiteSpace(name)).Distinct().OrderBy(name => name).ToList();
            MasterFilter.ItemsSource = new List<User>();
            isLoadingFilters = false;
            UpdateSelectionState();
        }

        private void ServiceFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (isLoadingFilters)
                return;

            string selectedServiceName = ServiceFilter.SelectedItem as string;
            User selectedMaster = MasterFilter.SelectedItem as User;
            List<int> serviceIds = GetSelectedServiceIds(selectedServiceName);
            var masterQuery = Core.Context.MasterService.Where(link => link.User != null && !link.User.IsFrozen);
            if (serviceIds.Count > 0)
                masterQuery = masterQuery.Where(link => serviceIds.Contains(link.ServiceTypeId));

            List<User> masters = masterQuery.Select(link => link.User).Distinct().OrderBy(user => user.LastName).ThenBy(user => user.FirstName).ToList();
            isLoadingFilters = true;
            MasterFilter.ItemsSource = masters;
            if (selectedMaster != null && masters.Any(master => master.Id == selectedMaster.Id))
                MasterFilter.SelectedItem = masters.First(master => master.Id == selectedMaster.Id);
            else
                MasterFilter.SelectedIndex = -1;
            isLoadingFilters = false;
            UpdateSelectionState();
        }

        private void MasterFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!isLoadingFilters)
                UpdateSelectionState();
        }

        private List<int> GetSelectedServiceIds(string selectedServiceName)
        {
            if (string.IsNullOrWhiteSpace(selectedServiceName) || activeServices == null)
                return new List<int>();

            return activeServices.Where(service => string.Equals(service.ServiceName, selectedServiceName, StringComparison.CurrentCultureIgnoreCase)).Select(service => service.Id).ToList();
        }

        private void UpdateSelectionState()
        {
            bool hasService = ServiceFilter.SelectedItem is string;
            bool hasMaster = MasterFilter.SelectedItem is User;
            ShowSlotsButton.IsEnabled = hasService && hasMaster;
            SelectionHint.Text = hasService ? (hasMaster ? "Выбор готов. Можно посмотреть доступные дату и время." : "Для выбранной услуги выберите мастера.") : "Сначала выберите тип услуги, затем мастера.";
        }

        private void ShowSlotsButton_Click(object sender, RoutedEventArgs e)
        {
            string serviceName = ServiceFilter.SelectedItem as string;
            User master = MasterFilter.SelectedItem as User;
            if (string.IsNullOrWhiteSpace(serviceName) || master == null)
                return;

            NavigationService.Navigate(new ReservationPage(serviceName, master.Id));
        }
    }
}
