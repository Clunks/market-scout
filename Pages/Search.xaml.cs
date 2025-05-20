using MarketScout.Controls;
using MarketScout.Dictionaries;
using MarketScout.Models;
using Microsoft.Maui.Layouts;
using static Microsoft.Maui.Controls.Button;

namespace MarketScout.Pages;

public partial class Search : ContentPage
{
    private SearchPage searchPage { get; set; } = new SearchPage();

    private SearchParams searchParams { get; set; } = new SearchParams();

    public Search()
    {
        InitializeComponent();

        InitSearch();
    }

    public void InitSearch()
    {
        searchPage = new SearchPage();

        // Postcode
        searchPage.PostcodeRanges = PostcodeRangeDict.PostcodeRanges.Select(x => x.Key).ToList();

        // Price
        searchPage.PricesMin = PriceMinDict.PricesMin.Select(x => x.Key).ToList();

        searchPage.PricesMax = PriceMaxDict.PricesMax.Select(x => x.Key).ToList();
        
        searchPage.Yields = YieldDict.Yields.Select(x => x.Key).ToList();

        // Bedrooms & Bathrooms
        searchPage.BedroomsMin = BedroomMinDict.BedroomsMin.Select(x => x.Key).ToList();
        
        searchPage.BedroomsMax = BedroomMaxDict.BedroomsMax.Select(x => x.Key).ToList();
        
        searchPage.BathroomsMin = BathroomMinDict.BathroomsMin.Select(x => x.Key).ToList();

        searchPage.BathroomsMax = BathroomMaxDict.BathroomsMax.Select(x => x.Key).ToList();

        // Set Binding
        BindingContext = searchPage;

        // Set Default Options
        Picker_postcode_range.SelectedIndex = 0;
        Picker_price_min.SelectedIndex = 0;
        Picker_price_max.SelectedIndex = 0;
        Picker_yield_min.SelectedIndex = 0;
        Picker_bedrooms_min.SelectedIndex = 0;
        Picker_bedrooms_max.SelectedIndex = 0;
        Picker_bathrooms_min.SelectedIndex = 0;
        Picker_bathrooms_max.SelectedIndex = 0;

        // Property Types
        AddPropertyTypeButtons();

        // Search Terms
        AddSearchTermButtons();
    }

    public void AddPropertyTypeButtons()
    {
        foreach (string propertyType in PropertyTypeDict.PropertyTypes)
        {
            Toggle toggle = new Toggle()
            {
                Margin = 5,

                FontAutoScalingEnabled = true,
                FontAttributes = FontAttributes.Bold,
                FontSize = 10,
                LineBreakMode = LineBreakMode.WordWrap,
                Text = propertyType,

                ImageSource = ImageSource.FromFile($"{propertyType.ToLower().Substring(0, 3)}48.png"),

                ContentLayout = new ButtonContentLayout(ButtonContentLayout.ImagePosition.Bottom, 5),
            };

            toggle.Clicked += async (s, e) => SelectPropertyType(s, e);

            FlexLayout.SetBasis(toggle, new FlexBasis(0.25f, true));

            Flex_property_type.Add(toggle);
        }
    }

    public void AddSearchTermButtons()
    {
        foreach (string searchTerm in SearchTermDict.SearchTerms)
        {
            Toggle toggle = new Toggle()
            {
                Margin = 5,

                FontAutoScalingEnabled = true,
                FontAttributes = FontAttributes.Bold,
                FontSize = 10,
                LineBreakMode = LineBreakMode.WordWrap,
                Text = searchTerm,

                ImageSource = ImageSource.FromFile($"{searchTerm.ToLower().Substring(0, 3)}48.png"),

                ContentLayout = new ButtonContentLayout(ButtonContentLayout.ImagePosition.Bottom, 5),
            };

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
        Picker picker = (Picker)sender;
        searchParams.postcodeRange = PostcodeRangeDict.PostcodeRanges[picker.Items[picker.SelectedIndex]];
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
            searchParams.propertyTypes.Add(toggle.Text);

            App.Current.Resources.TryGetValue("Secondary", out object colour);

            toggle.BackgroundColor = (Color)colour;
        }
        else
        {
            searchParams.propertyTypes.Remove(toggle.Text);

            App.Current.Resources.TryGetValue("Primary", out object colour);

            toggle.BackgroundColor = (Color)colour;
        }
    }

    private void SelectSearchTerm(object sender, EventArgs args)
    {
        Toggle toggle = (Toggle)sender;

        toggle.Toggled = !toggle.Toggled;

        if (toggle.Toggled)
        {
            searchParams.searchTerms.Add(toggle.Text);

            App.Current.Resources.TryGetValue("Secondary", out object colour);

            toggle.BackgroundColor = (Color)colour;
        }
        else
        {
            searchParams.searchTerms.Remove(toggle.Text);

            App.Current.Resources.TryGetValue("Primary", out object colour);

            toggle.BackgroundColor = (Color)colour;
        }
    }

    private void StartSearch(object sender, EventArgs args)
    {
        ((AppShell)App.Current.MainPage).SelectTab(2);

        // get properties paage

        //push search object into a ethod on that page
    }
    #endregion
}