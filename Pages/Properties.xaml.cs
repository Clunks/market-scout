using MarketScout.Models;
using System.Collections.ObjectModel;

namespace MarketScout.Pages;

public partial class Properties : ContentPage, IQueryAttributable
{
    void IQueryAttributable.ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey(nameof(SearchParams)))
        {
            SearchParams searchParams = (SearchParams)query[nameof(SearchParams)];

            //do search async

            Property_list.LoadProperties(temp());
        }
    }

    // TODO: delete this
    public ObservableCollection<PropertyCard> temp()
    {
        ObservableCollection<PropertyCard> properties = new ObservableCollection<PropertyCard>();

        properties.Add(new PropertyCard
        {
            Image = "https://media.istockphoto.com/id/520091428/photo/bengal-tiger-on-a-tree-wildlife-shot.jpg?s=612x612&w=0&k=20&c=pTTryfTv0LweZztdqNyFjPKpo7Y9tZxlJ3GND3yNlE4=",
            Address = "1616 Oak St, Quezon City",
            PropertyType = "Penthouse",
            StationDist = "0.3 km from nearest station",
            Description = "Welcome to 248 Willow Creek Lane, a beautifully updated 4-bedroom, 3-bathroom home nestled in the heart of the desirable Brookhaven neighborhood. With over 2,400 square feet of thoughtfully designed living space, this property seamlessly combines classic charm with contemporary finishes.",
            DateAddedBy = "David Red",
            Price = "£2,400",
            Yeild = "5.5%",
            Rent = "£2,400",
            Rating = "4.5/5",
        });

        properties.Add(new PropertyCard
        {
            Image = "https://cms.bbcearth.com/sites/default/files/2021-02/2g24m0k80001000.png",
            Address = "1616 Oak St, Quezon City",
            PropertyType = "Penthouse",
            StationDist = "0.3 km from nearest station",
            Description = "Welcome to 248 Willow Creek Lane, a beautifully updated 4-bedroom, 3-bathroom home nestled in the heart of the desirable Brookhaven neighborhood. With over 2,400 square feet of thoughtfully designed living space, this property seamlessly combines classic charm with contemporary finishes.",
            DateAddedBy = "David Red",
            Price = "£2,400",
            Yeild = "5.5%",
            Rent = "£2,400",
            Rating = "4.5/5",
        });

        properties.Add(new PropertyCard
        {
            Image = "https://d1jyxxz9imt9yb.cloudfront.net/medialib/4350/image/p1300x1300/AdobeStock_123823873_433578_reduced.webp",
            Address = "1616 Oak St, Quezon City",
            PropertyType = "Penthouse",
            StationDist = "0.3 km from nearest station",
            Description = "Welcome to 248 Willow Creek Lane, a beautifully updated 4-bedroom, 3-bathroom home nestled in the heart of the desirable Brookhaven neighborhood. With over 2,400 square feet of thoughtfully designed living space, this property seamlessly combines classic charm with contemporary finishes.",
            DateAddedBy = "David Red",
            Price = "£2,400",
            Yeild = "5.5%",
            Rent = "£2,400",
            Rating = "4.5/5",
        });

        properties.Add(new PropertyCard
        {
            Image = "https://i.natgeofe.com/k/63b1a8a7-0081-493e-8b53-81d01261ab5d/red-panda-full-body_4x3.jpg",
            Address = "1616 Oak St, Quezon City",
            PropertyType = "Penthouse",
            StationDist = "0.3 km from nearest station",
            Description = "Welcome to 248 Willow Creek Lane, a beautifully updated 4-bedroom, 3-bathroom home nestled in the heart of the desirable Brookhaven neighborhood. With over 2,400 square feet of thoughtfully designed living space, this property seamlessly combines classic charm with contemporary finishes.",
            DateAddedBy = "David Red",
            Price = "£2,400",
            Yeild = "5.5%",
            Rent = "£2,400",
            Rating = "4.5/5",
        });

        properties.Add(new PropertyCard
        {
            Image = "https://www.aaha.org/wp-content/uploads/2024/03/b5e516f1655346558958c939e85de37a-1000x682.jpg",
            Address = "1616 Oak St, Quezon City",
            PropertyType = "Penthouse",
            StationDist = "0.3 km from nearest station",
            Description = "Welcome to 248 Willow Creek Lane, a beautifully updated 4-bedroom, 3-bathroom home nestled in the heart of the desirable Brookhaven neighborhood. With over 2,400 square feet of thoughtfully designed living space, this property seamlessly combines classic charm with contemporary finishes.",
            DateAddedBy = "David Red",
            Price = "£2,400",
            Yeild = "5.5%",
            Rent = "£2,400",
            Rating = "4.5/5",
        });

        properties.Add(new PropertyCard
        {
            Image = "https://d1jyxxz9imt9yb.cloudfront.net/medialib/4338/image/p1300x1300/Arctic_wolf_3.webp",
            Address = "1616 Oak St, Quezon City",
            PropertyType = "Penthouse",
            StationDist = "0.3 km from nearest station",
            Description = "Welcome to 248 Willow Creek Lane, a beautifully updated 4-bedroom, 3-bathroom home nestled in the heart of the desirable Brookhaven neighborhood. With over 2,400 square feet of thoughtfully designed living space, this property seamlessly combines classic charm with contemporary finishes.",
            DateAddedBy = "David Red",
            Price = "£2,400",
            Yeild = "5.5%",
            Rent = "£2,400",
            Rating = "4.5/5",
        });

        properties.Add(new PropertyCard
        {
            Image = "https://www.woodlandtrust.org.uk/media/52429/pine-marten-in-scotland-flickr-42464850884-thomas-winstone.jpg",
            Address = "1616 Oak St, Quezon City",
            PropertyType = "Penthouse",
            StationDist = "0.3 km from nearest station",
            Description = "Welcome to 248 Willow Creek Lane, a beautifully updated 4-bedroom, 3-bathroom home nestled in the heart of the desirable Brookhaven neighborhood. With over 2,400 square feet of thoughtfully designed living space, this property seamlessly combines classic charm with contemporary finishes.",
            DateAddedBy = "David Red",
            Price = "£2,400",
            Yeild = "5.5%",
            Rent = "£2,400",
            Rating = "4.5/5",
        });

        properties.Add(new PropertyCard
        {
            Image = "https://images.theconversation.com/files/134652/original/image-20160818-12312-4dyz0u.jpg?ixlib=rb-4.1.0&q=45&auto=format&w=926&fit=clip",
            Address = "1616 Oak St, Quezon City",
            PropertyType = "Penthouse",
            StationDist = "0.3 km from nearest station",
            Description = "Welcome to 248 Willow Creek Lane, a beautifully updated 4-bedroom, 3-bathroom home nestled in the heart of the desirable Brookhaven neighborhood. With over 2,400 square feet of thoughtfully designed living space, this property seamlessly combines classic charm with contemporary finishes.",
            DateAddedBy = "David Red",
            Price = "£2,400",
            Yeild = "5.5%",
            Rent = "£2,400",
            Rating = "4.5/5",
        });

        properties.Add(new PropertyCard
        {
            Image = "https://ultimatekilimanjaro.com/wp-content/uploads/2024/01/cuteanimal01.jpg",
            Address = "1616 Oak St, Quezon City",
            PropertyType = "Penthouse",
            StationDist = "0.3 km from nearest station",
            Description = "Welcome to 248 Willow Creek Lane, a beautifully updated 4-bedroom, 3-bathroom home nestled in the heart of the desirable Brookhaven neighborhood. With over 2,400 square feet of thoughtfully designed living space, this property seamlessly combines classic charm with contemporary finishes.",
            DateAddedBy = "David Red",
            Price = "£2,400",
            Yeild = "5.5%",
            Rent = "£2,400",
            Rating = "4.5/5",
        });

        properties.Add(new PropertyCard
        {
            Image = "https://www.onegreenplanet.org/wp-content/uploads/2023/11/shutterstock_2107337942-scaled-e1700073681407.jpg",
            Address = "1616 Oak St, Quezon City",
            PropertyType = "Penthouse",
            StationDist = "0.3 km from nearest station",
            Description = "Welcome to 248 Willow Creek Lane, a beautifully updated 4-bedroom, 3-bathroom home nestled in the heart of the desirable Brookhaven neighborhood. With over 2,400 square feet of thoughtfully designed living space, this property seamlessly combines classic charm with contemporary finishes.",
            DateAddedBy = "David Red",
            Price = "£2,400",
            Yeild = "5.5%",
            Rent = "£2,400",
            Rating = "4.5/5",
        });

        return properties;
    }

    public Properties()
    {
        InitializeComponent();
    }
}