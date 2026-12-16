using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP324Kovalenko_WPF.Pagess
{
    public partial class StartPage : Page
    {
        public StartPage()
        {
            InitializeComponent();
            ServiceFilter.ItemsSource = Core.Context.ServiceType.OrderBy(s => s.ServiceName).ToList();
        }

        private void ServiceFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ServiceType service = ServiceFilter.SelectedItem as ServiceType;
            MasterFilter.ItemsSource = null;
            MasterFilter.IsEnabled = false;
            ShowSlotsButton.IsEnabled = false;

            if (service == null)
            {
                SelectionHint.Text = "Сначала выберите услугу.";
                return;
            }

            var masters = Core.Context.MasterService.Where(m => m.ServiceTypeId == service.Id && m.User.RoleId == 2 && !m.User.IsFrozen).Select(m => m.User).OrderBy(u => u.LastName).ThenBy(u => u.FirstName).ToList();

            if (masters.Count == 0)
            {
                SelectionHint.Text = "Для этой услуги пока нет мастеров.";
                return;
            }

            MasterFilter.ItemsSource = masters;
            MasterFilter.IsEnabled = true;
            SelectionHint.Text = "Выберите мастера.";
        }

        private void MasterFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowSlotsButton.IsEnabled = MasterFilter.SelectedItem != null;
            if (MasterFilter.SelectedItem != null)
                SelectionHint.Text = "Теперь можно посмотреть свободное время.";
            else
                SelectionHint.Text = "Выберите мастера.";
        }

        private void ShowSlotsButton_Click(object sender, RoutedEventArgs e)
        {
            ServiceType service = ServiceFilter.SelectedItem as ServiceType;
            User master = MasterFilter.SelectedItem as User;
            if (service == null || master == null)
                return;

            User user = Core.CurrentUser;
            if (user != null && user.RoleId != 1 && user.RoleId != 3)
            {
                MessageBox.Show("Записать на услугу может клиент или менеджер.");
                return;
            }

            NavigationService.Navigate(new ReservationPage(service, master));
        }
    }
}
