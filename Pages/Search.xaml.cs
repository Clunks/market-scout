using MarketScout.Controls;
using MarketScout.Dictionaries;
using MarketScout.Models;
using Microsoft.Maui.Layouts;
using System.Collections.ObjectModel;
using static Microsoft.Maui.Controls.Button;
using static PropertyData.ProviderA;

namespace MarketScout.Pages;

public partial class Search : ContentPage
{
    public static SearchParams searchParams { get; set; } = new SearchParams();

    public Color PrimaryColour { get; set; }

    public Color PrimaryLightColour { get; set; }

    public Search()
    {
        App.Current.Resources.TryGetValue("Primary", out object primary);
        PrimaryColour = (Color)primary;

        App.Current.Resources.TryGetValue("PrimaryLight", out object primaryLight);
        PrimaryLightColour = (Color)primaryLight;

        InitializeComponent();

        BindingContext = new SearchPage();
    }

    public void UpdateBinding(object sender, EventArgs eventArgs)
    {
        // Set Picker Defualt Options
        Picker_postcode_range.SelectedIndex = 0;
        Picker_price_min.SelectedIndex = 0;
        Picker_price_max.SelectedIndex = 0;
        Picker_yield_min.SelectedIndex = 0;
        Picker_bedrooms_min.SelectedIndex = 0;
        Picker_bedrooms_max.SelectedIndex = 0;
        Picker_bathrooms_min.SelectedIndex = 0;
        Picker_bathrooms_max.SelectedIndex = 0;

        // Add Property Type Buttons
        foreach (Toggle toggle in ((SearchPage)BindingContext).PropertyTypes)
        {
            toggle.Clicked += async (s, e) => SelectPropertyType(s, e);

            FlexLayout.SetBasis(toggle, new FlexBasis(0.33f, true));

            Flex_property_type.Add(toggle);
        }

        // Add Search Term Buttons
        foreach (Toggle toggle in ((SearchPage)BindingContext).SearchTerms)
        {
            toggle.Clicked += async (s, e) => SelectSearchTerm(s, e);

            FlexLayout.SetBasis(toggle, new FlexBasis(0.25f, true));

            Flex_search_terms.Add(toggle);
        }
    }

    #region Event Handlers
    private void PostcodeFocused(object sender, EventArgs args)
    {
        Entry_postcode.Placeholder = "";
    }

    private void PostcodeUnfocused(object sender, EventArgs args)
    {
        Entry_postcode.Placeholder = "Enter postcode";
    }

    private void EditPostcode(object sender, TextChangedEventArgs args)
    {
        // TODO: Validate postcode
        searchParams.postcode = args.NewTextValue;
    }

    private void EditPostcodeRange(object sender, EventArgs args)
    {
        searchParams.postcodeRange = PostcodeRangeDict.PostcodeRanges[Picker_postcode_range.SelectedItem.ToString()];
    }

    private void EditPriceMin(object sender, EventArgs args)
    {
        if (Picker_price_min.SelectedItem == null || !Picker_price_min.IsFocused) return;

        searchParams.priceMin = PriceMinDict.PricesMin[Picker_price_min.SelectedItem.ToString()];

        object temp = Picker_price_max.SelectedItem;

        Picker_price_max.ItemsSource = PriceMaxDict.PricesMax
            .Where(x => x.Value >= searchParams.priceMin || x.Value == -1)
            .Select(x => x.Key)
            .ToList();

        Picker_price_max.SelectedItem = temp;
    }

    private void EditPriceMax(object sender, EventArgs args)
    {
        if (Picker_price_max.SelectedItem == null || !Picker_price_max.IsFocused) return;

        searchParams.priceMax = PriceMaxDict.PricesMax[Picker_price_max.SelectedItem.ToString()];

        object temp = Picker_price_min.SelectedItem;

        if (searchParams.priceMax == -1) Picker_price_min.ItemsSource = PriceMinDict.PricesMin.Select(x => x.Key).ToList();
        else Picker_price_min.ItemsSource = PriceMinDict.PricesMin
                .Where(x => x.Value <= searchParams.priceMax)
                .Select(x => x.Key)
                .ToList();

        Picker_price_min.SelectedItem = temp;
    }

    private void EditYieldMin(object sender, EventArgs args)
    {
        searchParams.yieldMin = YieldDict.Yields[Picker_yield_min.SelectedItem.ToString()];
    }

