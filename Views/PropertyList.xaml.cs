using MarketScout.Models;
using MarketScout.Pages;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace MarketScout.Views;

public partial class PropertyList : ContentView
{
    ObservableCollection<PropertyCard> properties = new ObservableCollection<PropertyCard>();

    bool fetch = true;

    public PropertyList()
    {
        InitializeComponent();
    }

    public void LoadProperties(ObservableCollection<PropertyCard> propertiesInput, bool fetchData = true)
	{
        fetch = fetchData;

        properties = propertiesInput;

        Collection_properties.ItemsSource = properties;
	}

    #region DELETE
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

    public string[] imglist2 =
    {
        "https://mr1.homeflow-assets.co.uk/files/photo/image/28897/7076/996x_/.jpg.jpg",
        "https://mr2.homeflow-assets.co.uk/files/photo/image/44530/6425/461x_/.jpg.jpg",
        "https://assets.savills.com/properties/GBPURSPUS250056/PUS250056_06_l_lis.jpg",
        "https://mr2.homeflow-assets.co.uk/files/photo/image/44722/3294/461x_/.jpg.jpg",
        "https://assets.savills.com/properties/GBCORSCBS250071/CBS250071_11_l_lis.jpg",
        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRer5yqoqf7y8bLqogiH3zvJyMoa59hFvMtKA&s",
        "https://media.rightmove.co.uk/dir/crop/10:9-16:9/238k/237677/162048845/237677_33889724_IMG_01_0000_max_476x317.jpeg",
        "https://media.smelogin.co.uk/3044/1764/PropertyImages/1_17461998004006.jpg?auto=compress%2Cformat&crop=entropy&fit=crop&fm=webp%2Cjpg&h=416&ixlib=php-2.1.1&or=0&q=60&w=555&s=8a675b9f0db6e3efb392929d09fabe5f",
        "https://media.onthemarket.com/properties/17076263/1545920057/image-1-480x320.jpg",
        "https://media.rightmove.co.uk/dir/crop/10:9-16:9/35k/34583/157973291/34583_2105_IMG_02_0000_max_476x317.jpeg",
        "https://assets.savills.com/properties/GBWLRSWMS240135/WMS240135_06_l_lis.jpg",
        "https://media.onthemarket.com/properties/17098930/1546474154/image-2-480x320.jpg",
        "https://mr3.homeflow-assets.co.uk/files/photo/image/44287/8507/1200x800/EPS1097732.jpg",
        "https://media.onthemarket.com/properties/15227806/1540450145/image-2-480x320.jpg",
        "https://media.rightmove.co.uk/dir/crop/10:9-16:9/95k/94331/159118862/94331_adffe182-42db-406c-8733-bda4265da007_IMG_03_0000_max_476x317.jpeg",
        "https://assets.savills.com/properties/GBRIRSRIS250015/RIS250015_06_l_lis.jpg",
        "https://lid.zoocdn.com/645/430/3a8c5403d5690b339b21c273fb68759859ccbc03.jpg",
        "https://mr0.homeflow-assets.co.uk/files/photo/image/42384/5974/_x_/HF12670_1045_IMG_19.jpg",
        "https://media.rightmove.co.uk/dir/crop/10:9-16:9/2k/1901/156856727/1901_EPS109635_IMG_01_0000_max_476x317.jpeg",
        "https://media.onthemarket.com/properties/15227806/1540450145/image-1-480x320.jpg",
        "https://assets.savills.com/properties/GBRIRSRIS240250/RIS240250_06_l_lis.jpg",
        "https://media.rightmove.co.uk/dir/crop/10:9-16:9/95k/94331/155389904/94331_1665c64a-992e-4d79-9760-b03a33865162_IMG_12_0000_max_476x317.jpeg",
        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRZUy8-RwGWta0Wka9RsGB_Pz0g-6YI6rIZ_g&s",
        "https://media.onthemarket.com/properties/13810714/1536150825/image-0-480x320.jpg",
        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQgG_upFm3gmlJ3f2CklFsVi6VFsXQkWHZObg&s",
        "https://media.onthemarket.com/properties/16342995/1527001688/image-2-480x320.jpg",
        "https://media.onthemarket.com/properties/16342995/1527001688/image-0-480x320.jpg",
        "https://assets.savills.com/properties/0B99EC36-AB33-4C7D-802D-5C172441FD22/c01d976df57aa9308ef1b74c01913e92_l_lis.jpg",
        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTWnv0LodL1j0Ex50Z68SQXJYGHw1oN3Z0Ulw&s",
        "https://media.onthemarket.com/properties/13026191/1541271206/image-2-480x320.jpg",
        "https://imganuncios.mitula.net/1_bed_flat_for_sale_8810002740651625525.jpg",
        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcR3b2sYwt9MQFBUcGBIXZvdfIF9YTQMXWd-Mw&s",
        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSXTR-F47dgLtGnq25734bWNrS9cK7ttZrGoQ&s",
        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSj36s00BBVQh0Wyoj_vLBcu6co1ThWdboqHw&s",
        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSmcfvp_a0R4ysrE7ayrhfm5Ls7TD5FCMQqpw&s",
        "https://media.rightmove.co.uk/dir/crop/10:9-16:9/280k/279422/153638546/279422_2BedStanleyLodgeExampleApt31_IMG_01_0000_max_476x317.jpeg",
        "https://media.rightmove.co.uk/dir/crop/10:9-16:9/95k/94331/159118862/94331_adffe182-42db-406c-8733-bda4265da007_IMG_02_0000_max_476x317.jpeg",
        "https://media.onthemarket.com/properties/17038282/1544953669/image-1-480x320.jpg",
        "https://mr2.homeflow-assets.co.uk/files/photo/image/27694/0984/_x_/HF12670_522_IMG_08.jpg",
        "https://lid.zoocdn.com/354/255/9d6fa0c9f25441094e20342cff6f8c1eba58681f.jpg",
        "https://mr2.homeflow-assets.co.uk/files/photo/image/27694/5799/_x_/HF12670_321_IMG_06.jpg",
        "https://lid.zoocdn.com/645/430/2ad4896cc303cc2c8228175f4818824bccdcb4dd.jpg",
        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTO7Yu6SKu50bMR4m8WY7fj1DsqU6AxQsJaBg&s",
        "https://media.rightmove.co.uk/dir/crop/10:9-16:9/95k/94331/159118862/94331_adffe182-42db-406c-8733-bda4265da007_IMG_01_0000_max_476x317.jpeg",
        "https://lid.zoocdn.com/354/255/93009d67c6ca2bdf2e06ad5cfdd99f0d0770c5d2.jpg",
        "https://media.onthemarket.com/properties/17128101/1547124588/image-1-480x320.jpg",
        "https://media.rightmove.co.uk/dir/crop/10:9-16:9/31k/30429/161055509/30429_a1nQ500000LaFmFIAV_IMG_01_0000_max_476x317.jpeg",
        "https://media.onthemarket.com/properties/17075606/1545911388/image-1-480x320.jpg",
        "https://media.rightmove.co.uk/dir/crop/10:9-16:9/95k/94331/155389904/94331_1665c64a-992e-4d79-9760-b03a33865162_IMG_08_0000_max_476x317.jpeg",
        "https://media.onthemarket.com/properties/15936294/1546936428/image-2-480x320.jpg",
        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSU3q3cmGeulbkGLirQ8U70YDMCrliuoJubuA&s",
        "https://assets.savills.com/properties/GBESRSEHS230152/EHS230152_29_l_lis.jpg",
        "https://media.rightmove.co.uk/dir/crop/10:9-16:9/35k/34583/157973291/34583_2105_IMG_03_0000_max_476x317.jpeg",
        "https://media.rightmove.co.uk/dir/crop/10:9-16:9/2k/1902/160757105/1902_EWE106979_IMG_09_0000_max_476x317.jpeg",
        "https://media.onthemarket.com/properties/17122949/1546982310/image-4-480x320.jpg",
        "https://mr0.homeflow-assets.co.uk/files/photo/image/44528/2309/461x_/.jpg.jpg",
        "https://assets.savills.com/properties/GBWARSWAS250034/WAS250034_13_l_lis.jpg",
        "https://media.onthemarket.com/properties/17165859/1548071814/image-3-480x320.webp",
        "https://lid.zoocdn.com/645/430/b19172a3f092c9827eaccfaed6788cca82f39364.jpg",
        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQx5XF98pnInRfNecdsNbLOCsdOoLU7XozUrg&s",
        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRXkpDyDWHVDC1udqwYFtNSiHE8FL4mWC8iSQ&s",
        "https://property-images-uk.s3.eu-west-2.amazonaws.com/i/3ba1a256af433a56e8d091c4e0a856ef.jpg"
    };

