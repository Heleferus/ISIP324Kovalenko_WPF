using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ISIP324Kovalenko_WPF.Windows;

namespace ISIP324Kovalenko_WPF.Pagess
{
    public partial class CartPage : Page
    {
        private List<CartItem> items;

        public CartPage()
        {
            InitializeComponent();
        }

        private void Cart_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCart();
        }

        private void LoadCart()
        {
            User user = Core.CurrentUser;
            if (Core.CurrentRole != 1)
            {
                lstCart.ItemsSource = null;
                TotalText.Text = "";
                btnCheckout.IsEnabled = false;
                return;
            }

            items = Core.Context.CartItem.Where(c => c.UserId == user.Id).OrderBy(c => c.Id).ToList();
            lstCart.ItemsSource = items;
            TotalText.Text = "Итого: " + Core.CartTotal(items).ToString("N2") + " ₽";
            bool unavailable = items.Any(c => c.Product.IsFrozen || c.Quantity > c.Product.StockQuantity);
            btnCheckout.IsEnabled = items.Count > 0 && !unavailable;
            EmptyText.Visibility = Visibility.Collapsed;

            if (items.Count == 0)
                EmptyText.Visibility = Visibility.Visible;
            else if (unavailable)
                TotalText.Text = "Удалите недоступные товары или уменьшите количество.";
        }

        private CartItem GetItem(object sender)
        {
            Button button = sender as Button;
            return button.DataContext as CartItem;
        }

        private void Plus_Click(object sender, RoutedEventArgs e)
        {
            CartItem item = GetItem(sender);
            if (item.Product.IsFrozen || item.Quantity >= item.Product.StockQuantity)
            {
                MessageBox.Show("Больше добавить нельзя. Проверьте наличие товара.");
                return;
            }

            item.Quantity++;
            Core.Context.SaveChanges();
            LoadCart();
        }

        private void Minus_Click(object sender, RoutedEventArgs e)
        {
            CartItem item = GetItem(sender);
            if (item.Quantity > 1)
            {
                item.Quantity--;
                Core.Context.SaveChanges();
                LoadCart();
            }
        }

        private void RemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            CartItem item = GetItem(sender);
            Core.Context.CartItem.Remove(item);
            Core.Context.SaveChanges();
            LoadCart();
        }

        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            OrderWindow window = new OrderWindow(items);
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();

            foreach (var item in items)
            {
                Core.Context.Entry(item.Product).Reload();
                Core.Context.Entry(item).Reload();
            }
            LoadCart();
        }
    }
}
