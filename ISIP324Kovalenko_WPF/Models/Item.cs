namespace ISIP324Kovalenko_WPF.Models
{
    public abstract class Item
    {
        public string Name { get; set; } = string.Empty;

        public abstract string StatDescription { get; }

        public string StatsDescription => StatDescription;
    }
}
