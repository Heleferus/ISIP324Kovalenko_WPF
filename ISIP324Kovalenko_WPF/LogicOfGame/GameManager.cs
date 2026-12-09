using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using ISIP324Kovalenko_WPF.Models;

namespace ISIP324Kovalenko_WPF.LogicOfGame
{
    public enum GameRoomType
    {
        None,
        Battle,
        Chest,
        GameOver
    }

    public class GameManager : ObservableObject
    {
        private Player _player;
        private Enemy _selectedEnemy;
        private Item _foundItem;
        private Item _currentItem;
        private int _floor;
        private GameRoomType _roomType;

        public GameManager()
        {
            Enemies = new ObservableCollection<Enemy>();
            Logs = new ObservableCollection<string>();
            SetPlayer(new Player());
        }

        public Player Player => _player;
        public ObservableCollection<Enemy> Enemies { get; }
        public ObservableCollection<string> Logs { get; }

        public Enemy SelectedEnemy
        {
            get => _selectedEnemy;
            set
            {
                if (_selectedEnemy != value)
                {
                    _selectedEnemy = value;
                    OnPropertyChanged();
                }
            }
        }

        public Item FoundItem
        {
            get => _foundItem;
            private set
            {
                if (_foundItem != value)
                {
                    _foundItem = value;
                    OnPropertyChanged();
                }
            }
        }

        public Item CurrentItem
        {
            get => _currentItem;
            private set
            {
                if (_currentItem != value)
                {
                    _currentItem = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Floor
        {
            get => _floor;
            private set
            {
                if (_floor != value)
                {
                    _floor = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FloorText));
                }
            }
        }

        public string FloorText => $"Этаж: {Floor}";
        public string PlayerWeaponText => Player.Weapon == null ? "Оружие: нет"  : $"Оружие: {Player.Weapon.Name} ({Player.Weapon.StatDescription})";
        public string PlayerArmorText => Player.Equipment == null ? "Доспех: нет" : $"Доспех: {Player.Equipment.Name} ({Player.Equipment.StatDescription})";

        public GameRoomType RoomType
        {
            get => _roomType;
            private set
            {
                if (_roomType != value)
                {
                    _roomType = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsGameOver));
                }
            }
        }

        public bool IsGameOver => RoomType == GameRoomType.GameOver;

        public void StartGame()
        {
            var player = new Player
            {
                Weapon = new Weapon(10, 0.1m, "Обычный меч"),
                Equipment = new Equipment(5, "Обычная броня")
            };
            SetPlayer(player);
            Enemies.Clear();
            Logs.Clear();
            FoundItem = null;
            CurrentItem = null;
            SelectedEnemy = null;
            Floor = 1;
            RoomType = GameRoomType.None;
            AddLog("Игра началась.");
            GenerateRoom();
        }

        public void Attack()
        {
            if (RoomType != GameRoomType.Battle || IsGameOver)
            {
                return;
            }

            if (Player.IsFrozen)
            {
                Player.IsFrozen = false;
                AddLog("Игрок заморожен и пропускает ход.");
                ResolveEnemyAttacks();
                return;
            }

            if (SelectedEnemy == null || !Enemies.Contains(SelectedEnemy))
            {
                SelectedEnemy = Enemies.FirstOrDefault();
            }

            if (SelectedEnemy == null)
            {
                FinishRoom();
                return;
            }

            Enemy target = SelectedEnemy;
            int damage = Player.CalculateDamage(out bool isCritical);
            if (isCritical)
            {
                AddLog("Игрок наносит критический удар! Урон увеличен вдвое.");
            }

            AddLog(target.TakeDamage(damage));
            if (target.Health == 0)
            {
                Enemies.Remove(target);
                SelectedEnemy = Enemies.FirstOrDefault();
            }

            ResolveEnemyAttacks();
        }

        public void Defend()
        {
            if (RoomType != GameRoomType.Battle || IsGameOver)
            {
                return;
            }

            if (Player.IsFrozen)
            {
                Player.IsFrozen = false;
                AddLog("Игрок заморожен и пропускает ход.");
            }
            else
            {
                Player.IsDefending = true;
                AddLog("Игрок приготовился защищаться.");
            }

            ResolveEnemyAttacks();
        }

