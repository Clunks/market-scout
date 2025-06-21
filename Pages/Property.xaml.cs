using MarketScout.Models;
using MarketScout.Views;
using Microsoft.Maui.Maps;
using System.Collections;
using Map = Microsoft.Maui.Controls.Maps.Map;

namespace MarketScout.Pages;

public partial class Property : ContentPage
{
    PropertyCard propertyDetails { get; set; }

    ScrollView FullView { get; set; }

    PropertyBase FullViewPropertyBase { get; set; }

    PropertyBase PartialView { get; set; }

    public Property()
	{
		InitializeComponent();
	}

    public Property(PropertyCard propertyDetailsInput)
    {
        propertyDetails = propertyDetailsInput;

        InitializeComponent();

        BindingContext = propertyDetails;

        FullView = Top_scroll;

        FullViewPropertyBase = Property_base;

        PartialView = new PropertyBase();

        //Map_property = new Map(new MapSpan
        //(
        //    new Location(36.9628066, -122.0194722),
        //    0.01,
        //    0.01
        //));
    }

    private void Enlargeimage(object sender, EventArgs e)
    {
        //open image in large view
    }

    private void TopScrolled(object sender, ScrolledEventArgs e)
    {
        double gridTop = Property_base.Bounds.Top;

        if (Top_scroll.ScrollY - gridTop > 0)
        {
            Top_scroll.ScrollToAsync(0, gridTop, false);

            Property_page.Content = PartialView;
        }
    }

    public void ShowFull()
    {
        Property_page.Content = FullView;
    }

    public void ShowMoreDescription(object sender, EventArgs e)
    {
        if (PartialView.Parent == null) PartialView.ShowMoreDescription(sender, e);
        if (FullView.Parent == null) FullViewPropertyBase.ShowMoreDescription(sender, e);
    }
}