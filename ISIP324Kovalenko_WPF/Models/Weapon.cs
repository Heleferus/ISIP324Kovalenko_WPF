using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324Kovalenko_WPF.Models
{
    public class Weapon : Item
    {
        public int Damage { get; set; }
        public decimal CritChance { get; set; }
        public override string StatDescription => $"Урон: {Damage}, Крит.шанс: {CritChance}%";
    }
}
