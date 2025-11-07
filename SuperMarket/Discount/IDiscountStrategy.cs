namespace SuperMarket.Discount
{
    public interface IDiscountStrategy
    {
        double ApplyDiscount(double price);
    }
}
