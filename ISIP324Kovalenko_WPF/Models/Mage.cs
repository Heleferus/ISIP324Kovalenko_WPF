namespace ISIP324Kovalenko_WPF.Models
{
    public class Mage : Enemy
    {
        public Mage() : base("Маг", 25, 15, 2, "/Images/mage.jpg")
        {
            FreezeChance = 15;
        }
    }
}
