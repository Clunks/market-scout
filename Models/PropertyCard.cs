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
        public string PropertyLink { get; set; }

        // Images
        public ObservableCollection<string> Images { get; set; } = new ObservableCollection<string>();

        public string FloorPlan { get; set; }

        // 
        public string Address { get; set; }

        public string PropertyType { get; set; }

        public decimal StationDist { get; set; }

        public string Description { get; set; }

        public string DateAdded { get; set; }

        public string AgentPhone { get; set; }

        // Property Details
        public int Bedrooms { get; set; }

        public int Bathrooms { get; set; }

        public int Size { get; set; }

        public string Tenure { get; set; } //freehold etc

        public string CouncilTaxBand { get; set; }

        public string Parking { get; set; }

        public string Garden { get; set; }

        public string Accessibility { get; set; }

        // Price
        public int ListPrice { get; set; }

        //public int PostcodeAverageSale6 { get; set; }

        //public int PostcodeAverageSale12 { get; set; }

        //public int PostcodeAverageSale24 { get; set; }

        public decimal SalesDiscount
        {
            get
            {
                return 0.085m;//1 - Math.Round((decimal)ListPrice / PostcodeAverageSale6, 3);
            }
        }

        // Rent
        public int PostcodeAverageRent6 { get; set; }

        //public int PostcodeAverageRent12 { get; set; }

        //public int PostcodeAverageRent24 { get; set; }

        public decimal ExpectedYeild 
        {
            get
            {
                return Math.Round(PostcodeAverageRent6 * 12m / ListPrice, 3);
            }
        }

        // Score
        public int Score
        {
            get
            {
                return (int)Math.Round((ExpectedYeild * 1000) + /*((Math.Round((decimal)PostcodeAverageSale6 / PostcodeAverageSale24, 3) - 1) * 100) + ((Math.Round((decimal)PostcodeAverageRent6 / PostcodeAverageRent24, 3) - 1) * 100) +*/ (SalesDiscount * 100));
            }
        }

        public Color ScoreColor
        {
            get
            {
                if (Score > 100) return Color.FromRgb(120, 81, 169);

                decimal scoreDecimal = Score / 100m;

                int redValue = scoreDecimal < 0.5m ? 255 : (int)Math.Round(255 * (2 * (1 - scoreDecimal)));
                int greenValue = scoreDecimal > 0.5m ? 255 : (int)Math.Round(255 * (2 * scoreDecimal));
                
                return Color.FromRgb(redValue, greenValue, 0);
            }
        }

        public Color ScoreBorder
        {
            get
            {
                App.Current.Resources.TryGetValue("Foreground", out object foreground);

                return App.Current.RequestedTheme == AppTheme.Light ? (Color)foreground : ScoreColor;
            }
        }
    }
}
