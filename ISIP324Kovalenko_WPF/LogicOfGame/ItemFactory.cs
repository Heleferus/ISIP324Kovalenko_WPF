using ISIP324Kovalenko_WPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324Kovalenko_WPF.LogicOfGame
{
    public class ItemFactory
    {
        private static readonly List<Models.Weapon> weapons = new List<Models.Weapon>
        {
            new Models.Weapon(10, 0.1m, "Обычный меч"),
            new Models.Weapon(15, 0.15m, "РУСкий топор"),
            new Models.Weapon(20, 0.2m, "Палочка выручалочка"),
            new Models.Weapon(25, 0.25m, "Мороженое 48 копеек"),
            new Models.Weapon(30, 0.3m, "RTX 5090"),
            new Models.Weapon(35, 0.35m, "Святая мать"),
            new Models.Weapon(40, 0.4m, "Тьмослик"),
            new Models.Weapon(45, 0.45m, "Хомяк"),
            new Models.Weapon(50, 0.5m, "Пенсил"),
            new Models.Weapon(55, 0.55m, "Топор Рыкарей"),
            new Models.Weapon(100, 0.99m, "Пёся")
        };

        private static readonly List<Models.Equipment> equipments = new List<Models.Equipment>
        {
            new Equipment(5, "Обычная броня"),
            new Equipment(10, "Коcоворотка"),
            new Equipment(15, "Железная дева"),
            new Equipment(20, "Стальные яйца"),
            new Equipment(25, "Мифриловая броня"),
            new Equipment(30, "Драконья броня"),
            new Equipment(35, "Броня из Вальхейма"),
            new Equipment(40, "Броня Гаврюшы"),
            new Equipment(45, "Броня из пёси"),
            new Equipment(-10, "БДСМ-Костюм"),
            new Equipment(-100, "Фурсьют"),
        };

        public static Models.Weapon GetRandomWeapon()
        {
            return weapons[RandomHelper.rnd.Next(weapons.Count)];
        }

        public static Models.Equipment GetRandomEquipment()
        {
            return equipments[RandomHelper.rnd.Next(equipments.Count)];
        }

        public static Models.Item GetRandomItem()
        {
            return RandomHelper.rnd.Next(2) == 0
                ? (Models.Item)GetRandomWeapon()
                : GetRandomEquipment();
        }
    }
}
