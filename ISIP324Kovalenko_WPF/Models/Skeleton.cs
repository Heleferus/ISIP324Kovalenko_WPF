namespace ISIP324Kovalenko_WPF.Models
{
    public class Skeleton : Enemy
    {
        public Skeleton() : base("Скелет", 40, 10, 5, "/Images/Skeleton.jpg")
        {
            IgnoreDefense = true;
        }
    }
}
