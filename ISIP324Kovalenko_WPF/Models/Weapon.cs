using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324Kovalenko_WPF.Models
{
    public class Weapon : Item
    {
        public Weapon(int damage, decimal critChance, string name)
        {
            Damage = damage;
            CritChance = critChance;
            Name = name;
        }

        public int Damage { get; set; }
        public decimal CritChance { get; set; }
        public override string StatDescription => $"Урон: {Damage}, крит. шанс: {CritChance * 100}%";
    }
}
