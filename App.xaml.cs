using MarketScout.Models;

namespace MarketScout
{
    public partial class App : Application
    {
        public static SearchParams searchParams { get; set; } = new SearchParams();

        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }
    }
}
