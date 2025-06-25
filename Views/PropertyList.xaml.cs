using MarketScout.Models;
using MarketScout.Pages;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static PropertyData.ProviderA;
using static PropertyData.ProviderB;
using static System.Net.Mime.MediaTypeNames;

namespace MarketScout.Views;

public partial class PropertyList : ContentView
{
    ObservableCollection<PropertyCard> properties = new ObservableCollection<PropertyCard>();

    SearchParams searchParams { get; set; }

    bool AllowFetch {get; set;}

    public PropertyList()
    {
        AllowFetch = false;

        InitializeComponent();

        Collection_properties.ItemsSource = properties;
    }

    public async Task StartSearch(SearchParams searchParamsInput)
    {
        searchParams = searchParamsInput;

        properties.Clear();

        searchParams.index = 0;

        searchParams.AreaCode = await GetPropertyCode(searchParams.postcode);

        SearchProperties();
    }

    public async Task SearchProperties()
    {
        AllowFetch = false;

        ObservableCollection<PropertyDetails> propertyDetails = await GetPropertyData(searchParams);

        searchParams.index += propertyDetails.Count;

        foreach (PropertyDetails property in propertyDetails)
        {
            if (searchParams.AreaCode.type == "POSTCODE") property.Postcode = searchParams.AreaCode.displayName;
            else property.Postcode = await GetPostcode(property.Address, $", {searchParams.AreaCode.displayName}");

            properties.Add(JsonConvert.DeserializeObject<PropertyCard>(JsonConvert.SerializeObject(property)));
        }

        AllowFetch = true;
    }

    public void LoadProperties(ObservableCollection<PropertyCard> propertiesInput)
	{
        properties = propertiesInput;

        Collection_properties.ItemsSource = properties;
	}

    private async void FetchNextData(object sender, EventArgs e)
    {
        if (AllowFetch)
        {
            SearchProperties();
        }
    }

    public async void SortProperties(int sortType)
    {
        searchParams.sortType = sortType;

        properties.Clear();

        searchParams.index = 0;

        SearchProperties();
    }

    private void DeleteItem(object sender, EventArgs e)
    {

    }

    private void BookmarkItem(object sender, EventArgs e)  // Needs Changing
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