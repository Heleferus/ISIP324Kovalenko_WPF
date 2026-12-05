namespace ISIP324Kovalenko_WPF.Models
{
    public class Goblin : Enemy
    {
        public Goblin() : base("Гоблин", 30, 12, 3, "/Images/goblin.jpg")
        {
            CritChance = 20;
        }
    }
}
