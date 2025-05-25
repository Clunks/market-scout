using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketScout.Models
{
    public class PropertyCard
    {
        public string HeaderImage { get; set; }

        public string Address { get; set; }

        public string PropertyType { get; set; }

        public string StationDist { get; set; }

        public string Description { get; set; }

        public string DateAdded { get; set; }
        
        public int ListPrice { get; set; }

        public string ListPriceStr
        {
            get
            {
                return ListPrice.ToString("C0", new CultureInfo("en-GB"));
            }    
        }

        public decimal ExpectedYeild 
        {
            get
            {
                return ((decimal)(PostcodeRentAverage * 12) / ListPrice);
            }
        }

        public string ExpectedYeildStr
        {
            get
            {
                return ExpectedYeild.ToString("P1", new CultureInfo("en-GB"));
            }
        }

        public int PostcodeRentAverage { get; set; }

        public string PostcodeRentAverageStr
         {
            get
            {
                return PostcodeRentAverage.ToString("C0", new CultureInfo("en-GB"));
            }
        }

        public string Score { get; set; }
    }
}
