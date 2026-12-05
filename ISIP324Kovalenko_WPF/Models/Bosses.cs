namespace ISIP324Kovalenko_WPF.Models
{
    public abstract class Boss : Enemy
    {
        protected Boss(string name, int maxHealth, int damage, decimal defense, string imagePath)
            : base(name, maxHealth, damage, defense, imagePath)
        {
        }
    }

    public class BossVvg : Boss
    {
        public BossVvg() : base("ВВГ", 60, 18, 3.6m, "/Images/VVG.jpg")
        {
            CritChance = 30;
        }
    }

    public class BossKovalsky : Boss
    {
        public BossKovalsky() : base("Ковальский", 100, 13, 7m, "/Images/Kowalski.jpg")
        {
            IgnoreDefense = true;
        }
    }

    public class ArchmageCpp : Boss
    {
        public ArchmageCpp() : base("Архимаг C++", 45, 24, 2.2m, "/Images/ArchimageC++.jpg")
        {
            FreezeChance = 25;
        }
    }

    public class PestovCpp : Boss
    {
        public PestovCpp() : base("Пестов C--", 52, 18, 3m, "/Images/PestovC--.jpg")
        {
            IgnoreDefense = true;
            FreezeChance = 15;
        }
    }
}
