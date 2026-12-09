using ISIP324Kovalenko_WPF.LogicOfGame;
using System.Windows;
using System.Windows.Controls;

namespace ISIP324Kovalenko_WPF.Pages
{
    public partial class ChestPage : Page
    {
        public ChestPage()
        {
            InitializeComponent();
        }

        public ChestPage(GameManager gameManager) : this()
        {
            DataContext = gameManager;
        }

        private void Take_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is GameManager manager)
            {
                manager.TakeFoundItem();
            }
        }

        private void Skip_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is GameManager manager)
            {
                manager.SkipFoundItem();
            }
        }
    }
}
