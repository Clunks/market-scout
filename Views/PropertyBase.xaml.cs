using MarketScout.Pages;

namespace MarketScout.Views;

public partial class PropertyBase : ContentView
{
	public PropertyBase()
	{
		InitializeComponent();
	}

    public void ShowMoreDescription(object sender, EventArgs e)
    {
        if (Label_description.MaxLines > 0)
        {
            Label_description.MaxLines = -1;
            Button_show_more.Text = "Show Less";
            
            Stack_top.Measure(double.PositiveInfinity, double.PositiveInfinity);
        }
        else
        {
            Label_description.MaxLines = 5;
            Button_show_more.Text = "Show More";
        }

        Property parent = (Property)Util.GetNestedParent(Property_base, typeof(Property));

        if (parent != null) parent.ShowMoreDescription(sender, e);
    }

    private void BottomScrolled(object sender, ScrolledEventArgs e)
    {
        if (Bottom_scroll.ScrollY == 0)
        {
            Property parent = (Property)Util.GetNestedParent(Property_base, typeof(Property));
            parent.ShowFull();
        }
    }
}