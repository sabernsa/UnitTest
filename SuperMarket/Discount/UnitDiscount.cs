namespace SuperMarket.Discount
{
    public class UnitDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double price)
        {
            return price - 2;
        }
    }
}
