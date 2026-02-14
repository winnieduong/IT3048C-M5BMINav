namespace M5BMINav
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new TapPage());
        }
    }
}