    private void FetchNextData(object sender, EventArgs e)
    {
        if (!fetch) return;
        if (properties.Count == 0) return;
        
        Random r = new Random();

        for (int i = 0; i < 10; i++)
        {

            PropertyCard propertyCard = new PropertyCard
            {
                //
                Address = new string[] { "High Street, London, SW1A 1AA", "Market Road, Manchester, M1 2AB", "Queen's Avenue, Birmingham, B1 3CD", "King Street, Leeds, LS2 8LT", "Victoria Road, Bristol, BS1 4DJ", "Park Lane, Nottingham, NG1 5XY", "Church Street, Sheffield, S1 2GH", "Bridge Road, Liverpool, L1 1AA", "Oxford Street, Cambridge, CB2 3RF", "Grove Lane, Edinburgh, EH1 1ZZ", "London Road, Glasgow, G1 2AA", "Mill Street, Cardiff, CF10 1BT", "Station Road, Newcastle, NE1 4AL", "Green Street, Leicester, LE1 3HB", "Castle Street, Southampton, SO14 2NW", "Chapel Hill, Oxford, OX1 2JD", "Regent Road, Plymouth, PL1 5BE", "Albert Street, Derby, DE1 2HG", "Western Avenue, Coventry, CV1 3WE", "Manor Road, Reading, RG1 4QX", "College Street, Hull, HU1 1UZ", "Duke Street, Luton, LU1 5AT", "Station Approach, Slough, SL1 1NE", "The Crescent, Milton Keynes, MK9 1AX", "Victoria Parade, Bournemouth, BH1 1SB", "North Street, Swansea, SA1 3LH", "Park View, Wolverhampton, WV1 2QD", "Main Street, York, YO1 6DA", "Crown Lane, Lancaster, LA1 4HZ", "Eastgate, Chester, CH1 1EA", "Newmarket Road, Norwich, NR1 3DJ", "West End, Dundee, DD1 4EB", "The Avenue, Inverness, IV2 3HQ", "Town Street, Bath, BA1 2JL", "Kingsway, Aberdeen, AB10 1UR", "South Road, Blackpool, FY1 5DB", "Union Street, Wrexham, LL11 1RS", "Forth Avenue, Stirling, FK8 1AR", "Hilltop Close, Chelmsford, CM1 1AP", "Elm Road, Maidstone, ME14 1RN", "Birch Street, Ipswich, IP1 1HB", "Meadow Lane, Watford, WD17 2HN", "Riverside Walk, Guildford, GU1 3AD", "Redhill Way, Exeter, EX1 2FP", "Willow Drive, Northampton, NN1 3AD", "Cedar Avenue, Doncaster, DN1 2EF", "Lime Street, Carlisle, CA1 1RP", "Oak Crescent, Poole, BH15 1LR", "Aspen Close, Hastings, TN34 1JJ", "Sycamore Road, Dover, CT16 1QD" }[r.Next(49)],
                PropertyType = new string[] { "Detached", "Semi-detached", "Terraced", "End-terrace", "Flat", "Maisonette", "Bungalow", "Cottage", "Townhouse", "Converted Flat", "Studio", "Penthouse", "Duplex", "Park Home", "Live/Work Unit", "Houseboat" }[r.Next(15)],
                StationDist = r.Next(16) + ((decimal)r.Next(10) / 10),
                Description = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Integer posuere bibendum faucibus. Sed scelerisque pharetra justo, a ornare risus malesuada quis. Morbi malesuada dictum volutpat. Curabitur nec elit vel libero pulvinar efficitur nec sed turpis. Ut volutpat eleifend arcu, vitae accumsan sapien tincidunt eget. Nam hendrerit dolor at nulla aliquam, sit amet venenatis neque accumsan. Phasellus sodales dapibus tortor, id porttitor est porttitor volutpat. Proin varius efficitur quam. Phasellus vulputate, nibh vitae congue finibus, est dolor molestie lorem, id interdum tortor dolor id lorem. Vestibulum molestie convallis ligula non ultrices. Praesent rhoncus, massa sit amet molestie tristique, odio ante dapibus purus, sed euismod neque elit quis orci. Pellentesque eu tortor nec neque dignissim cursus. Curabitur convallis consequat nibh, sed scelerisque sapien posuere ullamcorper. Class aptent taciti sociosqu ad litora torquent per conubia nostra, per inceptos himenaeos. Nullam in nulla at nisi cursus faucibus. Donec sed viverra est, nec sodales nunc. Aliquam pretium nibh ut consequat vestibulum. Orci varius natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus. Morbi hendrerit ut tortor eget eleifend. Duis euismod, eros nec scelerisque cursus, ipsum erat vehicula felis, sit amet dictum dolor est vitae mauris. Nullam porttitor elit magna, vel malesuada ligula viverra in. Duis ullamcorper libero pellentesque arcu bibendum porta. Cras nec pharetra mi. Maecenas arcu lorem, faucibus id mauris quis, aliquam blandit dui. Pellentesque vel ante hendrerit quam ullamcorper vestibulum sit amet vel turpis. Fusce tellus nibh, tincidunt sed rutrum dignissim, commodo ac justo. Suspendisse potenti. Maecenas fermentum in libero nec porttitor. Donec tristique id enim a rhoncus. Etiam semper fringilla nisl in dictum. Integer congue nunc vitae tempor egestas. Sed id ullamcorper tortor. In nec erat non nisl bibendum blandit. Nam id rutrum ante, ut pretium elit. Sed eu lectus vitae justo viverra finibus in vel dolor. Maecenas accumsan justo vel aliquam suscipit. Sed a libero vitae leo tempus mattis quis efficitur purus. Donec sed erat eget nibh dapibus ultrices. Nullam semper porttitor erat eget consectetur. Cras et felis vestibulum, convallis leo at, tristique neque. Praesent id turpis ipsum. Cras at magna vitae tortor commodo dapibus. Vivamus sit amet dictum sem. Cras ac fringilla est, varius consequat nisl. Mauris ultricies nibh lectus, tincidunt vestibulum est pellentesque vitae. Duis vulputate at sem mollis cursus. Suspendisse molestie justo vel mi ullamcorper ultrices. Aliquam erat volutpat. Donec nisi odio, gravida vitae felis ac, pretium semper massa. Integer bibendum ac mauris vitae vehicula. Etiam auctor mauris sed magna convallis venenatis. Sed eu eleifend nisl, eu tincidunt est. Sed porta urna vel nunc mattis venenatis. Donec ac auctor diam. Etiam ultrices hendrerit nibh, porttitor laoreet lorem bibendum et. Etiam dignissim tortor sit amet sagittis vehicula. Sed tempus felis blandit faucibus dapibus. Aenean molestie lacus non tempus convallis. Integer fringilla diam nisi. Lorem ipsum dolor sit amet, consectetur adipiscing elit. Integer posuere bibendum faucibus. Sed scelerisque pharetra justo, a ornare risus malesuada quis. Morbi malesuada dictum volutpat. Curabitur nec elit vel libero pulvinar efficitur nec sed turpis. Ut volutpat eleifend arcu, vitae accumsan sapien tincidunt eget. Nam hendrerit dolor at nulla aliquam, sit amet venenatis neque accumsan. Phasellus sodales dapibus tortor, id porttitor est porttitor volutpat. Proin varius efficitur quam. Phasellus vulputate, nibh vitae congue finibus, est dolor molestie lorem, id interdum tortor dolor id lorem. Vestibulum molestie convallis ligula non ultrices. Praesent rhoncus, massa sit amet molestie tristique, odio ante dapibus purus, sed euismod neque elit quis orci. Pellentesque eu tortor nec neque dignissim cursus. Curabitur convallis consequat nibh, sed scelerisque sapien posuere ullamcorper. Class aptent taciti sociosqu ad litora torquent per conubia nostra, per inceptos himenaeos. Nullam in nulla at nisi cursus faucibus. Donec sed viverra est, nec sodales nunc. Aliquam pretium nibh ut consequat vestibulum. Orci varius natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus. Morbi hendrerit ut tortor eget eleifend. Duis euismod, eros nec scelerisque cursus, ipsum erat vehicula felis, sit amet dictum dolor est vitae mauris. Nullam porttitor elit magna, vel malesuada ligula viverra in. Duis ullamcorper libero pellentesque arcu bibendum porta. Cras nec pharetra mi. Maecenas arcu lorem, faucibus id mauris quis, aliquam blandit dui. Pellentesque vel ante hendrerit quam ullamcorper vestibulum sit amet vel turpis. Fusce tellus nibh, tincidunt sed rutrum dignissim, commodo ac justo. Suspendisse potenti. Maecenas fermentum in libero nec porttitor. Donec tristique id enim a rhoncus. Etiam semper fringilla nisl in dictum. Integer congue nunc vitae tempor egestas. Sed id ullamcorper tortor. In nec erat non nisl bibendum blandit. Nam id rutrum ante, ut pretium elit. Sed eu lectus vitae justo viverra finibus in vel dolor. Maecenas accumsan justo vel aliquam suscipit. Sed a libero vitae leo tempus mattis quis efficitur purus. Donec sed erat eget nibh dapibus ultrices. Nullam semper porttitor erat eget consectetur. Cras et felis vestibulum, convallis leo at, tristique neque. Praesent id turpis ipsum. Cras at magna vitae tortor commodo dapibus. Vivamus sit amet dictum sem. Cras ac fringilla est, varius consequat nisl. Mauris ultricies nibh lectus, tincidunt vestibulum est pellentesque vitae. Duis vulputate at sem mollis cursus. Suspendisse molestie justo vel mi ullamcorper ultrices. Aliquam erat volutpat. Donec nisi odio, gravida vitae felis ac, pretium semper massa. Integer bibendum ac mauris vitae vehicula. Etiam auctor mauris sed magna convallis venenatis. Sed eu eleifend nisl, eu tincidunt est. Sed porta urna vel nunc mattis venenatis. Donec ac auctor diam. Etiam ultrices hendrerit nibh, porttitor laoreet lorem bibendum et. Etiam dignissim tortor sit amet sagittis vehicula. Sed tempus felis blandit faucibus dapibus. Aenean molestie lacus non tempus convallis. Integer fringilla diam nisi.",
                DateAdded = $"{r.Next(32)}/{r.Next(13)}/{r.Next(2023, 2025)}",

                // Property Details
                Bedrooms = r.Next(1, 6),
                Bathrooms = r.Next(1, 4),
                Size = r.Next(70, 170),
                Tenure = new string[] { "Freehold", "Leasehold" }[r.Next(1)],
                CouncilTaxBand = $"Band {new string[] { "A", "B", "C", "D", "E" }[r.Next(4)]}",
                Parking = new string[] { "Yes", "No" }[r.Next(1)],
                Garden = new string[] { "Yes", "No" }[r.Next(1)],
                Accessibility = "Ask Agent",

                // Price
                ListPrice = r.Next(200000, 2000000),
            };

            propertyCard.Images.Add(imglist[r.Next(imglist.Length - 1)]);

            for (int j = 0; j < 4; j++)
            {
                propertyCard.Images.Add(imglist2[r.Next(imglist2.Length - 1)]);
            }

            propertyCard.PostcodeAverageSale6 = r.Next((int)Math.Round(propertyCard.ListPrice * 0.85, digits: 0), (int)Math.Round(propertyCard.ListPrice * 1.15, 0));
            propertyCard.PostcodeAverageSale12 = r.Next((int)Math.Round(propertyCard.PostcodeAverageSale6 * 0.85, digits: 0), (int)Math.Round(propertyCard.PostcodeAverageSale6 * 1.15, 0));
            propertyCard.PostcodeAverageSale24 = r.Next((int)Math.Round(propertyCard.PostcodeAverageSale12 * 0.85, digits: 0), (int)Math.Round(propertyCard.PostcodeAverageSale12 * 1.15, 0));

            propertyCard.PostcodeAverageRent6 = (int)Math.Round(r.Next(20, 70) / 1000m * propertyCard.ListPrice / 12, 0);
            propertyCard.PostcodeAverageRent12 = r.Next((int)Math.Round(propertyCard.PostcodeAverageRent6 * 0.85, digits: 0), (int)Math.Round(propertyCard.PostcodeAverageRent6 * 1.15, 0));
            propertyCard.PostcodeAverageRent24 = r.Next((int)Math.Round(propertyCard.PostcodeAverageRent12 * 0.85, digits: 0), (int)Math.Round(propertyCard.PostcodeAverageRent12 * 1.15, 0));


            properties.Add(propertyCard);
        }
    }
    #endregion

    private void DeleteItem(object sender, EventArgs e)
    {

    }

    private void BookmarkItem(object sender, EventArgs e)
    {
        List<string> bookmarks = new List<string>();

        string fileName = System.IO.Path.Combine(FileSystem.Current.AppDataDirectory, "Bookmarks.txt");

        if (File.Exists(fileName))
        {
            bookmarks = File.ReadAllLines(fileName).ToList();
        }

        bookmarks.Add(JsonConvert.SerializeObject((PropertyCard)Collection_properties.SelectedItem));

        StreamWriter file = new StreamWriter(fileName);

        File.WriteAllLines(fileName, bookmarks.ToArray());
    }

    private void ViewProperty(object sender, TappedEventArgs args)
    {
        Navigation.PushModalAsync(new Property((PropertyCard)Collection_properties.SelectedItem));

        Collection_properties.SelectedItem = null;
    }
}