    // If min/max is higher or lower than other swap values around?
    private void EditBedroomMin(object sender, EventArgs args)
    {
        if (Picker_bedrooms_min.SelectedItem == null || !Picker_bedrooms_min.IsFocused) return;

        searchParams.bedroomsMin = BedroomMinDict.BedroomsMin[Picker_bedrooms_min.SelectedItem.ToString()];

        object temp = Picker_bedrooms_max.SelectedItem;

        Picker_bedrooms_max.ItemsSource = BedroomMaxDict.BedroomsMax
            .Where(x => x.Value >= searchParams.bedroomsMin || x.Value == -1)
            .Select(x => x.Key)
            .ToList();

        Picker_bedrooms_max.SelectedItem = temp;
    }

    private void EditBedroomMax(object sender, EventArgs args)
    {
        if (Picker_bedrooms_max.SelectedItem == null || !Picker_bedrooms_max.IsFocused) return;

        searchParams.bedroomsMax = BedroomMaxDict.BedroomsMax[Picker_bedrooms_max.SelectedItem.ToString()];

        object temp = Picker_bedrooms_min.SelectedItem;

        if (searchParams.bedroomsMax == -1) Picker_bedrooms_min.ItemsSource = BedroomMinDict.BedroomsMin.Select(x => x.Key).ToList();
        else Picker_bedrooms_min.ItemsSource = BedroomMinDict.BedroomsMin
                .Where(x => x.Value <= searchParams.bedroomsMax)
                .Select(x => x.Key)
                .ToList();

        Picker_bedrooms_min.SelectedItem = temp;
    }

    private void EditBathroomMin(object sender, EventArgs args)
    {
        if (Picker_bathrooms_min.SelectedItem == null || !Picker_bathrooms_min.IsFocused) return;

        searchParams.bathroomsMin = BathroomMinDict.BathroomsMin[Picker_bathrooms_min.SelectedItem.ToString()];

        object temp = Picker_bathrooms_max.SelectedItem;

        Picker_bathrooms_max.ItemsSource = BathroomMaxDict.BathroomsMax
            .Where(x => x.Value >= searchParams.bathroomsMin || x.Value == -1)
            .Select(x => x.Key)
            .ToList();

        Picker_bathrooms_max.SelectedItem = temp;
    }

    private void EditBathroomMax(object sender, EventArgs args)
    {
        if (Picker_bathrooms_max.SelectedItem == null || !Picker_bathrooms_max.IsFocused) return;

        searchParams.bathroomsMax = BathroomMaxDict.BathroomsMax[Picker_bathrooms_max.SelectedItem.ToString()];

        object temp = Picker_bathrooms_min.SelectedItem;

        if (searchParams.bathroomsMax == -1) Picker_bathrooms_min.ItemsSource = BathroomMinDict.BathroomsMin.Select(x => x.Key).ToList();
        else Picker_bathrooms_min.ItemsSource = BathroomMinDict.BathroomsMin
                .Where(x => x.Value <= searchParams.bathroomsMax)
                .Select(x => x.Key)
                .ToList();

        Picker_bathrooms_min.SelectedItem = temp;
    }

    private void SelectPropertyType(object sender, EventArgs args)
    {
        Toggle toggle = (Toggle)sender;

        toggle.Toggled = !toggle.Toggled;

        if (toggle.Toggled)
        {
            searchParams.propertyTypes.Add(PropertyTypeDict.PropertyTypes.Where(x => x.Key == toggle.Text).First().Value);

            toggle.BackgroundColor = PrimaryLightColour;
        }
        else
        {
            searchParams.propertyTypes.Remove(PropertyTypeDict.PropertyTypes.Where(x => x.Key == toggle.Text).First().Value);

            toggle.BackgroundColor = PrimaryColour;
        }
    }

    private void SelectSearchTerm(object sender, EventArgs args)
    {
        Toggle toggle = (Toggle)sender;

        toggle.Toggled = !toggle.Toggled;

        if (toggle.Toggled)
        {
            searchParams.searchTerms.Add(toggle.Text);

            toggle.BackgroundColor = PrimaryLightColour;
        }
        else
        {
            searchParams.searchTerms.Remove(toggle.Text);

            toggle.BackgroundColor = PrimaryColour;
        }
    }

    private async void StartSearch(object sender, EventArgs args)
    {
        //Check search validity
        if (string.IsNullOrEmpty(searchParams.postcode))
        {
            DisplayAlert("Invalid Postcode", "Please enter a valid postcode.", "OK");
            return;
        }

        searchParams.index = 0;

        Shell.Current.GoToAsync("//TabBar/Properties", new ShellNavigationQueryParameters { { nameof(SearchParams), searchParams } });
    }
    #endregion
}