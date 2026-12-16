using System;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP324Kovalenko_WPF.Pagess
{
    public partial class SelectedReservationPage : Page
    {
        private Appointment appointment;

        public SelectedReservationPage(Appointment selectedAppointment)
        {
            InitializeComponent();
            appointment = selectedAppointment;
            DataContext = appointment;

            User master = appointment.User1;
            MasterText.Text = "Мастер: " + master.LastName + " " + master.FirstName + " " + master.MiddleName;
            cmbPayment.ItemsSource = Core.Context.PaymentMethod.ToList();

            if (Core.CurrentRole == 3)
                ClientPanel.Visibility = Visibility.Visible;
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            string search = txtSearch.Text.Trim();
            cmbClient.ItemsSource = null;
            if (search == "")
                return;

            cmbClient.ItemsSource = Core.Context.User
                .Where(u => u.RoleId == 1 && !u.IsFrozen)
                .Where(u => u.PhoneNumber.Contains(search) ||
                    (u.LastName + " " + u.FirstName + " " + (u.MiddleName ?? "")).Contains(search))
                .ToList();
        }

        private void Book_Click(object sender, RoutedEventArgs e)
        {
            User client = Core.CurrentUser;
            if (!Core.CanBook())
                return;

            if (client.RoleId == 3)
            {
                client = cmbClient.SelectedItem as User;
                if (client == null)
                {
                    MessageBox.Show("Найдите и выберите клиента.");
                    return;
                }
            }

            PaymentMethod payment = cmbPayment.SelectedItem as PaymentMethod;
            if (payment == null)
            {
                MessageBox.Show("Выберите способ оплаты.");
                return;
            }

            string text = "Клиент: " + client.LastName + " " + client.FirstName +
                "\nУслуга: " + appointment.ServiceType.ServiceName +
                "\n" + MasterText.Text +
                "\nДата и время: " + appointment.AppointmentDateTime.ToString("dd.MM.yyyy HH:mm") +
                "\nСтоимость: " + appointment.ServicePriceAtBooking.ToString("N2") + " ₽" +
                "\nОплата: " + payment.MethodName + "\n\nПодтвердить запись?";

            if (MessageBox.Show(text, "Подтверждение записи", MessageBoxButton.YesNo,
                MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes)
                return;

            bool available = Core.Context.MasterService.Any(m => m.MasterId == appointment.MasterId &&
                m.ServiceTypeId == appointment.ServiceTypeId && !m.User.IsFrozen && m.User.RoleId == 2);

            if (!available || appointment.Status != 0 || appointment.AppointmentDateTime <= DateTime.Now)
            {
                MessageBox.Show("Это время уже недоступно. Выберите другое.");
            }
            else
            {
                try
                {
                    SaveAppointment(client, payment);
                    MessageBox.Show("Запись оформлена.");
                }
                catch (DbUpdateConcurrencyException)
                {
                    MessageBox.Show("Запись уже изменилась. Выберите время заново.");
                }
                catch (DbUpdateException)
                {
                    MessageBox.Show("Не удалось сохранить запись. Проверьте данные и повторите попытку.");
                    return;
                }
            }

            btnBook.IsEnabled = false;
            NavigationService.GoBack();
        }

        private void SaveAppointment(User client, PaymentMethod payment)
        {
            appointment.ClientId = client.Id;
            appointment.PaymentMethodId = payment.Id;
            appointment.Comment = txtComment.Text.Trim();
            appointment.Status = 1;

            try
            {
                Core.Context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                Core.Context.Entry(appointment).Reload();
                throw;
            }
        }
    }
}
