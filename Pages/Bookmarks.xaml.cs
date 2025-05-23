using MarketScout.Models;
using System.Collections.ObjectModel;

namespace MarketScout.Pages;

public partial class Bookmarks : ContentPage
{
    public Bookmarks()
	{
		InitializeComponent();

        //retrieve bookmarked properties from the database

        Property_list.LoadProperties(new ObservableCollection<PropertyCard>());
    }
}