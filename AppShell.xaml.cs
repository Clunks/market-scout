namespace MarketScout
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
        }

        public void SelectTab(int index)
        {
            TabBar.CurrentItem = TabBar.Items[1];
        }
    }
}
