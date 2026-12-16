using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ISIP324Kovalenko_WPF.Windows;

namespace ISIP324Kovalenko_WPF.Pagess
{
    public partial class GoodsPage : Page
    {
        public GoodsPage()
        {
            InitializeComponent();

            var types = Core.Context.ProductType.Select(t => t.ProductTypeName).OrderBy(t => t).ToList();
            types.Insert(0, "Все типы");
            cmbType.ItemsSource = types;

            var manufacturers = Core.Context.Manufacturer.Select(m => m.ManufacturerName).OrderBy(m => m).ToList();
            manufacturers.Insert(0, "Все производители");
            cmbManufacturer.ItemsSource = manufacturers;

            cmbType.SelectedIndex = 0;
            cmbManufacturer.SelectedIndex = 0;
            cmbRating.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            string search = txtSearch.Text.Trim().ToLower();
            var products = Core.Context.Product.Where(p => !p.IsFrozen);

            if (search != "")
                products = products.Where(p => p.ProductName.ToLower().Contains(search));

            if (cmbType.SelectedIndex > 0)
            {
                string type = cmbType.SelectedItem.ToString();
                products = products.Where(p => p.ProductType.ProductTypeName == type);
            }

            if (cmbManufacturer.SelectedIndex > 0)
            {
                string manufacturer = cmbManufacturer.SelectedItem.ToString();
                products = products.Where(p => p.Manufacturer.ManufacturerName == manufacturer);
            }

            if (cmbRating.SelectedIndex == 0)
                lstProducts.ItemsSource = products.OrderByDescending(p => p.Rating).ToList();
            else
                lstProducts.ItemsSource = products.OrderBy(p => p.Rating).ToList();

            if (lstProducts.Items.Count == 0)
                EmptyText.Visibility = Visibility.Visible;
            else
                EmptyText.Visibility = Visibility.Collapsed;
        }

        private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbRating.SelectedIndex != -1)
                LoadProducts();
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadProducts();
        }

        private void Product_Click(object sender, RoutedEventArgs e)
        {
            FrameworkElement element = sender as FrameworkElement;
            Product product = element.DataContext as Product;
            ProductWindow window = new ProductWindow(product);
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null)
            {
                MessageBox.Show("Войдите в аккаунт, чтобы добавить товар в корзину.");
                return;
            }

            Button button = sender as Button;
            Product product = button.DataContext as Product;
            MessageBox.Show(AddToCart(product));
        }

        private string AddToCart(Product product)
        {
            if (product.IsFrozen || product.StockQuantity <= 0)
                return "Товар недоступен.";

            int userId = Core.CurrentUser.Id;
            var item = Core.Context.CartItem.FirstOrDefault(c => c.UserId == userId && c.ProductId == product.Id);

            if (item == null)
            {
                Core.Context.CartItem.Add(new CartItem { UserId = userId, ProductId = product.Id, Quantity = 1 });
            }
            else
            {
                if (item.Quantity >= product.StockQuantity)
                    return "В корзине уже всё доступное количество товара.";

                item.Quantity++;
            }

            Core.Context.SaveChanges();
            return "Товар добавлен в корзину.";
        }

        private void Cart_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null)
            {
                MessageBox.Show("Войдите в аккаунт, чтобы открыть корзину.");
                return;
            }

            NavigationService.Navigate(new CartPage());
        }
    }
}
