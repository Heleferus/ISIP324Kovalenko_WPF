using System;

namespace ISIP324Kovalenko_WPF
{
    public partial class Product
    {
        public decimal FinalPrice => Math.Round(Price * (100 - DiscountPercent) / 100, 2, MidpointRounding.AwayFromZero);
        public bool BigDiscount => DiscountPercent > 15;
    }
}
