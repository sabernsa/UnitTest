using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Builder
{
    public static class Builder
    {
        public static IShelf GetShelf(ShelfType shelfType)
        {
            return shelfType switch
            {
                ShelfType.DIYShelf => new DIYShelf(),
                ShelfType.LuxuryShelf => new LuxuryShelf(),
                _ => throw new ArgumentException("Invalid shelf type"),
            };
        }
    }
}
