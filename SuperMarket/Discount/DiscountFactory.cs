namespace SuperMarket.Discount
{
    public class DiscountFactory
    {

        public static IDiscountStrategy GetDiscountStrategy(DiscountType discountType)
        {
            return discountType switch
            {
                DiscountType.UnitDiscount => new UnitDiscount(),
                DiscountType.MegaDiscount => new MegaDiscount(),
                _ => throw new NotImplementedException($"Discount type {discountType} is not implemented."),
            };
        }
    }
}
