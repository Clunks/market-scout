using MarketScout.Models;

namespace MarketScout.Pages;

public partial class Property : ContentPage
{
    PropertyDetails propertyDetails { get; set; }

    public Property()
	{
		InitializeComponent();
	}

    public Property(PropertyDetails propertyDetailsInput)
    {
        propertyDetails = propertyDetailsInput;

        InitializeComponent();

        FetchPropertyDetails();

        BindingContext = propertyDetails;
    }

    //remove
    public string[] imglist =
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

    public void FetchPropertyDetails()
    {
        //use propertyid to get rest of details

        Random r = new Random();

        for (int i = 0; i < 3; i++)
        {
            propertyDetails.Images.Add(imglist[r.Next(imglist.Length - 1)]);
        }

        propertyDetails.PostcodeSalesAverage = r.Next(propertyDetails.ListPrice, (int)+Math.Round(propertyDetails.ListPrice*1.35,0));
        propertyDetails.Bedrooms = r.Next(1,6);
        propertyDetails.Bathrooms = r.Next(1,4);
        propertyDetails.Size = r.Next(70, 170);
        propertyDetails.Tenure = new string[] { "Freehold", "Leasehold" }[r.Next(1)];
        propertyDetails.CouncilTaxBand = $"Band {new string[] {"A","B","C","D","E"}[r.Next(4)]}";
        propertyDetails.Parking = new string[] { "Yes", "No" }[r.Next(1)];
        propertyDetails.Garden = new string[] { "Yes", "No" }[r.Next(1)];
        propertyDetails.Accessibility = "Ask Agent";
    }

    public void LoadProperty(PropertyDetails propertyDetails)
    {
        BindingContext = propertyDetails;
    }

    private void ShowMoreDescription(object sender, EventArgs e)
    {
        if (Label_description.MaxLines > 0) Label_description.MaxLines = 5;
        else Label_description.MaxLines = -1;
    }
}