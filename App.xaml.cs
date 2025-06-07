using MarketScout.Models;
using MarketScout.Resources.Themes;

namespace MarketScout
{
    public partial class App : Application
    {
        public App()
        {
            Application.Current.RequestedThemeChanged += (s, a) => ThemeChange();

            ThemeChange();

            InitializeComponent();

            MainPage = new AppShell();
        }

        public void ThemeChange()
        {
            Application.Current.Resources.MergedDictionaries.Clear();

            Application.Current.Resources.MergedDictionaries.Add(new ComponentStyles());
            Application.Current.Resources.MergedDictionaries.Add(new Theme());

            Application.Current.Resources.MergedDictionaries.Add(Application.Current.RequestedTheme == AppTheme.Light ? new LightTheme() : new DarkTheme());
        }
    }
}
