using MarketScout.Models;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using static PropertyData.ProviderA;

namespace MarketScout.Pages;

public partial class Properties : ContentPage, IQueryAttributable
{
    SearchParams searchParams { get; set; }

    public Properties()
    {
        InitializeComponent();
    }

    void IQueryAttributable.ApplyQueryAttributes(IDictionary<string, object> query) //TODO only triggers once
    {
        if (query.ContainsKey(nameof(SearchParams)))
        {
            searchParams = (SearchParams)query[nameof(SearchParams)];

            Property_list.SearchProperties(searchParams);
        }
    }
}