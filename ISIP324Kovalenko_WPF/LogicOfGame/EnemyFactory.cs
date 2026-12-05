using ISIP324Kovalenko_WPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324Kovalenko_WPF.LogicOfGame
{
    public class EnemyFabric
    {
        public static Enemy CreateEnemy()
        {
            int enemyType = RandomHelper.rnd.Next(0, 3);
            switch (enemyType)
            {
                case 0:
                    return new Goblin();
                case 1:
                    return new Skeleton();
                case 2:
                    return new Mage();
                default:
                    throw new Exception("Неверный тип врага");
            }
        }

        public static Enemy CreateBoss()
        {
            int bossType = RandomHelper.rnd.Next(0, 4);
            switch (bossType)
            {
                case 0:
                    return new BossVvg();
                case 1:
                    return new BossKovalsky();
                case 2:
                    return new ArchmageCpp();
                case 3:
                    return new PestovCpp();
                default:
                    throw new Exception("Неверный тип босса");
            }
        }
    }
}
