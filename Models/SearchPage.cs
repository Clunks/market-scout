using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketScout.Models
{
    public class SearchPage
    {
        public string Postcode { get; set; }

        public List<string> PostcodeRanges { get; set; }

        public List<string> PricesMin { get; set; }

        public List<string> PricesMax { get; set; }

        public List<string> Yields { get; set; }

        public List<string> BedroomsMin { get; set; }

        public List<string> BedroomsMax { get; set; }

        public List<string> BathroomsMin { get; set; }

        public List<string> BathroomsMax { get; set; }

    }
}
