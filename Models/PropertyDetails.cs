using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketScout.Models
{
    public class PropertyDetails : PropertyCard
    {
        public List<string> Images { get; set; } = new List<string>();

        public int PostcodeSalesAverage { get; set; }

        public string PostcodeSalesAverageStr
        {
            get
            {
                return PostcodeSalesAverage.ToString("C0", new System.Globalization.CultureInfo("en-GB"));
            }
        }

        public decimal SalesDiscount 
        {
            get
            {
                return 1 - ((decimal)ListPrice / PostcodeSalesAverage);
            }
        }

        public string SalesDiscountStr
        {
            get
            {
                return SalesDiscount.ToString("P1", new System.Globalization.CultureInfo("en-GB"));
            }
        }

        public int Bedrooms { get; set; }

        public int Bathrooms { get; set; }

        public int Size { get; set; }

        public string SizeStr
        {
            get
            {
                return $"{Size} sqmt";
            }
        }

        public string Tenure { get; set; } //freehold etc

        public string CouncilTaxBand { get; set; }

        public string Parking { get; set; }

        public string Garden { get; set; }

        public string Accessibility { get; set; }

        public PropertyDetails(PropertyCard propertyCard)
        {
            HeaderImage = propertyCard.HeaderImage;
            Address = propertyCard.Address;
            PropertyType = propertyCard.PropertyType;
            StationDist = propertyCard.StationDist;
            Description = propertyCard.Description;
            DateAdded = propertyCard.DateAdded;
            ListPrice = propertyCard.ListPrice;
            PostcodeRentAverage = propertyCard.PostcodeRentAverage;
            Score = propertyCard.Score;

            Images.Add(HeaderImage);
        }
    }
}
