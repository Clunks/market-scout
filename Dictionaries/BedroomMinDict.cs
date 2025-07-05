using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketScout.Dictionaries
{
    public class BedroomMinDict
    {
        public static Dictionary<string, int> BedroomsMin = new Dictionary<string, int>
        {
            { "Min Bed", -1 },
            { "Studio", 0 },
            { "1 Bed", 1 },
            { "2 Bed", 2 },
            { "3 Bed", 3 },
            { "4 Bed", 4 },
            { "5 Bed", 5 },
            { "6 Bed", 6 },
            { "7 Bed", 7 },
            { "8 Bed", 8 },
            { "9 Bed", 9 },
            { "10 Bed", 10 }
        };
    }
}
