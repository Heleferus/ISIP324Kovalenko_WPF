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
            if (user == null || user.RoleId != 1)
            {
                lstCart.ItemsSource = null;
                TotalText.Text = "";
                btnCheckout.IsEnabled = false;
                return;
            }

            items = Core.Context.CartItem.Where(c => c.UserId == user.Id).OrderBy(c => c.Id).ToList();
            lstCart.ItemsSource = items;
            decimal total = 0;
            btnCheckout.IsEnabled = items.Count > 0;
            EmptyText.Visibility = Visibility.Collapsed;

            foreach (var item in items)
            {
                total += item.Product.FinalPrice * item.Quantity;
                if (item.Product.IsFrozen || item.Quantity > item.Product.StockQuantity)
                    btnCheckout.IsEnabled = false;
            }

            TotalText.Text = "Итого: " + total.ToString("N2") + " ₽";
            if (items.Count == 0)
                EmptyText.Visibility = Visibility.Visible;
            else if (!btnCheckout.IsEnabled)
                TotalText.Text = "Удалите недоступные товары или уменьшите количество.";
        }

        private void Plus_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            CartItem item = button.DataContext as CartItem;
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
            Button button = sender as Button;
            CartItem item = button.DataContext as CartItem;
            if (item.Quantity > 1)
            {
                item.Quantity--;
                Core.Context.SaveChanges();
                LoadCart();
            }
        }

        private void RemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            CartItem item = button.DataContext as CartItem;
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
