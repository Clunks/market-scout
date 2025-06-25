using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketScout.Dictionaries
{
    public class SortTypeDict
    {
        public static Dictionary<string, int> SortType = new Dictionary<string, int>
        {
            { "Highest Price", 2 },
            { "Lowest Price", 1 },
            { "Newest Listed", 6 },
            { "Oldest Listed", 10 }
        };
    }
}
