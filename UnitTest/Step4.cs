using SuperMarket;
using SuperMarket.Builder;
using System;
using System.IO;
using Xunit;

namespace UnitTest
{
    public class Step4
    {
        [Fact]
        public void ShelfDYI()
        {
            var expectedResult = ShelfType.DIYShelf;
            var shelf = Builder.GetShelf(ShelfType.DIYShelf);
            Assert.Equal(expectedResult, shelf.Type);
        }
        [Fact]
        public void ShelfLuxury()
        {
            var expectedResult = ShelfType.LuxuryShelf;
            var shelf = Builder.GetShelf(ShelfType.LuxuryShelf);
            Assert.Equal(expectedResult, shelf.Type);
        }
    }
}