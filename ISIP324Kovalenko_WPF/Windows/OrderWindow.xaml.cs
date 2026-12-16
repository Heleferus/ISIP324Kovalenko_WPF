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
            TotalText.Text = "К оплате: " + Core.CartTotal(items).ToString("N2") + " ₽";

            DateTime today = DateTime.Today;
            DateTime lastDay = today.AddDays(7);
            PickupDate.DisplayDateStart = today;
            PickupDate.DisplayDateEnd = lastDay;
            PickupDate.SelectedDate = today;
            DateHint.Text = "С " + today.ToString("dd.MM.yyyy") + " по " + lastDay.ToString("dd.MM.yyyy");
            cmbPayment.ItemsSource = Core.Context.PaymentMethod.ToList();
        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            string error = PlaceOrder();
            if (error != "")
            {
                ErrorText.Text = error;
                ErrorText.Visibility = Visibility.Visible;
                return;
            }

            MessageBox.Show("Заказ оформлен. Посмотреть его можно в личном кабинете.");
            DialogResult = true;
        }

        private string PlaceOrder()
        {
            // Заказ, остатки и корзина должны измениться вместе.
            try
            {
                using (var db = new pr13Entities())
                using (var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    string error = SaveOrder(db);
                    if (error != "")
                        return error;

                    transaction.Commit();
                    return "";
                }
            }
            catch (DbUpdateException)
            {
                return "Заказ не сохранён. Вернитесь в корзину и проверьте товары.";
            }
        }

        private string SaveOrder(pr13Entities db)
        {
            User user = Core.CurrentUser;
            if (Core.CurrentRole != 1)
                return "Войдите как клиент.";

            DateTime now = DateTime.Now;
            if (PickupDate.SelectedDate == null || PickupDate.SelectedDate < now.Date ||
                PickupDate.SelectedDate > now.Date.AddDays(7))
                return "Выберите дату с сегодняшнего дня до седьмого дня включительно.";

            PaymentMethod payment = cmbPayment.SelectedItem as PaymentMethod;
            if (payment == null)
                return "Выберите способ оплаты.";

            // Сначала проверяем всю корзину, затем списываем товары.
            var cart = db.CartItem.Where(c => c.UserId == user.Id).ToList();
            string error = CheckCart(cart);
            if (error != "")
                return error;

            Order order = new Order();
            order.UserId = user.Id;
            order.CreatedAt = now;
            order.PreferredPickupDate = PickupDate.SelectedDate.Value;
            order.PaymentMethodId = payment.Id;
            order.TotalAmount = Core.CartTotal(cart);

            foreach (var item in cart)
            {
                OrderProduct line = new OrderProduct();
                line.ProductId = item.ProductId;
                line.Quantity = item.Quantity;
                line.UnitPrice = item.Product.Price;
                line.DiscountPercentAtOrder = item.Product.DiscountPercent;
                order.OrderProduct.Add(line);
                item.Product.StockQuantity -= item.Quantity;
            }

            db.Order.Add(order);
            db.CartItem.RemoveRange(cart);
            db.SaveChanges();
            return "";
        }

        private string CheckCart(List<CartItem> cart)
        {
            if (cart.Count == 0 || cart.Count != items.Count)
                return "Корзина изменилась. Вернитесь и проверьте товары.";

            foreach (var item in cart)
            {
                Product product = item.Product;
                var oldItem = items.FirstOrDefault(c => c.Id == item.Id);

                if (oldItem == null || oldItem.ProductId != item.ProductId || oldItem.Quantity != item.Quantity)
                    return "Состав корзины изменился. Вернитесь в корзину.";

                if (oldItem.Product.FinalPrice != product.FinalPrice)
                    return "Цена товара изменилась. Вернитесь в корзину.";

                if (product.IsFrozen || item.Quantity > product.StockQuantity)
                    return "Товар недоступен в нужном количестве: " + product.ProductName + ".";
            }

            return "";
        }
    }
}
