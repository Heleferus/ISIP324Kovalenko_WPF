using ISIP324Kovalenko_WPF.LogicOfGame;
using System.Windows;
using System.Windows.Controls;

namespace ISIP324Kovalenko_WPF.Pages
{
    public partial class GameOverPage : Page
    {
        private readonly GameManager _gameManager;

        public GameOverPage() : this(new GameManager())
        {
        }

        public GameOverPage(GameManager gameManager)
        {
            InitializeComponent();
            _gameManager = gameManager;
            DataContext = _gameManager;
        }

        private void RestartGame_Click(object sender, RoutedEventArgs e)
        {
            _gameManager.StartGame();
            NavigationService.Navigate(new GamePage(_gameManager));
        }
    }
}
