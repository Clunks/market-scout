using MarketScout.Models;
using MarketScout.Pages;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using static PropertyData.ProviderA;
using static System.Net.Mime.MediaTypeNames;

namespace MarketScout.Views;

public partial class PropertyList : ContentView
{
    ObservableCollection<PropertyCard> properties = new ObservableCollection<PropertyCard>();

    public PropertyList()
    {
        InitializeComponent();
    }

    public void SearchProperties(SearchParams searchParams)
    {
        AreaCode areaCode = GetPropertyCode(searchParams.postcode);

        properties = JsonConvert.DeserializeObject<ObservableCollection<PropertyCard>>(GetPropertyData($"{areaCode.type}%5E{areaCode.id}"));

        Collection_properties.ItemsSource = properties;
    }

    public void LoadProperties(ObservableCollection<PropertyCard> propertiesInput)
	{
        properties = propertiesInput;

        Collection_properties.ItemsSource = properties;
	}

    private void FetchNextData(object sender, EventArgs e)
    {
        
    }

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