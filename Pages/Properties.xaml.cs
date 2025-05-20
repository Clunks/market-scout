using MarketScout.Models;
using System.Collections.ObjectModel;

namespace MarketScout.Pages;

public partial class Properties : ContentPage
{
    ObservableCollection<PropertyCard> properties = new ObservableCollection<PropertyCard>();

    ObservableCollection<ImageString> imglist = new ObservableCollection<ImageString>()
    {
        new ImageString() { Image = "https://media.istockphoto.com/id/520091428/photo/bengal-tiger-on-a-tree-wildlife-shot.jpg?s=612x612&w=0&k=20&c=pTTryfTv0LweZztdqNyFjPKpo7Y9tZxlJ3GND3yNlE4=" },
        new ImageString() { Image = "https://www.bbcearth.com/news/all-fur-and-games-why-do-animals-play" },
        new ImageString() { Image = "https://www.ifaw.org/uk/journal/20-of-the-most-fascinating-animals-in-north-america" },
        new ImageString() { Image = "https://kids.nationalgeographic.com/animals" },
        new ImageString() { Image = "https://www.bornfree.org.uk/animals/" },
        new ImageString() { Image = "https://www.wwf.org.uk/learn/wildlife" },
        new ImageString() { Image = "https://www.countryliving.com/life/kids-pets/g2659/baby-animal-photos/" },
        new ImageString() { Image = "https://www.chesterzoo.org/animals" },
        new ImageString() { Image = "https://www.natgeokids.com/uk/discover/animals/general-animals/autumn-animals/" },
        new ImageString() { Image = "https://www.animalfunfacts.net/knowledge/362-animals-of-the-forest.html" },
        new ImageString() { Image = "https://m.facebook.com/100064520299801/photos/934321108728557/" },
        new ImageString() { Image = "https://www.aaha.org/resources/what-to-do-if-you-encounter-a-wild-animal/" }
    };

    public Properties()
	{
		InitializeComponent();

		AddPropertiesTemp();

        Collection_properties.ItemsSource = properties;
    }

	private void AddPropertiesTemp()
	{
        properties.Add(new PropertyCard
        {
            Images = imglist,
            Price = "£ 2,500,000",
            PriceInfo = "Price per month",
            Address = "1234 Main St, Quezon City",
            PropertyType = "House",
            StationDist = "1.5 km from nearest station",
            Description = "Beautiful 3-bedroom house with garden. This is a bunch of filler text to make sure the wrap around works as expected. I need to make sure that that goes over an takes up at least 3 lines, hopefully more!",
            DateAddedBy = "Added 04/05-2025 by John Doe",
            ContactDetails = "0917-123-4567"
        });

        properties.Add(new PropertyCard
        {
            Images = imglist,
            Price = "£ 1,200,000",
            PriceInfo = "Price per month",
            Address = "5678 Elm St, Quezon City",
            PropertyType = "Apartment",
            StationDist = "2.0 km from nearest station",
            Description = "Modern 2-bedroom apartment with city view.",
            DateAddedBy = "Jane Smith",
            ContactDetails = "0917-987-6543"
        });

        properties.Add(new PropertyCard
        {
            Images = imglist,
            Price = "£ 3,000,000",
            PriceInfo = "Price per month",
            Address = "9101 Oak St, Quezon City",
            PropertyType = "Condo",
            StationDist = "0.5 km from nearest station",
            Description = "Luxury condo with pool and gym.",
            DateAddedBy = "Alice Johnson",
            ContactDetails = "0917-555-1234"
        });

        properties.Add(new PropertyCard
        {
            Images = imglist,
            Price = "£ 1,800,000",
            PriceInfo = "Price per month",
            Address = "1213 Pine St, Quezon City",
            PropertyType = "Townhouse",
            StationDist = "1.0 km from nearest station",
            Description = "Spacious townhouse with garage.",
            DateAddedBy = "Bob Brown",
            ContactDetails = "0917-444-5678"
        });

        properties.Add(new PropertyCard
        {
            Images = imglist,
            Price = "£ 2,200,000",
            PriceInfo = "Price per month",
            Address = "1415 Maple St, Quezon City",
            PropertyType = "Villa",
            StationDist = "1.8 km from nearest station",
            Description = "Elegant villa with large garden.",
            DateAddedBy = "Charlie Green",
            ContactDetails = "0917-333-6789"
        });

        properties.Add(new PropertyCard
        {
            Images = imglist,
            Price = "£ 1,500,000",
            PriceInfo = "Price per month",
            Address = "1617 Cedar St, Quezon City",
            PropertyType = "Duplex",
            StationDist = "2.5 km from nearest station",
            Description = "Cozy duplex with backyard.",
            DateAddedBy = "Diana White",
            ContactDetails = "0917-222-7890"
        });

        properties.Add(new PropertyCard
        {
            Images = imglist,
            Price = "£ 2,800,000",
            PriceInfo = "Price per month",
            Address = "1819 Birch St, Quezon City",
            PropertyType = "Loft",
            StationDist = "0.8 km from nearest station",
            Description = "Stylish loft with open floor plan.",
            DateAddedBy = "Eve Black",
            ContactDetails = "0917-111-8901"
        });

        properties.Add(new PropertyCard
        {
            Images = imglist,
            Price = "£ 1,700,000",
            PriceInfo = "Price per month",
            Address = "2021 Spruce St, Quezon City",
            PropertyType = "Bungalow",
            StationDist = "1.2 km from nearest station",
            Description = "Charming bungalow with porch.",
            DateAddedBy = "Frank Blue",
            ContactDetails = "0917-000-9012"
        });

        properties.Add(new PropertyCard
        {
            Images = imglist,
            Price = "£ 2,400,000",
            PriceInfo = "Price per month",
            Address = "2223 Fir St, Quezon City",
            PropertyType = "Cottage",
            StationDist = "1.6 km from nearest station",
            Description = "Quaint cottage with fireplace.",
            DateAddedBy = "Grace Yellow",
            ContactDetails = "0917-999-0123"
        });

        properties.Add(new PropertyCard
        {
            Images = imglist,
            Price = "£ 1,900,000",
            PriceInfo = "Price per month",
            Address = "2425 Willow St, Quezon City",
            PropertyType = "Farmhouse",
            StationDist = "2.2 km from nearest station",
            Description = "Rustic farmhouse with land.",
            DateAddedBy = "Henry Purple",
            ContactDetails = "0917-888-1234"
        });
    }

    int count = 0;
    private void FetchNextData(object sender, EventArgs e)
    {
        for (int i = 0; i < 5; i++)
        {
            properties.Add(new PropertyCard
            {
                Price = count.ToString(),
                PriceInfo = "Price per month",
                Address = "1616 Oak St, Quezon City",
                PropertyType = "Penthouse",
                StationDist = "0.3 km from nearest station",
                Description = "Luxurious penthouse with rooftop terrace.",
                DateAddedBy = "David Red",
                ContactDetails = "0917-666-7890"
            });
            count++;
        }
    }

    private void ViewProperty(object sender, SelectionChangedEventArgs e)
    {
        Collection_properties.SelectedItem = null;
    }
}