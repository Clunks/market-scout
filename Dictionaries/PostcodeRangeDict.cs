using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketScout.Dictionaries
{
    public static class PostcodeRangeDict
    {
        public static Dictionary<string, decimal> PostcodeRanges = new Dictionary<string, decimal>
        {
            { "This postcode only", 0 },
            { "Within 1/4 mile", 0.25m },
            { "Within 1/2 mile", 0.5m },
            { "Within 1 mile", 1 },
            { "Within 3 miles", 3 },
            { "Within 5 miles", 5 },
            { "Within 10 miles", 10 },
            { "Within 15 miles", 15 },
            { "Within 20 miles", 20 },
            { "Within 30 miles", 30 },
            { "Within 40 miles", 40 }
        };
    }
}
