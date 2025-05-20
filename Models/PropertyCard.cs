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
        public ObservableCollection<ImageString> Images { get; set; } = new ObservableCollection<ImageString>();

        public string Price { get; set; }

        public string PriceInfo { get; set; }

        public string Address { get; set; }

        public string PropertyType { get; set; }

        public string StationDist { get; set; }

        public string Description { get; set; }

        public string DateAddedBy { get; set; }

        public string ContactDetails { get; set; }
    }
}
