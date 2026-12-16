using System.Windows;

namespace ISIP324Kovalenko_WPF.Windows
{
    public partial class ProductWindow : Window
    {
        public ProductWindow(Product product)
        {
            InitializeComponent();
            DataContext = product;
        }
    }
}
