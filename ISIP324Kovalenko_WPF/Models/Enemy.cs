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
                int newHealth = value;
                if (newHealth < 0)
                {
                    newHealth = 0;
                }
                else if (newHealth > MaxHealth)
                {
                    newHealth = MaxHealth;
                }

                if (_health != newHealth)
                {
                    _health = newHealth;
                    OnPropertyChanged();
                }
            }
        }

        public string TakeDamage(int damage)
        {
            int nonNegativeDamage = damage;
            if (nonNegativeDamage < 0)
            {
                nonNegativeDamage = 0;
            }

            decimal damageAfterDefense = nonNegativeDamage - Defense;
            if (damageAfterDefense < 0m)
            {
                damageAfterDefense = 0m;
            }

            int effectiveDamage = (int)(damageAfterDefense + 0.5m);
            Health -= effectiveDamage;

            return Health == 0 ? $"{Name} повержен!" : $"{Name} получил {effectiveDamage} урона (HP: {Health})";
        }

        public virtual string Attack(Player player)
        {
            if (player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }

            var attackEvents = new System.Collections.Generic.List<string>();
            int damage = Damage;
            decimal critChance = CritChance;
            if (critChance < 0m)
            {
                critChance = 0m;
            }
            else if (critChance > 100m)
            {
                critChance = 100m;
            }

            if (RandomHelper.rnd.Next(0, 100) < critChance)
            {
                damage *= 2;
                attackEvents.Add($"{Name} наносит критический удар! Урон увеличен до {damage}.");
            }

            decimal freezeChance = FreezeChance;
            if (freezeChance < 0m)
            {
                freezeChance = 0m;
            }
            else if (freezeChance > 100m)
            {
                freezeChance = 100m;
            }

            bool freezesPlayer = RandomHelper.rnd.Next(0, 100) < freezeChance;
            if (IgnoreDefense)
            {
                attackEvents.Add($"{Name} игнорирует защиту игрока.");
            }

            string damageResult = player.TakeDamage(damage, IgnoreDefense, out bool dodged, out int blockedDamage, out int blockPercent);
            if (dodged)
            {
                attackEvents.Add(damageResult);
                return string.Join(Environment.NewLine, attackEvents);
            }

            if (freezesPlayer)
            {
                player.IsFrozen = true;
                attackEvents.Add($"{Name} заморозил игрока! Игрок пропустит следующий ход.");
            }

            if (blockPercent > 0)
            {
                attackEvents.Add($"Игрок заблокировал {blockedDamage} урона ({blockPercent}% защиты).");
            }

            attackEvents.Add(damageResult);
            return string.Join(Environment.NewLine, attackEvents);
        }
    }
}
