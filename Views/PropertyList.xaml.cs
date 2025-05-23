using MarketScout.Models;
using MarketScout.Pages;
using System.Collections.ObjectModel;

namespace MarketScout.Views;

public partial class PropertyList : ContentView
{
    ObservableCollection<PropertyCard> properties = new ObservableCollection<PropertyCard>();

    public PropertyList()
    {
        InitializeComponent();
    }

    public void LoadProperties(ObservableCollection<PropertyCard> propertiesInput)
	{
        properties = propertiesInput;

        Collection_properties.ItemsSource = properties;
	}

    //REMOVE
    ObservableCollection<string> imglist = new ObservableCollection<string>()
    {
        "https://media.istockphoto.com/id/520091428/photo/bengal-tiger-on-a-tree-wildlife-shot.jpg?s=612x612&w=0&k=20&c=pTTryfTv0LweZztdqNyFjPKpo7Y9tZxlJ3GND3yNlE4=",
        "https://cms.bbcearth.com/sites/default/files/2021-02/2g24m0k80001000.png",
        "https://d1jyxxz9imt9yb.cloudfront.net/medialib/4350/image/p1300x1300/AdobeStock_123823873_433578_reduced.webp",
        "https://i.natgeofe.com/k/63b1a8a7-0081-493e-8b53-81d01261ab5d/red-panda-full-body_4x3.jpg",
        "https://www.aaha.org/wp-content/uploads/2024/03/b5e516f1655346558958c939e85de37a-1000x682.jpg",
        "https://d1jyxxz9imt9yb.cloudfront.net/medialib/4338/image/p1300x1300/Arctic_wolf_3.webp",
        "https://www.woodlandtrust.org.uk/media/52429/pine-marten-in-scotland-flickr-42464850884-thomas-winstone.jpg",
        "https://images.theconversation.com/files/134652/original/image-20160818-12312-4dyz0u.jpg?ixlib=rb-4.1.0&q=45&auto=format&w=926&fit=clip",
        "https://ultimatekilimanjaro.com/wp-content/uploads/2024/01/cuteanimal01.jpg",
        "https://www.onegreenplanet.org/wp-content/uploads/2023/11/shutterstock_2107337942-scaled-e1700073681407.jpg"
    };

    int count = 0;
    private void FetchNextData(object sender, EventArgs e)
    {
        if (properties.Count == 0) return;

        Random rand = new Random();
        for (int i = 0; i < 5; i++)
        {
            properties.Add(new PropertyCard
            {
                Image = imglist[rand.Next(imglist.Count-1)],
                Address = "1616 Oak St, Quezon City",
                PropertyType = "Penthouse",
                StationDist = "0.3 km from nearest station",
                Description = "Luxurious penthouse with rooftop terrace.",
                DateAddedBy = "David Red",

                Price = count.ToString(),
                Yeild = "5.5%",
                Rent = "£2,400",
                Rating = "4.5/5",
            });
            count++;
        }
    }

    private void ViewProperty(object sender, TappedEventArgs args)
    {
        Navigation.PushModalAsync(new Property());

        Collection_properties.SelectedItem = null;
    }

    private void DeleteItem(object sender, EventArgs e)
    {

    }

    private void BookmarkItem(object sender, EventArgs e)
    {

    }
}