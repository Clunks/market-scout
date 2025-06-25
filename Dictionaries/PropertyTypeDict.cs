using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketScout.Dictionaries
{
    public static class PropertyTypeDict
    {
        public static Dictionary<string, string> PropertyTypes = new Dictionary<string, string>
        {
            { "Detached", "detached" },
            { "Semi detached", "semi-detached" },
            { "Terraced", "terraced" },
            { "Flat", "flat" },
            { "Bungalow", "bungalow" },
            { "Land", "land" }
            //"Park home"
        };
    }
}
