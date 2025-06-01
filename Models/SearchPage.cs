using MarketScout.Controls;
using MarketScout.Dictionaries;
using Microsoft.Maui.Layouts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.Maui.Controls.Button;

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

        public List<Toggle> PropertyTypes { get; set; } = new List<Toggle>();

        public List<Toggle> SearchTerms { get; set; } = new List<Toggle>();

        public Color PrimaryColour { get; set; }

        public Color PrimaryDarkColour { get; set; }

        public Color ForegroundColour { get; set; }

        public SearchPage() 
        {
            App.Current.Resources.TryGetValue("Primary", out object primary);
            PrimaryColour = (Color)primary;

            App.Current.Resources.TryGetValue("PrimaryDark", out object primaryDark);
            PrimaryDarkColour = (Color)primaryDark;

            App.Current.Resources.TryGetValue("Foreground", out object foreground);
            ForegroundColour = (Color)foreground;

            // Postcode
            PostcodeRanges = PostcodeRangeDict.PostcodeRanges.Select(x => x.Key).ToList();

            // Price
            PricesMin = PriceMinDict.PricesMin.Select(x => x.Key).ToList();

            PricesMax = PriceMaxDict.PricesMax.Select(x => x.Key).ToList();

            Yields = YieldDict.Yields.Select(x => x.Key).ToList();

            // Bedrooms & Bathrooms
            BedroomsMin = BedroomMinDict.BedroomsMin.Select(x => x.Key).ToList();

            BedroomsMax = BedroomMaxDict.BedroomsMax.Select(x => x.Key).ToList();

            BathroomsMin = BathroomMinDict.BathroomsMin.Select(x => x.Key).ToList();

            BathroomsMax = BathroomMaxDict.BathroomsMax.Select(x => x.Key).ToList();

            // Property Types
            InitPropertTypes();

            // Search Terms
            InitSearchTerms();
        }

        public void InitPropertTypes()
        {
            foreach (string propertyType in PropertyTypeDict.PropertyTypes)
            {
                PropertyTypes.Add(new Toggle()
                {
                    Margin = 5,

                    FontAutoScalingEnabled = true,
                    FontAttributes = FontAttributes.Bold,
                    FontSize = 10,
                    LineBreakMode = LineBreakMode.WordWrap,
                    Text = propertyType,

                    ImageSource = ImageSource.FromFile($"{propertyType.ToLower().Substring(0, 3)}48.png"),

                    ContentLayout = new ButtonContentLayout(ButtonContentLayout.ImagePosition.Bottom, 5),

                    BorderWidth = 5,

                    BackgroundColor = PrimaryColour,
                    BorderColor = PrimaryDarkColour,
                    TextColor = ForegroundColour
                });
            }
        }

        public void InitSearchTerms()
        {
            foreach (string searchTerm in SearchTermDict.SearchTerms)
            {
                SearchTerms.Add(new Toggle()
                {
                    Margin = 5,

                    FontAutoScalingEnabled = true,
                    FontAttributes = FontAttributes.Bold,
                    FontSize = 10,
                    LineBreakMode = LineBreakMode.WordWrap,
                    Text = searchTerm,

                    ImageSource = ImageSource.FromFile($"{searchTerm.ToLower().Substring(0, 3)}48.png"),

                    ContentLayout = new ButtonContentLayout(ButtonContentLayout.ImagePosition.Bottom, 5),

                    BorderWidth = 5,

                    BackgroundColor = PrimaryColour,
                    BorderColor = PrimaryDarkColour,
                    TextColor = ForegroundColour
                });
            }
        }
    }
}
