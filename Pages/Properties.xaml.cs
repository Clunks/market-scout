using MarketScout.Models;
using System.Collections.ObjectModel;

namespace MarketScout.Pages;

public partial class Properties : ContentPage
{
    public ObservableCollection<PropertyCard> properties = new ObservableCollection<PropertyCard>();

    public Properties()
    {
        InitializeComponent();
    }

    public void a ()
    {
        Property_list.LoadProperties(properties);
    }
}