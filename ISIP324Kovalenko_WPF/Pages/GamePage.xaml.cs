using ISIP324Kovalenko_WPF.LogicOfGame;
using System.ComponentModel;
using System.Windows.Controls;

namespace ISIP324Kovalenko_WPF.Pages
{
    public partial class GamePage : Page
    {
        private readonly GameManager _gameManager;
        private GameRoomType _shownRoomType = GameRoomType.None;

        public GamePage() : this(new GameManager())
        {
        }

        public GamePage(GameManager gameManager)
        {
            InitializeComponent();
            _gameManager = gameManager;
            DataContext = _gameManager;
            _gameManager.PropertyChanged += GameManager_PropertyChanged;
            ShowCurrentRoom();
            Unloaded += GamePage_Unloaded;
        }

        private void GameManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(GameManager.RoomType))
            {
                ShowCurrentRoom();
            }
        }

        private void ShowCurrentRoom()
        {
            if (_shownRoomType == _gameManager.RoomType)
            {
                return;
            }

            _shownRoomType = _gameManager.RoomType;
            switch (_shownRoomType)
            {
                case GameRoomType.Battle:
                    RoomFrame.Navigate(new BattlePage(_gameManager));
                    break;
                case GameRoomType.Chest:
                    RoomFrame.Navigate(new ChestPage(_gameManager));
                    break;
                case GameRoomType.GameOver:
                    NavigationService.Navigate(new GameOverPage(_gameManager));
                    break;
            }
        }

        private void GamePage_Unloaded(object sender, System.Windows.RoutedEventArgs e)
        {
            _gameManager.PropertyChanged -= GameManager_PropertyChanged;
        }
    }
}
