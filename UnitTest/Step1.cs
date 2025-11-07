using SuperMarket;
using System;
using System.IO;
using System.Text;
using Xunit;
using Xunit.Sdk;

namespace UnitTest
{
    public class Step1
    {
        public Apple apple = new Apple();
        [Fact]
        public void TestAppleQuantity50()
        {
            Assert.Equal(50, apple._quantity);
        }

        [Fact]
        public void TestApplePrice50()
        {
            Assert.Equal(50, apple.Price);
        }
        [Fact]
        public void TestNotEnoughApples()
        {
            using (var sr = new StringWriter())
            {
                Console.SetOut(sr);
                apple.Quantity = 0;
                var exception = Assert.Throws<Exception>(() =>
                {
                    var qty = apple.Quantity;
                });
                Assert.Equal("No more appels are availables!!!", exception.Message);
            }
        }
    }
}