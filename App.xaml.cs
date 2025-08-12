namespace MauiFirebaseApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new MauiFirebaseApp.Views.LoginPage());
        }
    }
}
