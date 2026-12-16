using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;

namespace ISIP324Kovalenko_WPF
{
    internal class Core
    {
        public static pr13Entities Context = new pr13Entities();

        public static User CurrentUser { get; set; }

        // 0 — гость, 1 — клиент, 2 — мастер, 3 — менеджер, 4 — администратор.
        public static int CurrentRole
        {
            get
            {
                if (CurrentUser == null || CurrentUser.IsFrozen)
                    return 0;

                return CurrentUser.RoleId;
            }
        }

        public static bool CanViewCatalog()
        {
            return CurrentRole == 0 || CurrentRole == 1;
        }

        public static bool CanBook()
        {
            return CurrentRole == 1 || CurrentRole == 3;
        }

        public static bool HasMasterAppointments(User user)
        {
            if (user.RoleId != 2)
                return false;

            return Context.Appointment.Any(a => a.MasterId == user.Id && a.Status == 1);
        }

        public static bool IsLastAdmin(User user)
        {
            if (user.RoleId != 4 || user.IsFrozen)
                return false;

            return !Context.User.Any(u => u.Id != user.Id && u.RoleId == 4 && !u.IsFrozen);
        }

        // Для нового пользователя id равен 0. При изменении не сравниваем пользователя с самим собой.
        public static string CheckContacts(string email, string phone, int id)
        {
            if (phone == "" || email == "")
                return "Укажите телефон и email.";

            if (phone.Length > 30 || email.Length > 150)
                return "Телефон — до 30 символов, email — до 150.";

            try
            {
                if (new MailAddress(email).Address != email)
                    return "Введите корректный email.";
            }
            catch (FormatException)
            {
                return "Введите корректный email.";
            }

            if (Context.User.Any(u => u.Id != id && u.Email == email))
                return "Этот email уже используется.";

            if (Context.User.Any(u => u.Id != id && u.PhoneNumber == phone))
                return "Этот номер телефона уже используется.";

            return "";
        }

        public static string CheckPassword(string password, string confirm)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8 || password.Length > 256)
                return "Пароль должен содержать от 8 до 256 символов.";

            if (password != confirm)
                return "Пароли не совпадают.";

            return "";
        }

        public static decimal CartTotal(List<CartItem> items)
        {
            return items.Sum(item => item.Product.FinalPrice * item.Quantity);
        }

        // Свободное время для записи клиента и переноса записи менеджером.
        public static List<Appointment> FreeSlots(int masterId = 0, int serviceId = 0, DateTime? date = null)
        {
            DateTime now = DateTime.Now;
            var slots = Context.Appointment
                .Where(a => a.Status == 0 && a.AppointmentDateTime > now)
                .Where(a => a.User1.RoleId == 2 && !a.User1.IsFrozen)
                .Where(a => a.User1.MasterService.Any(m => m.ServiceTypeId == a.ServiceTypeId));

            if (masterId != 0 && serviceId != 0)
                slots = slots.Where(a => a.MasterId == masterId && a.ServiceTypeId == serviceId);

            if (date != null)
            {
                DateTime day = date.Value.Date;
                DateTime end = day == DateTime.MaxValue.Date ? DateTime.MaxValue : day.AddDays(1);
                slots = slots.Where(a => a.AppointmentDateTime >= day && a.AppointmentDateTime < end);
            }

            return slots.OrderBy(a => a.AppointmentDateTime).ToList();
        }
    }
}
