using MarketScout.Models;
using MarketScout.Resources.Themes;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace MarketScout
{
    public partial class App : Application
    {
        public App()
        {
            Application.Current.RequestedThemeChanged += (s, a) => ThemeChange();

            ThemeChange();

            string fileName = System.IO.Path.Combine(FileSystem.Current.AppDataDirectory, "Bookmarks.txt");

            if (File.Exists(fileName))
            {
                File.Delete(fileName);
            }

            InitializeComponent();

            MainPage = new AppShell();
        }

        public void ThemeChange()
        {
            Application.Current.Resources.MergedDictionaries.Clear();

            Application.Current.Resources.MergedDictionaries.Add(new ComponentStyles());
            Application.Current.Resources.MergedDictionaries.Add(new Theme());

            PropertyData.Util.LightTheme = Application.Current.RequestedTheme == AppTheme.Light ? true : false;

            Application.Current.Resources.MergedDictionaries.Add(PropertyData.Util.LightTheme == true ? new LightTheme() : new DarkTheme());
        }
    }
}
