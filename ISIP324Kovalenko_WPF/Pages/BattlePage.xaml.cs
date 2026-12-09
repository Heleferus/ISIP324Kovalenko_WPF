using ISIP324Kovalenko_WPF.LogicOfGame;
using System.Windows;
using System.Windows.Controls;

namespace ISIP324Kovalenko_WPF.Pages
{
    public partial class BattlePage : Page
    {
        public BattlePage()
        {
            InitializeComponent();
        }

        public BattlePage(GameManager gameManager) : this()
        {
            DataContext = gameManager;
        }

        private void Attack_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is GameManager manager)
            {
                manager.Attack();
            }
        }

        private void Defend_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is GameManager manager)
            {
                manager.Defend();
            }
        }
    }
}
