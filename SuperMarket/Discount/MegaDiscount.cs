namespace SuperMarket.Discount
{
    public class MegaDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double price)
        {
            return price / 2;
        }
    }
}
