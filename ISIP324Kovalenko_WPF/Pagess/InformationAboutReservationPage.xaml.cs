using System;
using System.Data.Entity.Infrastructure;
using System.Windows;
using System.Windows.Controls;

namespace ISIP324Kovalenko_WPF.Pagess
{
    public partial class InformationAboutReservationPage : Page
    {
        private Appointment appointment;

        public InformationAboutReservationPage(Appointment selectedAppointment)
        {
            InitializeComponent();
            appointment = selectedAppointment;
        }

        private bool IsMyAppointment()
        {
            User master = Core.CurrentUser;
            return master != null && master.RoleId == 2 && !master.IsFrozen &&
                   appointment.MasterId == master.Id && appointment.ClientId != null;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            Core.Context.Entry(appointment).Reload();
            DataContext = null;
            btnComplete.Visibility = Visibility.Collapsed;
            if (!IsMyAppointment())
            {
                NavigationService.Navigate(new StartPage());
                return;
            }

            DataContext = appointment;
            CommentText.Text = "Комментарий: " + appointment.Comment;
            if (string.IsNullOrWhiteSpace(appointment.Comment))
                CommentText.Text = "Комментария нет";

            if (appointment.Status == 1)
            {
                StatusText.Text = "Запланирована";
                btnComplete.Visibility = Visibility.Visible;
            }
            else if (appointment.Status == 2)
                StatusText.Text = "Выполнена";
            else
                StatusText.Text = "Отменена";
        }

        private void Complete_Click(object sender, RoutedEventArgs e)
        {
            if (appointment.AppointmentDateTime > DateTime.Now)
            {
                MessageBox.Show("Время записи ещё не наступило.");
                return;
            }

            if (MessageBox.Show("Клиент пришёл и услуга выполнена?", "Завершение записи",
                MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes)
                return;

            if (!CompleteAppointment())
                MessageBox.Show("Запись изменилась или уже недоступна.");

            NavigationService.GoBack();
        }

        private bool CompleteAppointment()
        {
            if (!IsMyAppointment() || appointment.Status != 1 || appointment.AppointmentDateTime > DateTime.Now)
                return false;

            int? clientId = appointment.ClientId;
            DateTime date = appointment.AppointmentDateTime;
            int serviceId = appointment.ServiceTypeId;
            Core.Context.Entry(appointment).Reload();
            if (!IsMyAppointment() || appointment.Status != 1 || appointment.ClientId != clientId ||
                appointment.AppointmentDateTime != date || appointment.ServiceTypeId != serviceId)
                return false;

            appointment.Status = 2;
            try
            {
                Core.Context.SaveChanges();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                Core.Context.Entry(appointment).Reload();
                return false;
            }
        }
    }
}
