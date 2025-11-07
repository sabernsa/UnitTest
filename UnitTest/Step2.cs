using SuperMarket;
using System;
using System.IO;
using Xunit;

namespace UnitTest
{
    public class Step2
    {
        public Pasta pasta = new Pasta();
        [Fact]
        public void TestPastaQuantity30()
        {
            Assert.Equal(30, pasta._quantity);
        }

        [Fact]
        public void TestPastaPrice10()
        {
            Assert.Equal(10, pasta.Price);
        }
        [Fact]
        public void TestNotEnoughPastas()
        {
            using (var sr = new StringWriter())
            {
                Console.SetOut(sr);
                pasta.Quantity = 0;
                var exception = Assert.Throws<Exception>(() =>
                {
                    var qty = pasta.Quantity;
                });
                Assert.Equal("No more Pasta are available!!!", exception.Message);
            }
        }
    }
}