using MarketScout.Dictionaries;
using MarketScout.Models;
using Newtonsoft.Json;
using PropertyData.Models;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Net;
using static PropertyData.ProviderA;

namespace MarketScout.Pages;

public partial class Properties : ContentPage, IQueryAttributable
{
    public List<string> SortType { get; set; }

    public Properties()
    {
        SortType = SortTypeDict.SortType.Select(x => x.Key).ToList();

        InitializeComponent();

        BindingContext = this;

        Picker_sort_type.SelectedIndex = 0;

        Picker_sort_type.SelectedIndexChanged += (s,e) => SortTypeChanged(s, e);
    }

    void IQueryAttributable.ApplyQueryAttributes(IDictionary<string, object> query) //TODO only triggers once
    {
        if (query.ContainsKey(nameof(SearchParams)))
        {
            Property_list.StartSearch((SearchParams)query[nameof(SearchParams)]);
        }
    }

    private async void SortTypeChanged(object sender, EventArgs e)
    {
        Property_list.SortProperties(SortTypeDict.SortType[Picker_sort_type.SelectedItem.ToString()]);
    }
}