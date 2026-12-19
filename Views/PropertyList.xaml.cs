using MarketScout.Pages;
using Newtonsoft.Json;
using PropertyData.Models;
using System.Collections.ObjectModel;
using System.Diagnostics;
using static PropertyData.ProviderA;

namespace MarketScout.Views;

public partial class PropertyList : ContentView
{
    ObservableCollection<PropertiesDetails> properties = new ObservableCollection<PropertiesDetails>();

    SearchParams searchParams { get; set; } = new SearchParams();

    bool AllowFetch {get; set;}

    CancellationTokenSource taskCanceler { get; set; } = new CancellationTokenSource();

    public PropertyList()
    {
        AllowFetch = false;

        InitializeComponent();

        Collection_properties.ItemsSource = properties;
    }

    public async Task StartSearch(SearchParams searchParamsInput)
    {
        CancelTask();

        searchParams = searchParamsInput;

        searchParams.index = 0;

        searchParams.AreaCode = await GetPropertyCode(searchParams.postcode);

        SearchProperties(taskCanceler.Token);
    }

    public async Task SearchProperties(CancellationToken cancellationToken)
    {
        AllowFetch = false;

        // Get results
        SearchResults searchResults = await GetPropertiesData(searchParams);

        // Remove featured
        searchResults.properties.RemoveAll(x => x.featuredProperty);

        // Set last and next search index
        searchParams.finalStartIndex = int.Parse(searchResults.pagination.last);
        searchParams.index = searchResults.pagination.next == null ? 0 : int.Parse(searchResults.pagination.next);

        int count = 0;

        foreach (PropertiesDetails property in searchResults.properties)
        {
            Debug.WriteLine("Reading...");

            // Broken 
            //property.propertyDetails = await GetPropertyData(property);

            //property.soldPropertyTransactions = await GetSaleHistory(property.propertyDetails.encId);

            //property.areaSalesAverage = await GetAverageSale(property);

            // area average rent within 6

            if (cancellationToken.IsCancellationRequested) return;
            properties.Add(property);

            count++;
            Debug.WriteLine(count);
        }

        AllowFetch = true;
        Debug.WriteLine("Allow Fetch");
    }

    private async void FetchNextData(object sender, EventArgs e)
    {
        if (searchParams.finalStartIndex >= searchParams.index && AllowFetch)
        {
            SearchProperties(taskCanceler.Token);
        }
    }

    public async void SortProperties(int sortType)
    {
        CancelTask();

        searchParams.sortType = sortType;

        searchParams.index = 0;

        SearchProperties(taskCanceler.Token);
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

        bookmarks.Add(JsonConvert.SerializeObject((PropertiesDetails)Collection_properties.SelectedItem));

        StreamWriter file = new StreamWriter(fileName);

        File.WriteAllLines(fileName, bookmarks.ToArray());
    }

    private async void ViewProperty(object sender, TappedEventArgs args)
    {
        Navigation.PushModalAsync(new Pages.Property((PropertiesDetails)Collection_properties.SelectedItem));

        Collection_properties.SelectedItem = null;
    }

    private void CancelTask()
    {
        taskCanceler.Cancel();

        properties.Clear();

        taskCanceler = new CancellationTokenSource();
    }
}