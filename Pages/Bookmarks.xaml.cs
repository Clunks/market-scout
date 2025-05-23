using MarketScout.Models;
using System.Collections.ObjectModel;

namespace MarketScout.Pages;

public partial class Bookmarks : ContentPage
{
    public ObservableCollection<PropertyCard> properties = new ObservableCollection<PropertyCard>();

    public Bookmarks()
	{
		InitializeComponent();

        Property_list.LoadProperties(properties);
    }
}