using System;
using ISIP324Kovalenko_WPF.LogicOfGame;

namespace ISIP324Kovalenko_WPF.Models
{
    public class Player : ObservableObject
    {
        private int _health;
        private Weapon _weapon;
        private Equipment _equipment;
        private bool _isDefending;
        private bool _isFrozen;

        public Player()
        {
            Health = MaxHealth;
        }

        public int MaxHealth { get; } = 100;

        public bool IsDefending
        {
            get => _isDefending;
            set
            {
                if (_isDefending != value)
                {
                    _isDefending = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsFrozen
        {
            get => _isFrozen;
            set
            {
                if (_isFrozen != value)
                {
                    _isFrozen = value;
                    OnPropertyChanged();
                }
            }
        }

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

        public Weapon Weapon
        {
            get => _weapon;
            set
            {
                if (_weapon != value)
                {
                    _weapon = value;
                    OnPropertyChanged();
                }
            }
        }

        public Equipment Equipment
        {
            get => _equipment;
            set
            {
                if (_equipment != value)
                {
                    _equipment = value;
                    OnPropertyChanged();
                }
            }
        }

        public void Heal()
        {
            Health = MaxHealth;
            IsFrozen = false;
            IsDefending = false;
        }

        public int CalculateDamage()
        {
            if (Weapon == null)
            {
                return 5;
            }

            int damage = Weapon.Damage;
            if (damage < 0)
            {
                damage = 0;
            }

            decimal critChance = Weapon.CritChance;
            if (critChance < 0m)
            {
                critChance = 0m;
            }
            else if (critChance > 1m)
            {
                critChance = 1m;
            }

            return (decimal)RandomHelper.rnd.NextDouble() < critChance ? damage * 2 : damage;
        }

        public string TakeDamage(int damage, bool ignoreDefense)
        {
            int effectiveDamage = damage;
            if (effectiveDamage < 0)
            {
                effectiveDamage = 0;
            }

            bool wasDefending = IsDefending;
            if (wasDefending)
            {
                IsDefending = false;
                if (RandomHelper.rnd.NextDouble() < 0.4)
                {
                    return "Игрок уклонился от атаки.";
                }
            }

            if (!ignoreDefense && Equipment != null)
            {
                effectiveDamage -= Equipment.Defense;
                if (effectiveDamage < 0)
                {
                    effectiveDamage = 0;
                }

                if (wasDefending)
                {
                    int blockPercent = RandomHelper.rnd.Next(70, 101);
                    int blockedDamage = Equipment.Defense * blockPercent / 100;
                    effectiveDamage -= blockedDamage;
                    if (effectiveDamage < 0)
                    {
                        effectiveDamage = 0;
                    }
                }
            }

            Health -= effectiveDamage;
            if (Health == 0)
            {
                return "Ты погиб!";
            }

            return $"Игрок получил {effectiveDamage} урона. Текущее здоровье: {Health}.";
        }
    }
}
