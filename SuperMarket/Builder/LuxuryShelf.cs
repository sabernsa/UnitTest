using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Builder
{
    public class LuxuryShelf: IShelf
    {
        public LuxuryShelf() { }

        public ShelfType Type => ShelfType.LuxuryShelf;
    }
}
