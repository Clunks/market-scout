using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketScout.Dictionaries
{
    public class BathroomMinDict
    {
        public static Dictionary<string, int> BathroomsMin = new Dictionary<string, int>
        {
            { "Min Bath", -1 },
            { "1 Bath", 1 },
            { "2 Bath", 2 },
            { "3 Bath", 3 },
            { "4 Bath", 4 },
            { "5 Bath", 5 }
        };
    }
}
