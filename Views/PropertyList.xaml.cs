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
    public string[] imglist =
    {
        "https://lid.zoocdn.com/645/430/6fec90710ba8863e5646790f564f903d3e43bb82.jpg",
        "https://mr3.homeflow-assets.co.uk/files/photo/image/44791/1694/461x_/.jpg.jpg",
        "https://mr0.homeflow-assets.co.uk/files/photo/image/35816/5086/996x_/.jpg.jpg",
        "https://alto2-live.s3.amazonaws.com/bUD5A_nwcu2e0hiJ4VICciR-bME/2V4myl4YzoklFd7o8SQ05UyeYx0/Photo/[3]/4sn4kzmc4UiRUG1GMixZfQ.jpg",
        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTNOgZjYEOdbQ_7gsOHW2IRXC-CkrsM3SZ8xg&s",
        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcS-KUr5KwCxdMbX6DZSEvEkSoExh-QjRz8SoQ&s",
        "https://assets.savills.com/properties/GBWYRSWES240170/WES240170_14_l_lis.jpg",
        "https://cdn2-property.estateapps.co.uk/files/property/326/image/650581fd-004a-405d-a3dc-0493d24e6678/27838236_CAM01092G0-PR0271-STILL044.jpg",
        "https://assets.savills.com/properties/GBESRSEHS250123/EHS250123_04_l_lis.jpg",
        "https://media.smelogin.co.uk/3044/1777/PropertyImages/0_17473868417096.jpg?auto=compress%2Cformat&crop=edges&fit=crop&fm=webp%2Cjpg&h=432&ixlib=php-2.1.1&or=0&q=60&w=648&s=a621a038b0bee98d9e4acafb2891039f",
        "https://lid.zoocdn.com/645/430/111302aca14eedf049000afbe015d5be54a9fb78.jpg",
        "https://media.rightmove.co.uk/dir/crop/10:9-16:9/64k/63312/161467541/63312_33859029_IMG_31_0000_max_476x317.jpeg",
        "https://alto2-live.s3.amazonaws.com/bUD5A_nwcu2e0hiJ4VICciR-bME/2V4myl4YzoklFd7o8SQ05UyeYx0/Photo/[3]/nmc-D3EqOkGKsCgh3b10bw.jpg",
        "https://media.placebuzz.com/c480x365/photo/p-43016954-0-1.jpg",
        "https://apollo.street.co.uk/street-live/tr:pr-true,n-property_large_fill_crop/properties/general/19385520/dji_fly_20241112_110548_0016_1731422857853_photo2.JPG",
        "https://lid.zoocdn.com/645/430/6fec90710ba8863e5646790f564f903d3e43bb82.jpg",
        "https://www.winkworth.co.uk/getmedia/ccfb558e-c86b-444a-96c6-63baf3791431/CHE240300_21.jpg?width=800",
        "https://media.estateagents-websites.com/optimised/vhhomes/property-images/2048a75top_a958fdfa6b107bea00f04c5a923ffb6cfc21d5bd.jpg",
        "https://wdcdn.co/Media/image/s/df59ad65-47db-4ab4-9a61-354179b61064.jpg",
        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTRS0AijeBsfwGAGFI3c1ZhIFc1HqQ47oqv1A&s",
        "https://mr1.homeflow-assets.co.uk/files/photo/image/43389/7607/270x202/EPS1095031.jpg",
        "https://cdn2-property.estateapps.co.uk/files/property/326/image/16eb4178-3251-43e3-8fcc-ee1a546012e2/23019073__MG_321.JPG",
        "https://mr3.homeflow-assets.co.uk/files/photo/image/43843/5383/270x202/EPS1094301.jpg",
        "https://media.onthemarket.com/properties/17119186/1546929797/image-0-480x320.jpg",
        "https://lid.zoocdn.com/645/430/ef947b4492247bc613bceaa98d5cb2d9e8e34b1a.jpg",
        "https://lid.zoocdn.com/645/430/a033ad780a1eab75fff545ac775c2fa9ff72bbe6.jpg",
        "https://www.winkworth.co.uk/getmedia/8497dd55-5654-4ce3-a413-cf7dc792d25a/WOR220160_02.jpg?width=800",
        "https://assets.savills.com/properties/GBESRSEHS230297/EHS230297_01_l_gal.jpg",
        "https://media.rightmove.co.uk/dir/crop/10:9-16:9/95k/94331/162378803/94331_b503e31c-13f2-4ce0-ab63-5c552054ca76_IMG_00_0000_max_476x317.jpeg",
        "https://lid.zoocdn.com/645/430/dfff086f6aa002bce48098f32c8d8aa92e1f93c0.jpg",
        "https://mr2.homeflow-assets.co.uk/files/photo/image/40442/2663/270x202/EPS1086771.jpg",
        "https://lid.zoocdn.com/645/430/1c7457678f31aafa26a0c3fca6f5a89a727860a5.jpg",
        "https://imganuncios.mitula.net/4_bed_semi_detached_the_greenway_epsom_kt18_investment_property_8850005747132529644.jpg",
        "https://mr2.homeflow-assets.co.uk/files/photo/image/44758/8594/461x_/.jpg.jpg",
        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcS3jn5SPXt5Bv7WQ-Mn1MFASpUjXHHSKtc_Qg&s",
        "https://media.onthemarket.com/properties/16934413/1548068287/image-0-480x320.jpg",
        "https://mr1.homeflow-assets.co.uk/files/photo/image/37721/0672/1200x800/EPS1090131.jpg",
        "https://assets.savills.com/properties/GBGARSRES230132/RES230132_12_l_lis.jpg",
    };

    private void FetchNextData(object sender, EventArgs e)
    {
        if (properties.Count == 0) return;
        
        Random r = new Random();

        for (int i = 0; i < 5; i++)
        {
            properties.Add(new PropertyCard
            {
                HeaderImage = imglist[r.Next(imglist.Length - 1)],
                Address = new string[] { "High Street, London, SW1A 1AA", "Market Road, Manchester, M1 2AB", "Queen's Avenue, Birmingham, B1 3CD", "King Street, Leeds, LS2 8LT", "Victoria Road, Bristol, BS1 4DJ", "Park Lane, Nottingham, NG1 5XY", "Church Street, Sheffield, S1 2GH", "Bridge Road, Liverpool, L1 1AA", "Oxford Street, Cambridge, CB2 3RF", "Grove Lane, Edinburgh, EH1 1ZZ", "London Road, Glasgow, G1 2AA", "Mill Street, Cardiff, CF10 1BT", "Station Road, Newcastle, NE1 4AL", "Green Street, Leicester, LE1 3HB", "Castle Street, Southampton, SO14 2NW", "Chapel Hill, Oxford, OX1 2JD", "Regent Road, Plymouth, PL1 5BE", "Albert Street, Derby, DE1 2HG", "Western Avenue, Coventry, CV1 3WE", "Manor Road, Reading, RG1 4QX", "College Street, Hull, HU1 1UZ", "Duke Street, Luton, LU1 5AT", "Station Approach, Slough, SL1 1NE", "The Crescent, Milton Keynes, MK9 1AX", "Victoria Parade, Bournemouth, BH1 1SB", "North Street, Swansea, SA1 3LH", "Park View, Wolverhampton, WV1 2QD", "Main Street, York, YO1 6DA", "Crown Lane, Lancaster, LA1 4HZ", "Eastgate, Chester, CH1 1EA", "Newmarket Road, Norwich, NR1 3DJ", "West End, Dundee, DD1 4EB", "The Avenue, Inverness, IV2 3HQ", "Town Street, Bath, BA1 2JL", "Kingsway, Aberdeen, AB10 1UR", "South Road, Blackpool, FY1 5DB", "Union Street, Wrexham, LL11 1RS", "Forth Avenue, Stirling, FK8 1AR", "Hilltop Close, Chelmsford, CM1 1AP", "Elm Road, Maidstone, ME14 1RN", "Birch Street, Ipswich, IP1 1HB", "Meadow Lane, Watford, WD17 2HN", "Riverside Walk, Guildford, GU1 3AD", "Redhill Way, Exeter, EX1 2FP", "Willow Drive, Northampton, NN1 3AD", "Cedar Avenue, Doncaster, DN1 2EF", "Lime Street, Carlisle, CA1 1RP", "Oak Crescent, Poole, BH15 1LR", "Aspen Close, Hastings, TN34 1JJ", "Sycamore Road, Dover, CT16 1QD"}[r.Next(49)],
                PropertyType = new string[] { "Detached", "Semi-detached", "Terraced", "End-terrace", "Flat", "Maisonette", "Bungalow", "Cottage", "Townhouse", "Converted Flat", "Studio", "Penthouse", "Duplex", "Park Home", "Live/Work Unit", "Houseboat" }[r.Next(15)],
                StationDist = $"{r.Next(16)}.{r.Next(10)} km from nearest station",
                Description = "Luxurious penthouse with rooftop terrace.",
                DateAdded = $"{r.Next(32)}/{r.Next(13)}/{r.Next(2023,2025)}",

                ListPrice = r.Next(200000, 2000000),
                PostcodeRentAverage = r.Next(800, 3500),
                Score = $"{r.Next(10)}.{r.Next(10)}/10",
            });
        }
    }

    private void DeleteItem(object sender, EventArgs e)
    {

    }

    private void BookmarkItem(object sender, EventArgs e)
    {

    }

    private void ViewProperty(object sender, TappedEventArgs args)
    {
        Navigation.PushModalAsync(new Property(new PropertyDetails((PropertyCard)Collection_properties.SelectedItem)));

        Collection_properties.SelectedItem = null;
    }
}