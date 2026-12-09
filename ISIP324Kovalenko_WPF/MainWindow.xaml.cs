using ISIP324Kovalenko_WPF.LogicOfGame;
using ISIP324Kovalenko_WPF.Pages;
using System.Windows;

namespace ISIP324Kovalenko_WPF
{
    public partial class MainWindow : Window
    {
        private readonly GameManager _gameManager;

        public MainWindow()
        {
            InitializeComponent();
            _gameManager = new GameManager();
            MainFrame.Navigate(new StartPage(_gameManager));
        }
    }
}
