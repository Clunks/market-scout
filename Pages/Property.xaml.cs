using MarketScout.Models;
using System.Collections;

namespace MarketScout.Pages;

public partial class Property : ContentPage
{
    PropertyCard propertyDetails { get; set; }

    public Property()
	{
		InitializeComponent();
	}

    public Property(PropertyCard propertyDetailsInput)
    {
        propertyDetails = propertyDetailsInput;

        InitializeComponent();

        BindingContext = propertyDetails;
    }

    private void ShowMoreDescription(object sender, EventArgs e)
    {
        if (Label_description.MaxLines > 0)
        {
            Label_description.MaxLines = -1;
            Button_show_more.Text = "Show Less";
        }
        else
        {
            Label_description.MaxLines = 5;
            Button_show_more.Text = "Show More";
        }
    }

    private void Enlargeimage(object sender, EventArgs e)
    {
        //open image in large view
    }

    private void TopScrolled(object sender, ScrolledEventArgs e)
    {
        double gridTop = Grid_static.Bounds.Top - 10;

        if (Top_scroll.ScrollY - gridTop > 0)
        {
            Top_scroll.ScrollToAsync(0, gridTop, false);

            //Top_scroll.IsEnabled = false;
            //Property_page.ClearLogicalChildren();
        }
    }
}