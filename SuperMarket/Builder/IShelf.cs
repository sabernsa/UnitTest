using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperMarket.Builder
{
    public interface IShelf
    {
        public ShelfType Type { get; }
    }
}
