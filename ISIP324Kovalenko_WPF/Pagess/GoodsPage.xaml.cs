using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Data.Entity;

namespace ISIP324Kovalenko_WPF.Pagess
{
    public partial class GoodsPage : Page
    {
        private System.Collections.Generic.List<Product> products;
        private bool isLoadingFilters;

        public GoodsPage()
        {
            InitializeComponent();
            Loaded += GoodsPage_Loaded;
        }

        private void GoodsPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            isLoadingFilters = true;
            products = Core.Context.Product
                .Include("ProductType")
                .Include("Manufacturer")
                .Where(product => !product.IsFrozen)
                .ToList();

            TypeFilter.ItemsSource = new[] { "Все типы" }.Concat(products.Where(product => product.ProductType != null).Select(product => product.ProductType.ProductTypeName).Distinct().OrderBy(name => name)).ToList();
            ManufacturerFilter.ItemsSource = new[] { "Все производители" }.Concat(products.Where(product => product.Manufacturer != null).Select(product => product.Manufacturer.ManufacturerName).Distinct().OrderBy(name => name)).ToList();
            TypeFilter.SelectedIndex = 0;
            ManufacturerFilter.SelectedIndex = 0;
            RatingSort.SelectedIndex = 0;
            isLoadingFilters = false;
            ApplyFilters();
        }

        private void Filters_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!isLoadingFilters)
                ApplyFilters();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (products == null)
                return;

            string search = SearchTextBox.Text.Trim();
            string selectedType = TypeFilter.SelectedItem as string;
            string selectedManufacturer = ManufacturerFilter.SelectedItem as string;
            ComboBoxItem sortOption = RatingSort.SelectedItem as ComboBoxItem;

            var filtered = products.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search))
                filtered = filtered.Where(product => product.ProductName != null && product.ProductName.IndexOf(search, System.StringComparison.CurrentCultureIgnoreCase) >= 0);
            if (!string.IsNullOrWhiteSpace(selectedType) && selectedType != "Все типы")
                filtered = filtered.Where(product => product.ProductType != null && product.ProductType.ProductTypeName == selectedType);
            if (!string.IsNullOrWhiteSpace(selectedManufacturer) && selectedManufacturer != "Все производители")
                filtered = filtered.Where(product => product.Manufacturer != null && product.Manufacturer.ManufacturerName == selectedManufacturer);
            filtered = sortOption != null && (string)sortOption.Tag == "asc" ? filtered.OrderBy(product => product.Rating) : filtered.OrderByDescending(product => product.Rating);

            var result = filtered.ToList();
            ProductsList.ItemsSource = result;
            EmptyText.Visibility = result.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null)
            {
                MessageBox.Show("Войдите в аккаунт, чтобы добавить товар в корзину.", "Требуется вход", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            Button button = sender as Button;
            Product product = button == null ? null : button.Tag as Product;
            if (product == null)
                return;

            if (product.IsFrozen || product.StockQuantity <= 0)
            {
                MessageBox.Show("Этот товар сейчас недоступен.", "Товар недоступен", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            CartItem cartItem = Core.Context.CartItem.FirstOrDefault(item => item.UserId == Core.CurrentUser.Id && item.ProductId == product.Id);
            if (cartItem != null && cartItem.Quantity >= product.StockQuantity)
            {
                MessageBox.Show("В корзине уже указано максимальное доступное количество товара.", "Недостаточно товара", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (cartItem == null)
                Core.Context.CartItem.Add(new CartItem { UserId = Core.CurrentUser.Id, ProductId = product.Id, Quantity = 1 });
            else
                cartItem.Quantity++;

            Core.Context.SaveChanges();
            MessageBox.Show("Товар добавлен в корзину.", "Корзина", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ProductCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is Button)
                return;

            Border card = sender as Border;
            Product product = card == null ? null : card.Tag as Product;
            if (product != null)
            {
                ProductDetailsWindow detailsWindow = new ProductDetailsWindow(product) { Owner = Window.GetWindow(this) };
                detailsWindow.ShowDialog();
            }
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null)
            {
                MessageBox.Show("Войдите в аккаунт, чтобы открыть корзину.", "Требуется вход", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            NavigationService.Navigate(new CartPage());
        }
    }

    public class DiscountHighlightConverter : IValueConverter
    {
        public object Convert(object value, System.Type targetType, object parameter, CultureInfo culture)
        {
            decimal discount = value is decimal ? (decimal)value : 0m;
            return discount > 15m ? new SolidColorBrush(Color.FromRgb(255, 242, 214)) : Brushes.White;
        }

        public object ConvertBack(object value, System.Type targetType, object parameter, CultureInfo culture)
        {
            throw new System.NotSupportedException();
        }
    }

    public class ProductDetailsWindow : Window
    {
        public ProductDetailsWindow(Product product)
        {
            Title = "Информация о товаре";
            Width = 700;
            Height = 600;
            MinWidth = 520;
            MinHeight = 420;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = Brushes.White;

            StackPanel content = new StackPanel { Margin = new Thickness(24) };
            content.Children.Add(new TextBlock { Text = product.ProductName, FontSize = 25, FontWeight = FontWeights.Bold, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 14) });
            content.Children.Add(CreateLine("Тип товара", product.ProductType == null ? "Не указан" : product.ProductType.ProductTypeName));
            content.Children.Add(CreateLine("Производитель", product.Manufacturer == null ? "Не указан" : product.Manufacturer.ManufacturerName));
            content.Children.Add(CreateLine("Цена", product.Price.ToString("N2") + " ₽"));
            content.Children.Add(CreateLine("Скидка", product.DiscountPercent > 0 ? product.DiscountPercent.ToString("0") + "%" : "Нет"));
            content.Children.Add(CreateLine("Оценка", product.Rating.ToString("0.0") + " ★"));
            content.Children.Add(CreateLine("Остаток", product.StockQuantity.ToString() + " шт."));
            content.Children.Add(new TextBlock { Text = "Описание", FontSize = 18, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 16, 0, 4) });
            content.Children.Add(new TextBlock { Text = string.IsNullOrWhiteSpace(product.Description) ? "Описание отсутствует." : product.Description, TextWrapping = TextWrapping.Wrap });
            Button closeButton = new Button { Content = "Закрыть", Width = 100, Padding = new Thickness(10, 6, 10, 6), Margin = new Thickness(0, 16, 0, 0), IsCancel = true, HorizontalAlignment = HorizontalAlignment.Right };
            content.Children.Add(closeButton);
            Content = new ScrollViewer { Content = content, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        }

        private static TextBlock CreateLine(string label, string value)
        {
            return new TextBlock { Text = label + ": " + value, Margin = new Thickness(0, 3, 0, 0), TextWrapping = TextWrapping.Wrap };
        }
    }
}
