using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ISIP324Kovalenko_WPF.Pagess
{
    public partial class ManagerPage : Page
    {
        public ManagerPage()
        {
            InitializeComponent();
        }

        private void Tabs_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (e.OriginalSource == tabs)
                MessageText.Text = "";
        }

        private void ManagerPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentRole != 3)
            {
                NavigationService.Navigate(new StartPage());
                return;
            }

            MessageText.Text = "";
            if (cmbStatus.SelectedIndex < 0)
                cmbStatus.SelectedIndex = 1;
            else
                LoadAppointments();

            slotDate.DisplayDateStart = DateTime.Today;
            slotDate.SelectedDate = DateTime.Today;
            cmbMaster.ItemsSource = Core.Context.User.Where(u => u.RoleId == 2 && !u.IsFrozen).OrderBy(u => u.LastName).ToList();
            cmbMaster.SelectedIndex = 0;
            LoadOrders();
            LoadManufacturers();
            LoadTypes();
            LoadServices();
            LoadProducts();
        }

        private bool SaveChanges(string message)
        {
            try
            {
                Core.Context.SaveChanges();
                MessageText.Text = message;
                return true;
            }
            catch (DbUpdateException)
            {
                UndoChanges();
                MessageText.Text = "Данные изменились или не удалось сохранить. Проверьте список.";
                return false;
            }
        }

        private void UndoChanges()
        {
            foreach (var entry in Core.Context.ChangeTracker.Entries().ToList())
            {
                if (entry.State == EntityState.Added)
                    entry.State = EntityState.Detached;
                else if (entry.State == EntityState.Modified)
                    entry.Reload();
            }
        }

        private void LoadAppointments()
        {
            int status = cmbStatus.SelectedIndex;
            if (status == 0)
                lstAppointments.ItemsSource = Core.FreeSlots();
            else
                lstAppointments.ItemsSource = Core.Context.Appointment.Where(a => a.Status == status)
                    .OrderBy(a => a.AppointmentDateTime).ToList();

            movePanel.Visibility = Visibility.Collapsed;
            if (status == 1)
                movePanel.Visibility = Visibility.Visible;
        }

        private void Status_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (Core.CurrentRole == 3)
                LoadAppointments();
        }

        private void Book_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentRole == 3)
                NavigationService.Navigate(new ReservationPage());
        }

        private void Master_Changed(object sender, SelectionChangedEventArgs e)
        {
            LoadMasterServices();
        }

        private void LoadMasterServices()
        {
            User master = cmbMaster.SelectedItem as User;
            cmbService.ItemsSource = null;
            if (master == null) return;

            cmbService.ItemsSource = Core.Context.MasterService.Where(m => m.MasterId == master.Id)
                .Select(m => m.ServiceType).OrderBy(s => s.ServiceName).ToList();
            cmbService.SelectedIndex = 0;
        }

        private void AddSlot_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentRole != 3) return;
            User master = cmbMaster.SelectedItem as User;
            ServiceType service = cmbService.SelectedItem as ServiceType;
            DateTime time;
            if (master == null || service == null || slotDate.SelectedDate == null ||
                !DateTime.TryParseExact(txtTime.Text.Trim(), "H:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out time))
            {
                MessageText.Text = "Выберите мастера, услугу, дату и укажите время в формате 10:30.";
                return;
            }

            DateTime start = slotDate.SelectedDate.Value.Date + time.TimeOfDay;
            if (start <= DateTime.Now || start.Date == DateTime.MaxValue.Date)
            {
                MessageText.Text = "Выберите корректную дату и время в будущем.";
                return;
            }
            if (TimeIsBusy(master.Id, start, service.DurationMinutes))
            {
                MessageText.Text = "У мастера уже есть запись или свободное время на этот период.";
                return;
            }

            AddFreeTime(master.Id, service, start);
            if (!SaveChanges("Свободное время добавлено.")) return;

            if (cmbStatus.SelectedIndex == 0)
                LoadAppointments();
            else
                cmbStatus.SelectedIndex = 0;
        }

        private bool TimeIsBusy(int masterId, DateTime start, int duration)
        {
            DateTime end = start.AddMinutes(duration);
            var schedule = Core.Context.Appointment
                .Where(a => a.MasterId == masterId && a.Status != 3 && a.AppointmentDateTime < end)
                .ToList();

            foreach (var row in schedule)
            {
                DateTime rowEnd = row.AppointmentDateTime.AddMinutes(row.ServiceType.DurationMinutes);
                if (rowEnd > start)
                    return true;
            }
            return false;
        }

        private void AddFreeTime(int masterId, ServiceType service, DateTime time)
        {
            var slot = Core.Context.Appointment.Create();
            slot.MasterId = masterId;
            slot.ServiceTypeId = service.Id;
            slot.AppointmentDateTime = time;
            slot.ServicePriceAtBooking = service.Price;
            Core.Context.Appointment.Add(slot);
        }

        private void Appointment_Changed(object sender, SelectionChangedEventArgs e)
        {
            cmbSlot.ItemsSource = null;
            Appointment row = lstAppointments.SelectedItem as Appointment;
            if (row == null || row.Status != 1) return;

            cmbSlot.ItemsSource = Core.FreeSlots(row.MasterId, row.ServiceTypeId);
        }

        private void Move_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentRole != 3) return;
            Appointment row = lstAppointments.SelectedItem as Appointment;
            Appointment slot = cmbSlot.SelectedItem as Appointment;
            if (row == null || row.Status != 1 || slot == null || slot.Status != 0 ||
                slot.AppointmentDateTime <= DateTime.Now)
            {
                MessageText.Text = "Выберите запись и новое свободное время для этой услуги и мастера.";
                return;
            }

            string question = "Перенести запись на " + slot.AppointmentDateTime.ToString("dd.MM.yyyy HH:mm") + "?";
            if (MessageBox.Show(question, "Перенос", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                MoveAppointment(row, slot);
        }

        private void MoveAppointment(Appointment row, Appointment slot)
        {

            DateTime oldTime = row.AppointmentDateTime;
            row.AppointmentDateTime = slot.AppointmentDateTime;
            slot.AppointmentDateTime = oldTime;
            SaveChanges("Запись перенесена.");
            LoadAppointments();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentRole != 3) return;
            Appointment row = lstAppointments.SelectedItem as Appointment;
            if (row == null || row.Status != 1)
            {
                MessageText.Text = "Выберите запланированную запись.";
                return;
            }

            if (MessageBox.Show("Отменить запись на " + row.AppointmentDateTime.ToString("dd.MM.yyyy HH:mm") + "?",
                "Отмена записи", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                CancelAppointment(row);
        }

        private void CancelAppointment(Appointment row)
        {
            row.Status = 3;
            if (row.AppointmentDateTime > DateTime.Now)
            {
                AddFreeTime(row.MasterId, row.ServiceType, row.AppointmentDateTime);
            }
            SaveChanges("Запись отменена.");
            LoadAppointments();
        }

       
        private void LoadOrders()
        {
            var orders = Core.Context.Order.OrderBy(o => o.PreferredPickupDate);
            if (chkAll.IsChecked == true)
                lstOrders.ItemsSource = orders.ToList();
            else
                lstOrders.ItemsSource = orders.Where(o => !o.IsClosed).ToList();
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentRole == 3)
                LoadOrders();
        }

        private void Issue_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentRole != 3) return;
            Order order = lstOrders.SelectedItem as Order;
            if (order == null || order.IsClosed)
            {
                MessageText.Text = "Выберите заказ, который ещё не выдан.";
                return;
            }

            string question = "Подтвердить выдачу заказа №" + order.Id + "?";
            if (MessageBox.Show(question, "Выдача заказа", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                IssueOrder(order);
        }

        private void IssueOrder(Order order)
        {
            order.IsClosed = true;
            SaveChanges("Заказ выдан.");
            LoadOrders();
        }
        private bool ReadNumber(string text, out decimal value)
        {

            text = text.Trim().Replace(',', '.');
            if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value))
                return false;

            return value >= 0 && value < 10000000000000000m && Math.Round(value, 2) == value;
        }

        private void LoadProducts()
        {
            lstProducts.ItemsSource = Core.Context.Product.OrderBy(p => p.ProductName).ToList();
            ClearProduct();
        }

        private void NewProduct_Click(object sender, RoutedEventArgs e)
        {
            ClearProduct();
            txtProductName.Focus();
        }

        private void ClearProduct()
        {
            lstProducts.SelectedIndex = -1;
            ShowProduct(new Product());
            txtProductPrice.Clear();
        }

        private void Product_Changed(object sender, SelectionChangedEventArgs e)
        {
            Product product = lstProducts.SelectedItem as Product;
            if (product != null)
                ShowProduct(product);
        }

        private void ShowProduct(Product product)
        {
            txtProductName.Text = product.ProductName;
            txtProductPrice.Text = product.Price.ToString();
            txtDiscount.Text = product.DiscountPercent.ToString();
            txtStock.Text = product.StockQuantity.ToString();
            txtRating.Text = product.Rating.ToString();
            txtImage.Text = product.ImagePath;
            txtProductDescription.Text = product.Description;
            cmbType.SelectedValue = product.ProductTypeId;
            cmbManufacturer.SelectedValue = product.ManufacturerId;

            btnFreeze.IsEnabled = product.Id != 0;
            btnFreeze.Content = "Заморозить";
            if (product.IsFrozen)
                btnFreeze.Content = "Разморозить";
        }

        private void SaveProduct_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentRole != 3) return;
            ProductType type = cmbType.SelectedItem as ProductType;
            Manufacturer manufacturer = cmbManufacturer.SelectedItem as Manufacturer;
            decimal price, discount, rating;
            int stock;
            if (txtProductName.Text.Trim() == "" || type == null || manufacturer == null)
            {
                MessageText.Text = "Укажите название, тип товара и производителя.";
                return;
            }

            if (!ReadNumber(txtProductPrice.Text, out price) || !int.TryParse(txtStock.Text, out stock) || stock < 0)
            {
                MessageText.Text = "Проверьте цену и остаток. Количество должно быть целым и неотрицательным.";
                return;
            }

            if (!ReadNumber(txtDiscount.Text, out discount) || discount > 100 ||
                !ReadNumber(txtRating.Text, out rating) || rating > 5)
            {
                MessageText.Text = "Скидка должна быть от 0 до 100%, оценка от 0 до 5. Допустимо два знака после запятой.";
                return;
            }

            Product product = lstProducts.SelectedItem as Product;
            if (product == null)
            {
                product = Core.Context.Product.Create();
                Core.Context.Product.Add(product);
            }

            product.ProductName = txtProductName.Text.Trim();
            product.Price = price;
            product.DiscountPercent = discount;
            product.Rating = rating;
            product.StockQuantity = stock;
            product.ProductTypeId = type.Id;
            product.ManufacturerId = manufacturer.Id;
            product.ImagePath = txtImage.Text.Trim();
            product.Description = txtProductDescription.Text.Trim();

            if (SaveChanges("Товар сохранён."))
                LoadProducts();
        }

        private void Freeze_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentRole != 3) return;
            Product product = lstProducts.SelectedItem as Product;
            if (product == null) return;

            product.IsFrozen = !product.IsFrozen;
            SaveChanges("Статус товара изменён.");
            LoadProducts();
        }

        private void UpdateComboBox(ListBox list, ComboBox combo)
        {
            object selected = combo.SelectedValue;
            list.SelectedIndex = -1;
            combo.ItemsSource = list.ItemsSource;
            combo.SelectedValue = selected;
        }

        private bool ValidName(string name, bool exists)
        {
            if (name == "")
                MessageText.Text = "Введите название.";
            else if (exists)
                MessageText.Text = "Такое название уже есть.";
            else
                return true;

            return false;
        }

        private void LoadManufacturers()
        {
            lstManufacturers.ItemsSource = Core.Context.Manufacturer.OrderBy(x => x.ManufacturerName).ToList();
            UpdateComboBox(lstManufacturers, cmbManufacturer);
            txtManufacturerName.Clear();
        }

        private void NewManufacturer_Click(object sender, RoutedEventArgs e)
        {
            lstManufacturers.SelectedIndex = -1;
            txtManufacturerName.Clear();
            txtManufacturerName.Focus();
        }

        private void Manufacturer_Changed(object sender, SelectionChangedEventArgs e)
        {
            Manufacturer item = lstManufacturers.SelectedItem as Manufacturer;
            if (item != null)
                txtManufacturerName.Text = item.ManufacturerName;
        }

        private void SaveManufacturer_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentRole != 3) return;
            Manufacturer item = lstManufacturers.SelectedItem as Manufacturer;
            if (item == null)
                item = Core.Context.Manufacturer.Create();

            string name = txtManufacturerName.Text.Trim();
            bool exists = Core.Context.Manufacturer.Any(m => m.ManufacturerName == name && m.Id != item.Id);
            if (!ValidName(name, exists)) return;

            item.ManufacturerName = name;
            if (item.Id == 0)
                Core.Context.Manufacturer.Add(item);

            if (SaveChanges("Производитель сохранён."))
                LoadManufacturers();
        }

        private void LoadTypes()
        {
            lstTypes.ItemsSource = Core.Context.ProductType.OrderBy(t => t.ProductTypeName).ToList();
            UpdateComboBox(lstTypes, cmbType);
            txtTypeName.Clear();
        }

        private void NewType_Click(object sender, RoutedEventArgs e)
        {
            lstTypes.SelectedIndex = -1;
            txtTypeName.Clear();
            txtTypeName.Focus();
        }

        private void Type_Changed(object sender, SelectionChangedEventArgs e)
        {
            ProductType item = lstTypes.SelectedItem as ProductType;
            if (item != null)
                txtTypeName.Text = item.ProductTypeName;
        }

        private void SaveType_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentRole != 3) return;
            ProductType item = lstTypes.SelectedItem as ProductType;
            if (item == null)
                item = Core.Context.ProductType.Create();

            string name = txtTypeName.Text.Trim();
            bool exists = Core.Context.ProductType.Any(t => t.ProductTypeName == name && t.Id != item.Id);
            if (!ValidName(name, exists)) return;

            item.ProductTypeName = name;
            if (item.Id == 0)
                Core.Context.ProductType.Add(item);

            if (SaveChanges("Тип товара сохранён."))
                LoadTypes();
        }

  
        private void LoadServices()
        {
            lstServices.ItemsSource = Core.Context.ServiceType.OrderBy(s => s.ServiceName).ToList();
            ClearService();
            LoadMasterServices();
        }

        private void NewService_Click(object sender, RoutedEventArgs e)
        {
            ClearService();
            txtServiceName.Focus();
        }

        private void ClearService()
        {
            lstServices.SelectedIndex = -1;
            txtServiceName.Clear();
            txtServicePrice.Clear();
            txtDuration.Clear();
            txtServiceDescription.Clear();
        }

        private void Service_Changed(object sender, SelectionChangedEventArgs e)
        {
            ServiceType item = lstServices.SelectedItem as ServiceType;
            if (item == null) return;
            txtServiceName.Text = item.ServiceName;
            txtServicePrice.Text = item.Price.ToString();
            txtDuration.Text = item.DurationMinutes.ToString();
            txtServiceDescription.Text = item.Description;
        }

        private bool HasTimeConflict(int serviceId, int duration)
        {
            DateTime now = DateTime.Now;
            var schedule = Core.Context.Appointment
                .Where(a => a.Status == 1 || (a.Status == 0 && a.AppointmentDateTime >= now))
                .OrderBy(a => a.MasterId).ThenBy(a => a.AppointmentDateTime).ToList();

            for (int i = 0; i < schedule.Count - 1; i++)
            {
                Appointment current = schedule[i];
                Appointment next = schedule[i + 1];

                if (current.ServiceTypeId != serviceId || current.MasterId != next.MasterId)
                    continue;

                TimeSpan gap = next.AppointmentDateTime - current.AppointmentDateTime;
                if (next.AppointmentDateTime >= now && duration > gap.TotalMinutes)
                    return true;
            }
            return false;
        }

        private void UpdateFreePrices(ServiceType service)
        {
            var slots = Core.Context.Appointment.Where(a => a.ServiceTypeId == service.Id && a.Status == 0).ToList();
            foreach (var slot in slots)
                slot.ServicePriceAtBooking = service.Price;
        }

        private void SaveService_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentRole != 3) return;
            ServiceType item = lstServices.SelectedItem as ServiceType;
            string name = txtServiceName.Text.Trim();
            if (item == null)
                item = Core.Context.ServiceType.Create();

            bool exists = Core.Context.ServiceType.Any(s => s.ServiceName == name && s.Id != item.Id);
            if (!ValidName(name, exists)) return;

            decimal price;
            int duration;
            if (!ReadNumber(txtServicePrice.Text, out price) || !int.TryParse(txtDuration.Text, out duration) ||
                duration <= 0 || duration > 1440)
            {
                MessageText.Text = "Проверьте цену и длительность услуги (от 1 до 1440 минут).";
                return;
            }

            if (item.Id != 0 && duration > item.DurationMinutes && HasTimeConflict(item.Id, duration))
            {
                MessageText.Text = "Услуга пересечётся со следующей записью мастера. Измените длительность или расписание.";
                return;
            }

            item.ServiceName = name;
            item.Price = price;
            item.DurationMinutes = duration;
            item.Description = txtServiceDescription.Text.Trim();

            if (item.Id == 0)
                Core.Context.ServiceType.Add(item);
            else
                UpdateFreePrices(item);

            if (SaveChanges("Изменения сохранены."))
            {
                LoadServices();
                LoadAppointments();
            }
        }
    }
}
