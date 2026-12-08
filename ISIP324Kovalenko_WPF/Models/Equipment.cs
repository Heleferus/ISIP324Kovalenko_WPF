using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324Kovalenko_WPF.Models
{
    public class Equipment : Item
    {
      public int Defense { get; set; }
      public override string StatDescription => $"Защита: {Defense}";

       public Equipment(int defense, string name)
        {
            Defense = defense;
            Name = name;
        }

    }
}
