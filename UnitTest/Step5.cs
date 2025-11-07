using SuperMarket;
using SuperMarket.Discount;
using System;
using System.IO;
using Xunit;

namespace UnitTest
{
    public class Step5
    {
        // A vous de jouer

        [Fact]
        public void WhenApplyUnitDiscountOnAppleReturnPriceMinus2()
        {
            var discount = DiscountFactory.GetDiscountStrategy(DiscountType.UnitDiscount);
            var apple= new Apple();
            var price =discount.ApplyDiscount(apple.Price);

            Assert.Equal(price, apple.Price - 2);
        }

        [Fact]
        public void WhenApplyMegaDiscountOnAppleReturnHalfOfPrice()
        {
            var discount = DiscountFactory.GetDiscountStrategy(DiscountType.MegaDiscount);
            var apple = new Apple();
            var price = discount.ApplyDiscount(apple.Price);

            Assert.Equal(price, apple.Price/2);
        }
    }
}