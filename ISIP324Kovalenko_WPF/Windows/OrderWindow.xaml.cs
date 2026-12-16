using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Windows;

namespace ISIP324Kovalenko_WPF.Windows
{
    public partial class OrderWindow : Window
    {
        private List<CartItem> items;

        public OrderWindow(List<CartItem> cart)
        {
            InitializeComponent();
            items = cart;
            decimal total = items.Sum(c => c.Quantity * c.Product.FinalPrice);
            TotalText.Text = "К оплате: " + total.ToString("N2") + " ₽";

            DateTime today = DateTime.Today;
            PickupDate.DisplayDateStart = today;
            PickupDate.DisplayDateEnd = today.AddDays(7);
            PickupDate.SelectedDate = today;
            DateHint.Text = "С " + today.ToString("dd.MM.yyyy") + " по " + today.AddDays(7).ToString("dd.MM.yyyy");
            cmbPayment.ItemsSource = Core.Context.PaymentMethod.ToList();
        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var db = new pr13Entities())
                using (var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    string error = SaveOrder(db);
                    if (error != "")
                    {
                        ErrorText.Text = error;
                        ErrorText.Visibility = Visibility.Visible;
                        return;
                    }
                    transaction.Commit();
                }
            }
            catch (DbUpdateException)
            {
                MessageBox.Show("Заказ не сохранён. Вернитесь в корзину и проверьте товары.");
                return;
            }

            MessageBox.Show("Заказ оформлен. Посмотреть его можно в личном кабинете.");
            DialogResult = true;
        }

        private string SaveOrder(pr13Entities db)
        {
            User user = Core.CurrentUser;
            if (user == null || user.RoleId != 1)
                return "Войдите как клиент.";

            DateTime now = DateTime.Now;
            if (PickupDate.SelectedDate == null || PickupDate.SelectedDate < now.Date ||
                PickupDate.SelectedDate > now.Date.AddDays(7))
                return "Выберите дату получения в течение семи дней с сегодняшнего дня.";

            PaymentMethod payment = cmbPayment.SelectedItem as PaymentMethod;
            if (payment == null)
                return "Выберите способ оплаты.";

            var cart = db.CartItem.Where(c => c.UserId == user.Id).ToList();
            if (cart.Count == 0 || cart.Count != items.Count)
                return "Корзина изменилась. Вернитесь и проверьте товары.";

            Order order = new Order();
            order.UserId = user.Id;
            order.CreatedAt = now;
            order.PreferredPickupDate = PickupDate.SelectedDate.Value;
            order.PaymentMethodId = payment.Id;

            foreach (var item in cart)
            {
                Product product = item.Product;
                var oldItem = items.FirstOrDefault(c => c.Id == item.Id);
                if (oldItem == null || oldItem.ProductId != item.ProductId || oldItem.Quantity != item.Quantity ||
                    oldItem.Product.FinalPrice != product.FinalPrice)
                    return "Цена или состав корзины изменились. Вернитесь в корзину.";

                if (product.IsFrozen || item.Quantity > product.StockQuantity)
                    return "Недостаточно товара: " + product.ProductName + ". Вернитесь в корзину.";

                OrderProduct line = new OrderProduct();
                line.ProductId = product.Id;
                line.Quantity = item.Quantity;
                line.UnitPrice = product.Price;
                line.DiscountPercentAtOrder = product.DiscountPercent;
                order.OrderProduct.Add(line);

                order.TotalAmount += product.FinalPrice * item.Quantity;
                product.StockQuantity -= item.Quantity;
            }

            db.Order.Add(order);
            db.CartItem.RemoveRange(cart);
            db.SaveChanges();
            return "";
        }
    }
}
