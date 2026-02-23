namespace BlakeSzalapski_A6_ContactList
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new MainPage());

        }

        
    }
}