using ISIP324Kovalenko_WPF.LogicOfGame;
using System.Windows;
using System.Windows.Controls;

namespace ISIP324Kovalenko_WPF.Pages
{
    public partial class StartPage : Page
    {
        private readonly GameManager _gameManager;

        public StartPage() : this(new GameManager())
        {
        }

        public StartPage(GameManager gameManager)
        {
            InitializeComponent();
            _gameManager = gameManager;
            DataContext = _gameManager;
        }

        private void StartGame_Click(object sender, RoutedEventArgs e)
        {
            _gameManager.StartGame();
            NavigationService.Navigate(new GamePage(_gameManager));
        }
    }
}
