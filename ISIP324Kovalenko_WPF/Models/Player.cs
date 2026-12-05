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
                int newHealth = Math.Max(0, Math.Min(value, MaxHealth));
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

            int damage = Math.Max(0, Weapon.Damage);
            decimal critChance = Math.Max(0, Math.Min(100, Weapon.CritChance));
            return RandomHelper.rnd.Next(0, 100) < critChance ? damage * 2 : damage;
        }

        public string TakeDamage(int damage, bool ignoreDefense)
        {
            int effectiveDamage = Math.Max(0, damage);
            if (!ignoreDefense && Equipment != null)
            {
                effectiveDamage = Math.Max(0, effectiveDamage - Equipment.Defense);
            }

            if (IsDefending)
            {
                effectiveDamage = (effectiveDamage + 1) / 2;
                IsDefending = false;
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
