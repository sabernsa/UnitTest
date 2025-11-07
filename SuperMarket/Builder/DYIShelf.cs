using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Builder
{
    public class DIYShelf: IShelf
    {
        public DIYShelf() { }
        public ShelfType Type => ShelfType.DIYShelf;
    }
}
