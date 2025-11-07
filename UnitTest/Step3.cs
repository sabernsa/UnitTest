using SuperMarket;
using System;
using System.IO;
using Xunit;

namespace UnitTest
{
    public class Step3
    {
        public Tofu tofu = new Tofu();
        [Fact]
        public void TestTofuQuantity25()
        {
            Assert.Equal(25, tofu._quantity);
        }

        [Fact]
        public void TestTofuPrice75()
        {
            Assert.Equal(75, tofu.Price);
        }
        [Fact]
        public void TestNotEnoughTofu()
        {
            using (var sr = new StringWriter())
            {
                Console.SetOut(sr);
                tofu.Quantity = 0;
                var exception = Assert.Throws<Exception>(() =>
                {
                    var qty = tofu.Quantity;
                });
                Assert.Equal("No more Tofu are available!!!", exception.Message);
            }
        }
    }
}