        public void TakeFoundItem()
        {
            if (RoomType != GameRoomType.Chest || FoundItem == null)
            {
                return;
            }

            if (FoundItem is Weapon weapon)
            {
                Player.Weapon = weapon;
                AddLog($"Взято оружие: {weapon.Name}.");
            }
            else if (FoundItem is Equipment equipment)
            {
                Player.Equipment = equipment;
                AddLog($"Надет доспех: {equipment.Name}.");
            }

            FoundItem = null;
            CurrentItem = null;
            FinishRoom();
        }

        public void SkipFoundItem()
        {
            if (RoomType != GameRoomType.Chest || FoundItem == null)
            {
                return;
            }

            AddLog($"Предмет оставлен в сундуке: {FoundItem.Name}.");
            FoundItem = null;
            CurrentItem = null;
            FinishRoom();
        }

        private void GenerateRoom()
        {
            while (true)
            {
                Enemies.Clear();
                SelectedEnemy = null;
                FoundItem = null;
                CurrentItem = null;

                if (Floor % 10 == 0)
                {
                    RoomType = GameRoomType.Battle;
                    Enemies.Add(EnemyFabric.CreateBoss());
                    SelectedEnemy = Enemies[0];
                    AddLog($"Этаж {Floor}: появился босс {SelectedEnemy.Name}.");
                    return;
                }

                if (RandomHelper.rnd.Next(0, 2) == 0)
                {
                    if (GenerateChest())
                    {
                        Floor++;
                        continue;
                    }

                    return;
                }

                RoomType = GameRoomType.Battle;
                int enemyCount = RandomHelper.rnd.Next(1, 4);
                for (int i = 0; i < enemyCount; i++)
                {
                    Enemies.Add(EnemyFabric.CreateEnemy());
                }

                SelectedEnemy = Enemies.FirstOrDefault();
                AddLog($"Этаж {Floor}: появилось врагов: {Enemies.Count}.");
                return;
            }
        }

        private bool GenerateChest()
        {
            int itemType = RandomHelper.rnd.Next(0, 3);
            if (itemType == 0)
            {
                Player.Heal();
                AddLog("В сундуке найдено лечебное зелье. Здоровье полностью восстановлено.");
                return true;
            }

            FoundItem = itemType == 1  ? (Item)ItemFactory.GetRandomWeapon() : ItemFactory.GetRandomEquipment();
            CurrentItem = FoundItem is Weapon ? (Item)Player.Weapon : Player.Equipment;
            RoomType = GameRoomType.Chest;
            AddLog($"Найден сундук с предметом: {FoundItem.Name}. Выберите, взять его или оставить.");
            return false;
        }

        private void ResolveEnemyAttacks()
        {
            foreach (Enemy enemy in Enemies.ToArray())
            {
                if (Player.Health == 0)
                {
                    break;
                }

                AddLog(enemy.Attack(Player));
            }

            if (Player.Health == 0)
            {
                RoomType = GameRoomType.GameOver;
                AddLog("Игра окончена.");
            }
            else if (Enemies.Count == 0)
            {
                FinishRoom();
            }
        }

        private void FinishRoom()
        {
            if (Player.Health == 0)
            {
                RoomType = GameRoomType.GameOver;
                AddLog("Игра окончена.");
                return;
            }

            Floor++;
            GenerateRoom();
        }

        private void SetPlayer(Player player)
        {
            if (_player != null)
            {
                _player.PropertyChanged -= Player_PropertyChanged;
            }

            _player = player;
            _player.PropertyChanged += Player_PropertyChanged;
            OnPropertyChanged(nameof(Player));
            OnPropertyChanged(nameof(PlayerWeaponText));
            OnPropertyChanged(nameof(PlayerArmorText));
        }

        private void Player_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Player.Weapon))
            {
                OnPropertyChanged(nameof(PlayerWeaponText));
            }
            else if (e.PropertyName == nameof(Player.Equipment))
            {
                OnPropertyChanged(nameof(PlayerArmorText));
            }
        }

        private void AddLog(string message)
        {
            Logs.Add(message);
        }
    }
}
