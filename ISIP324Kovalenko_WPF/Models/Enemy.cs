using System;
using ISIP324Kovalenko_WPF.LogicOfGame;

namespace ISIP324Kovalenko_WPF.Models
{
    public abstract class Enemy : ObservableObject
    {
        private int _health;

        protected Enemy(string name, int maxHealth, int damage, decimal defense, string imagePath)
        {
            Name = name;
            MaxHealth = maxHealth;
            Damage = damage;
            Defense = defense;
            ImagePath = imagePath;
            Health = maxHealth;
        }

        public int MaxHealth { get; }
        public int Damage { get; }
        public decimal Defense { get; }
        public decimal CritChance { get; set; }
        public decimal FreezeChance { get; set; }
        public string Name { get; }
        public string ImagePath { get; }
        public bool IgnoreDefense { get; set; }

        public int Health
        {
            get => _health;
            set
            {
                int newHealth = Math.Max(0, Math.Min(value, MaxHealth));
                if (_health != newHealth)
                {
                    _health = newHealth;
                    OnPropertyChanged();
                }
            }
        }

        public string TakeDamage(int damage)
        {
            int effectiveDamage = (int)Math.Round(
                Math.Max(0m, Math.Max(0, damage) - Defense),
                MidpointRounding.AwayFromZero);
            Health -= effectiveDamage;

            return Health == 0 ? $"{Name} повержен!" : $"{Name} получил {effectiveDamage} урона (HP: {Health})";
        }

        public virtual string Attack(Player player)
        {
            if (player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }

            int damage = Damage;
            decimal critChance = Math.Max(0, Math.Min(100, CritChance));
            if (RandomHelper.rnd.Next(0, 100) < critChance)
            {
                damage *= 2;
            }

            decimal freezeChance = Math.Max(0, Math.Min(100, FreezeChance));
            if (RandomHelper.rnd.Next(0, 100) < freezeChance)
            {
                player.IsFrozen = true;
            }

            return player.TakeDamage(damage, IgnoreDefense);
        }
    }
}
